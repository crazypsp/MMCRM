using MMCRM.Entities.Jobs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMCRM.Business.Transfers.Interface
{
    public interface ITransferManager // Banka importunu muhasebe fişine dönüştüren iş akışı.
    {
        Task<BackgroundJob> EnqueuePullChartOfAccountsAsync( // ERP’den hesap planı çekme job’u.
            Guid companyId, // Firma.
            Guid integrationProfileId, // Profil.
            Guid createdByUserId, // Başlatan.
            CancellationToken ct); // Token.

        Task<BackgroundJob> EnqueuePushBankVoucherAsync( // Banka importunu fişe çevirip ERP’ye yazma job’u.
            Guid companyId, // Firma.
            Guid importId, // Import.
            Guid integrationProfileId, // Profil.
            string bankAccountCode, // Banka hesabı.
            string defaultCounterAccountCode, // Karşı hesap.
            Guid createdByUserId, // Başlatan.
            CancellationToken ct); // Token.
    }
}
