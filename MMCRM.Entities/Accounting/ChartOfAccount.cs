using MMCRM.Entities.Common;
using MMCRM.Entities.Crm;

namespace MMCRM.Entities.Accounting
{
    public class ChartOfAccount : BaseEntity // ERP'den çekilen hesap planı satırı.
    {
        public Guid CompanyId { get; set; } // Hesap hangi firmaya ait?

        public ClientCompany? Company { get; set; } // EF navigation.

        public string Code { get; set; } = ""; // Hesap kodu.

        public string Name { get; set; } = ""; // Hesap adı.

        public bool IsActive { get; set; } = true; // ERP'de aktif mi?
    } // ChartOfAccount bitti.
}
