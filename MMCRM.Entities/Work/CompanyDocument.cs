using MMCRM.Entities.Common;
using MMCRM.Entities.Crm;
using MMCRM.Entities.Files;

namespace MMCRM.Entities.Work
{
    public class CompanyDocument : BaseEntity // Evrak takibi.
    {
        public Guid CompanyId { get; set; } // Evrak hangi firmaya ait?

        public ClientCompany? Company { get; set; } // EF navigation.

        public string Name { get; set; } = ""; // Evrak adı (örn: "KDV Beyannamesi").

        public string Category { get; set; } = ""; // Evrak kategorisi (KDV/SGK/BA-BS vb).

        public DocumentStatus Status { get; set; } = DocumentStatus.Waiting; // Evrak durum bilgisi.

        public DateTime? DueDate { get; set; } // Beklenen tarih/son tarih.

        public Guid? StoredFileId { get; set; } // Evrak dosyası yüklenmişse StoredFile id.

        public StoredFile? StoredFile { get; set; } // EF navigation: dosya.
    } // CompanyDocument bitti.
}
