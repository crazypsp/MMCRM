using ExcelDataReader;
using MMCRM.Business.Banking.Models;
using MMCRM.Business.Banking.Parsers.Interface;
using System.Data;
using System.Globalization;

namespace MMCRM.Business.Banking.Parsers.Manager
{
    public sealed class ExcelBankStatementParser : IBankStatementParser // Excel parser implementasyonu.
    {
        private static readonly CultureInfo Tr = new("tr-TR"); // Türkçe sayı formatı (1.234,56) için.

        public bool CanParse(string fileName, string? contentType) // Dosya excel mi?
        {
            var lower = fileName.ToLowerInvariant(); // Dosya adını küçük harfe çevir.
            return lower.EndsWith(".xlsx") || lower.EndsWith(".xls"); // Excel uzantısı kontrolü.
        }

        public Task<List<ParsedBankLine>> ParseAsync(byte[] fileBytes, CancellationToken ct) // Excel parse metodu.
        {
            // ExcelDataReader .NET’te bazı encoding’ler için bu provider’a ihtiyaç duyabilir.
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance); // Encoding provider kayıt.

            using var ms = new MemoryStream(fileBytes); // Byte[]’i stream’e çeviriyoruz.
            using var reader = ExcelReaderFactory.CreateReader(ms); // Excel reader oluşturuyoruz.

            var ds = reader.AsDataSet(); // Excel’i DataSet’e dönüştürüyoruz.
            var table = ds.Tables[0]; // İlk sheet’i baz alıyoruz (basit kullanım).

            var headerRowIndex = FindHeaderRowIndex(table); // Başlık satırını bul.
            if (headerRowIndex < 0) // Bulunamadıysa.
            {
                throw new InvalidOperationException("Excel içinde başlık satırı bulunamadı (Tarih/Açıklama/Borç/Alacak/Bakiye)."); // Açık hata.
            }

            var map = MapColumns(table.Rows[headerRowIndex]); // Kolonları eşle.
            var result = new List<ParsedBankLine>(); // Sonuç listesi.

            for (int r = headerRowIndex + 1; r < table.Rows.Count; r++) // Başlıktan sonraki satırlar.
            {
                ct.ThrowIfCancellationRequested(); // İptal istenmişse dur.

                var row = table.Rows[r]; // Satırı al.
                if (IsEmptyRow(row)) continue; // Boş satırsa geç.

                var line = TryParseRow(row, map, r + 1); // Satırı parse etmeyi dene.
                if (line is null) continue; // Parse edilemezse geç.

                result.Add(line); // Listeye ekle.
            }

            return Task.FromResult(result); // Senkron çıktı, Task olarak döndürüyoruz.
        }
        private static int FindHeaderRowIndex(DataTable table) // Başlık satırını bulma heuristiği.
        {
            for (int r = 0; r < Math.Min(20, table.Rows.Count); r++) // İlk 20 satırda arıyoruz.
            {
                var cells = table.Rows[r].ItemArray // Hücreleri al.
                    .Select(x => x?.ToString()?.Trim() ?? string.Empty) // String’e çevir ve trimle.
                    .ToList(); // Listeye çevir.

                var joined = string.Join(" ", cells).ToLowerInvariant(); // Tek string yapıp küçük harfe çevir.
                if (joined.Contains("tarih") && joined.Contains("açıklama") || joined.Contains("aciklama")) // Tarih + açıklama varsa.
                {
                    return r; // Başlık satırı budur.
                }
            }

            return -1; // Bulunamadı.
        }

