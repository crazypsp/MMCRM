using MMCRM.Entities.Common;

namespace MMCRM.Entities.Crm
{
    public class AccountantOffice : BaseEntity // Mali müşavir ofisi tablosu.
    {
        public Guid DealerId { get; set; } // Bu ofisin bağlı olduğu bayi id.

        public Dealer? Dealer { get; set; } // EF navigation: bağlı bayi.

        public string Title { get; set; } = ""; // Ofisin ünvanı.

        public string TaxNo { get; set; } = ""; // Vergi no / TC.

        public string Phone { get; set; } = ""; // Telefon.

        public string Email { get; set; } = ""; // Email.

        public List<ClientCompany> Companies { get; set; } = new(); // Bu ofise bağlı firmalar.
    } // AccountantOffice bitti.
}
