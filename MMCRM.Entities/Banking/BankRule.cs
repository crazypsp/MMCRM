using MMCRM.Entities.Common;
using MMCRM.Entities.Crm;

namespace MMCRM.Entities.Banking
{
    public class BankRule : BaseEntity // Açıklama -> karşı hesap eşleştirme kuralları.
    {
        public Guid CompanyId { get; set; } // Kural hangi firmaya ait?

        public ClientCompany? Company { get; set; } // EF navigation.

        public string ContainsText { get; set; } = ""; // Açıklama bu metni içeriyorsa kural çalışır.

        public string BankAccountCode { get; set; } = ""; // Banka hesabı kodu (örn 102.01...).

        public string CounterAccountCode { get; set; } = ""; // Karşı hesap kodu (örn 320...).

        public string? Notes { get; set; } // Kural ile ilgili açıklama (opsiyonel).
    } // BankRule bitti.
}