        private static bool IsEmptyRow(DataRow row) // Satır tamamen boş mu?
        {
            foreach (var item in row.ItemArray) // Tüm hücreleri dolaş.
            {
                if (!string.IsNullOrWhiteSpace(item?.ToString())) return false; // Bir hücre doluysa satır boş değildir.
            }

            return true; // Hepsi boşsa true.
        }
        private static (int dateCol, int descCol, int debitCol, int creditCol, int balanceCol) MapColumns(DataRow headerRow) // Başlık kolon eşleme.
        {
            int date = -1, desc = -1, debit = -1, credit = -1, balance = -1; // Kolon index’lerini hazırlıyoruz.

            for (int c = 0; c < headerRow.ItemArray.Length; c++) // Tüm kolonları dolaş.
            {
                var h = (headerRow[c]?.ToString() ?? string.Empty).Trim().ToLowerInvariant(); // Header metni.

                if (date < 0 && (h.Contains("tarih") || h.Contains("date"))) date = c; // Tarih kolonu.
                if (desc < 0 && (h.Contains("açıklama") || h.Contains("aciklama") || h.Contains("description"))) desc = c; // Açıklama kolonu.
                if (debit < 0 && (h.Contains("borç") || h.Contains("borc") || h.Contains("debit") || h.Contains("çıkış") || h.Contains("cikis"))) debit = c; // Borç kolonu.
                if (credit < 0 && (h.Contains("alacak") || h.Contains("credit") || h.Contains("giriş") || h.Contains("giris"))) credit = c; // Alacak kolonu.
                if (balance < 0 && (h.Contains("bakiye") || h.Contains("balance"))) balance = c; // Bakiye kolonu.
            }

            // En az tarih + açıklama + bakiye bulunmalı (borç/alacak bazen tek kolonda olabilir).
            if (date < 0 || desc < 0 || balance < 0) // Zorunlu kolonlar yoksa.
            {
                throw new InvalidOperationException("Excel kolon eşlemesi başarısız (Tarih/Açıklama/Bakiye zorunlu)."); // Açık hata.
            }

            return (date, desc, debit, credit, balance); // Eşlemeyi döner.
        }
        private static ParsedBankLine? TryParseRow( // Bir satırı normalize etmeye çalışır.
        DataRow row, // Satır.
        (int dateCol, int descCol, int debitCol, int creditCol, int balanceCol) map, // Eşleme.
        int rowNo) // Kaynak satır numarası.
        {
            var dateText = row[map.dateCol]?.ToString()?.Trim(); // Tarih hücresini string al.
            if (!TryParseDate(dateText, out var date)) return null; // Tarih parse edilemiyorsa satırı atla.

            var desc = row[map.descCol]?.ToString()?.Trim() ?? string.Empty; // Açıklama.
            if (string.IsNullOrWhiteSpace(desc)) desc = "(Açıklama yok)"; // Açıklama boşsa default ver.

            var debit = map.debitCol >= 0 ? ParseDecimal(row[map.debitCol]) : 0m; // Borç varsa parse et.
            var credit = map.creditCol >= 0 ? ParseDecimal(row[map.creditCol]) : 0m; // Alacak varsa parse et.
            var balance = ParseDecimal(row[map.balanceCol]); // Bakiye parse et.

            // Bazı bankalarda “tutar” tek kolonda gelir ve borç/alacak ayrı değilse burada geliştirilebilir.
            // Şimdilik hem borç hem alacak 0 ise satırı atlıyoruz.
            if (debit == 0m && credit == 0m) return null; // İşlem tutarı yoksa.

            return new ParsedBankLine // Normalize satır oluştur.
            {
                TransactionDate = date, // Tarih.
                Description = desc, // Açıklama.
                Debit = debit, // Borç.
                Credit = credit, // Alacak.
                Balance = balance, // Bakiye.
                RowNo = rowNo // Satır numarası.
            };
        }
        private static bool TryParseDate(string? text, out DateTime date) // Tarih parse.
        {
            date = default; // Varsayılan.

            if (string.IsNullOrWhiteSpace(text)) return false; // Boşsa parse yok.

            // Excel bazen DateTime olarak gelebilir; string parse ile de çözebiliriz.
            if (DateTime.TryParse(text, Tr, DateTimeStyles.None, out date)) return true; // tr-TR dene.

            // Banka formatı dd.MM.yyyy çok yaygın.
            return DateTime.TryParseExact(text, "dd.MM.yyyy", Tr, DateTimeStyles.None, out date); // Exact dene.
        }

        private static decimal ParseDecimal(object? cell) // Tutar parse.
        {
            var s = (cell?.ToString() ?? string.Empty).Trim(); // Hücreyi string yap.
            if (string.IsNullOrWhiteSpace(s)) return 0m; // Boşsa 0.

            // Banka export’larında boşluk, TL, vb. çıkabiliyor.
            s = s.Replace("TL", "", StringComparison.OrdinalIgnoreCase).Trim(); // TL temizle.

            // tr-TR ile parse etmeye çalış.
            if (decimal.TryParse(s, NumberStyles.Any, Tr, out var val)) return val; // Başarılıysa dön.

            // Olmazsa invariant ile dene (bazı dosyalar nokta/virgül farklı olabilir).
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out val)) return val; // Invariant dene.

            return 0m; // Son çare 0 dön (istersen burada exception da atabiliriz).
        }
    }
}
