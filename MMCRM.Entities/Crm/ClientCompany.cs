using MMCRM.Entities.Common;

namespace MMCRM.Entities.Crm
{
    public class ClientCompany : BaseEntity // Mükellef/Firma tablosu.
    {
        public Guid DealerId { get; set; } // Firma hangi bayi ağacında?

        public Dealer? Dealer { get; set; } // EF navigation: bayi.

        public Guid AccountantOfficeId { get; set; } // Firma hangi mali müşavir ofisine bağlı?

        public AccountantOffice? AccountantOffice { get; set; } // EF navigation: ofis.

        public string Name { get; set; } = ""; // Firma adı.

        public string TaxNo { get; set; } = ""; // VKN/TCKN.

        public string Address { get; set; } = ""; // Adres.

        public bool IsActive { get; set; } = true; // Firma aktif mi? (pasif firma ekranda gizlenebilir).

        public List<Integration.CompanyIntegrationProfile> IntegrationProfiles { get; set; } = new(); // Firma ERP profilleri.
    } // ClientCompany bitti.
}
