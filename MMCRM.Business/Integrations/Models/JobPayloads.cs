using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMCRM.Business.Integrations.Models
{
    public sealed class PullCoaPayload // Hesap planı çekme job’u için payload.
    {
        public Guid CompanyId { get; set; } // Hangi firma?
        public Guid IntegrationProfileId { get; set; } // Hangi entegrasyon profili?
    }

    public sealed class PushBankVoucherPayload // Banka import’undan fiş yazma payload.
    {
        public Guid CompanyId { get; set; } // Hangi firma?
        public Guid ImportId { get; set; } // Hangi import?
        public Guid IntegrationProfileId { get; set; } // Hangi entegrasyon profili?
        public string BankAccountCode { get; set; } = string.Empty; // Banka hesap kodu (kullanıcıdan alınır).
        public string DefaultCounterAccountCode { get; set; } = string.Empty; // Karşı hesap için default (istersen UI’da satır satır seçtiririz).
    }
}
