using Microsoft.EntityFrameworkCore;
using MMCRM.Business.Banking.Interface;
using MMCRM.Business.Banking.Models;
using MMCRM.Business.Banking.Parsers.Manager;
using MMCRM.Business.Common;
using MMCRM.Data.Context;
using MMCRM.Entities.Banking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMCRM.Business.Banking.Manager
{
    public sealed class BankImportManager : IBankImportManager // Import manager implementasyonu.
    {
        private readonly MmcrmDbContext _db; // DB erişimi.
        private readonly BankStatementParserFactory _factory; // Doğru parser’ı seçmek için.

        public BankImportManager(MmcrmDbContext db, BankStatementParserFactory factory) // DI ile bağımlılıkları al.
        {
            _db = db; // DbContext ata.
            _factory = factory; // Factory ata.
        }
        public async Task<BankStatementImport> ImportAsync( // Import işlemi.
        Guid companyId, // Firma.
        string fileName, // Dosya adı.
        byte[] fileBytes, // İçerik.
        Guid createdByUserId, // Başlatan kullanıcı.
        CancellationToken ct) // İptal token.
        {
            var hash = Sha256Hasher.ComputeHex(fileBytes); // Aynı dosya tekrar import edilmesin diye hash al.

            var already = await _db.BankStatementImports // Import tablosu.
                .AsNoTracking() // Sadece kontrol.
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.FileHash == hash, ct); // Aynı firmada aynı hash var mı?

            if (already is not null) // Zaten import edilmişse.
            {
                return already; // Aynı import’u döndür (tekrar kayıt açmayalım).
            }

            var parser = _factory.Resolve(fileName, null); // Parser seç (contentType şimdilik null).
            List<ParsedBankLine> parsed = await parser.ParseAsync(fileBytes, ct); // Parse et.

            if (parsed.Count == 0) // Hiç satır çıkmadıysa.
            {
                throw new ValidationException("Dosyadan okunabilir banka hareketi bulunamadı."); // Kullanıcıya açık hata.
            }

            var import = new BankStatementImport // Import entity’si.
            {
                Id = Guid.NewGuid(), // Id üret.
                CompanyId = companyId, // Firma.
                FileName = fileName, // Dosya adı.
                FileHash = hash, // Hash.
                CreatedByUserId = createdByUserId, // Başlatan.
                CreatedAtUtc = DateTime.UtcNow, // Zaman.
                LineCount = parsed.Count // Satır sayısı.
            };

            _db.BankStatementImports.Add(import); // Import’u ekle.
            foreach (var p in parsed) // Parse edilen her satır için.
            {
                var line = new BankStatementLine // Line entity’si.
                {
                    Id = Guid.NewGuid(), // Id.
                    ImportId = import.Id, // Hangi import’a ait.
                    TransactionDate = p.TransactionDate, // Tarih.
                    Description = p.Description, // Açıklama.
                    Debit = p.Debit, // Borç.
                    Credit = p.Credit, // Alacak.
                    Balance = p.Balance, // Bakiye.
                    RowNo = p.RowNo // Kaynak satır.
                };

                _db.BankStatementLines.Add(line); // DB’ye ekle.
            }

            await _db.SaveChangesAsync(ct); // Hepsini tek seferde kaydet.

            return import; // Import’u döndür.
        }
    }
}
