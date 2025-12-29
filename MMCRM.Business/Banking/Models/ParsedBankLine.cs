namespace MMCRM.Business.Banking.Models; // Namespace.

public sealed class ParsedBankLine // Excel/PDF’den çıkan normalize satır modeli.
{
    public DateTime TransactionDate { get; set; } // İşlem tarihi.
    public string Description { get; set; } = string.Empty; // Açıklama alanı.
    public decimal Debit { get; set; } // Borç (çıkış) tutarı.
    public decimal Credit { get; set; } // Alacak (giriş) tutarı.
    public decimal Balance { get; set; } // Bakiye (son bakiye).
    public int RowNo { get; set; } // Kaynak dosyada satır numarası (debug için).
}
