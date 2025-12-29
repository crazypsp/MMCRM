using MMCRM.Entities.Common;
using MMCRM.Entities.Crm;

namespace MMCRM.Entities.Integration
{
    public class CompanyIntegrationProfile : BaseEntity // Firmanın ERP bağlantı profili tablosu.
    {
        public Guid CompanyId { get; set; } // Profilin ait olduğu firma id.

        public ClientCompany? Company { get; set; } // EF navigation: firma.

        public ErpSystemType ErpType { get; set; } // Hangi ERP tipi seçildi?

        public string ProfileName { get; set; } = ""; // Kullanıcı dostu isim (örn: "Logo Tiger Canlı").

        public bool RequiresDesktopAgent { get; set; } = true; // Logo/Netsis gibi yerel COM bağımlı ise true.

        public string ConnectionJson { get; set; } = "{}"; // ERP tipine göre değişen bağlantı bilgileri (SQL, Luca login, Logo objects, NetOpenX vb.).

        public bool IsActive { get; set; } = true; // Bu profil aktif mi? (bir firmada birden fazla profil olabilir).
    } // CompanyIntegrat
}
