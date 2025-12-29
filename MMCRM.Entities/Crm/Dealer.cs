using MMCRM.Entities.Common;// BaseEntity için gerekli.

namespace MMCRM.Entities.Crm // CRM ana entity'leri bu namespace'te.
{
    public class Dealer : BaseEntity // Bayi tablosu.
    {
        public string Name { get; set; } = ""; // Bayinin görünen adı.

        public string Code { get; set; } = ""; // Bayi kodu (benzersiz önerilir).

        public List<AccountantOffice> AccountantOffices { get; set; } = new(); // Bayiye bağlı mali müşavir ofisleri listesi.
    } // Dealer bitti.
}
