using Microsoft.AspNetCore.Identity; // IdentityUser ve IdentityRole tiplerini kullanmak için gerekli.
using MMCRM.Entities.Crm; // Kullanıcıların bağlı olacağı Dealer/Office/Company navigation'ları için gerekli.

namespace MMCRM.Entities.Identity // Identity modelleri bu namespace altında.
{
    public class ApplicationUser : IdentityUser<Guid> // AspNetUsers tablosunun karşılığı; primary key Guid.
    {
        public string FullName { get; set; } = ""; // UI'da göstermek için kullanıcının Ad Soyad bilgisi.

        public Guid? DealerId { get; set; } // Kullanıcı Bayi rolündeyse bağlı bayi id'si.

        public Dealer? Dealer { get; set; } // EF navigation: DealerId ile ilişkili bayi nesnesi.

        public Guid? AccountantOfficeId { get; set; } // Kullanıcı Müşavir/Personel rolündeyse bağlı ofis id'si.

        public AccountantOffice? AccountantOffice { get; set; } // EF navigation: ofis bilgisi.

        public Guid? CompanyId { get; set; } // Kullanıcı Firma rolündeyse bağlı firma id'si.

        public ClientCompany? Company { get; set; } // EF navigation: firma bilgisi.
    } // ApplicationUser bitti.

    public class ApplicationRole : IdentityRole<Guid> // AspNetRoles tablosunun karşılığı; primary key Guid.
    {
    } // ApplicationRole bitti.
}
