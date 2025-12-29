using MMCRM.Entities.Common;
using MMCRM.Entities.Crm;

namespace MMCRM.Entities.Banking
{
    public class BankStatementImport : BaseEntity // Yüklenen banka ekstresi "import" başlığı.
    {
        public Guid CompanyId { get; set; } // Import hangi firmaya ait?

        public ClientCompany? Company { get; set; } // EF navigation: firma.

        public string OriginalFileName { get; set; } = ""; // Kullanıcının yüklediği dosyanın adı.

        public string FileHash { get; set; } = ""; // Aynı dosyayı tekrar import etmeyi engellemek için hash.

        public DateTime ImportedAtUtc { get; set; } = DateTime.UtcNow; // Import zamanı.

        public List<BankStatementLine> Lines { get; set; } = new(); // Import içindeki satırlar.
        public int LineCount { get; set; }
        public string FileName { get; set; }
    } // BankStatementImport bitti.
}
