using MMCRM.Entities.Common;

namespace MMCRM.Entities.Banking
{
    public class BankStatementLine : BaseEntity // Import içindeki tek bir satırı temsil eder.
    {
        public Guid ImportId { get; set; } // Bu satır hangi import'a bağlı?

        public BankStatementImport? Import { get; set; } // EF navigation: import başlığı.

        public DateTime TransactionDate { get; set; } // İşlem tarihi.

        public string Description { get; set; } = ""; // Açıklama alanı.

        public decimal Debit { get; set; } // Borç (para çıkışı).

        public decimal Credit { get; set; } // Alacak (para girişi).

        public decimal Balance { get; set; } // Satır sonrası bakiye.

        public string? ReferenceNo { get; set; } // Banka referans numarası varsa (opsiyonel).
        public int RowNo { get; set; }
    } // BankStatementLine bitti.
}
