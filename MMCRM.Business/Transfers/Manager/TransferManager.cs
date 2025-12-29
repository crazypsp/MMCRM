using Microsoft.EntityFrameworkCore;
using MMCRM.Business.Common;
using MMCRM.Business.Integrations.Models;
using MMCRM.Business.Jobs;
using MMCRM.Business.Jobs.Interface;
using MMCRM.Business.Transfers.Interface;
using MMCRM.Data.Context;
using MMCRM.Entities.Jobs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MMCRM.Business.Transfers.Manager
{
    public sealed class TransferManager : ITransferManager // Implementasyon.
    {
        private readonly MmcrmDbContext _db; // DB erişimi.
        private readonly IJobManager _jobs; // Job kuyruğuna atmak için.

        public TransferManager(MmcrmDbContext db, IJobManager jobs) // DI.
        {
            _db = db; // DbContext ata.
            _jobs = jobs; // Job manager ata.
        }
        public async Task<BackgroundJob> EnqueuePullChartOfAccountsAsync( // Hesap planı çekme job’u.
        Guid companyId, // Firma.
        Guid integrationProfileId, // Profil.
        Guid createdByUserId, // Başlatan.
        CancellationToken ct) // Token.
        {
            var profile = await _db.CompanyIntegrationProfiles // Profil tablosu.
                .AsNoTracking() // Okuma.
                .FirstOrDefaultAsync(x => x.Id == integrationProfileId && x.CompanyId == companyId, ct); // Firma+profil eşleşmesi.

            if (profile is null) throw new NotFoundException("Entegrasyon profili bulunamadı."); // Yoksa hata.

            // Bu iş çoğu zaman Desktop Agent gerektireceği için client=DesktopAgent seçiyoruz.
            // SQL erişimi olsa bile standardizasyon için Agent’a bırakıyoruz (istersen sonra Server’a alınır).
            var payload = new PullCoaPayload // Payload oluştur.
            {
                CompanyId = companyId, // Firma.
                IntegrationProfileId = integrationProfileId // Profil.
            };

            var json = JsonSerializer.Serialize(payload); // JSON’a çevir.

            return await _jobs.EnqueueAsync( // Job enqueue.
                companyId: companyId, // Firma.
                client: JobClient.DesktopAgent, // Agent çalıştıracak.
                type: JobType.PullChartOfAccounts, // Tip.
                payloadJson: json, // Payload.
                createdByUserId: createdByUserId, // Başlatan.
                ct: ct); // Token.
        }
        public async Task<BackgroundJob> EnqueuePushBankVoucherAsync( // Banka fişi yazma job’u.
        Guid companyId, // Firma.
        Guid importId, // Import.
        Guid integrationProfileId, // Profil.
        string bankAccountCode, // Banka hesabı.
        string defaultCounterAccountCode, // Karşı hesap.
        Guid createdByUserId, // Başlatan.
        CancellationToken ct) // Token.
        {
            if (string.IsNullOrWhiteSpace(bankAccountCode)) // Banka hesabı boş olamaz.
                throw new ValidationException("Banka hesap kodu zorunludur."); // Hata.

            if (string.IsNullOrWhiteSpace(defaultCounterAccountCode)) // Karşı hesap boş olamaz (bu ilk sürüm kuralı).
                throw new ValidationException("Karşı hesap kodu zorunludur."); // Hata.

            var import = await _db.BankStatementImports // Import tablosu.
                .AsNoTracking() // Okuma.
                .FirstOrDefaultAsync(x => x.Id == importId && x.CompanyId == companyId, ct); // Firma+import.

            if (import is null) throw new NotFoundException("Banka import kaydı bulunamadı."); // Yoksa hata.

            var profile = await _db.CompanyIntegrationProfiles // Profil kontrol.
                .AsNoTracking() // Okuma.
                .FirstOrDefaultAsync(x => x.Id == integrationProfileId && x.CompanyId == companyId, ct); // Firma+profil.

            if (profile is null) throw new NotFoundException("Entegrasyon profili bulunamadı."); // Yoksa hata.

            var payload = new PushBankVoucherPayload // Payload oluştur.
            {
                CompanyId = companyId, // Firma.
                ImportId = importId, // Import.
                IntegrationProfileId = integrationProfileId, // Profil.
                BankAccountCode = bankAccountCode, // Banka hesap kodu.
                DefaultCounterAccountCode = defaultCounterAccountCode // Default karşı hesap.
            };

            var json = JsonSerializer.Serialize(payload); // JSON’a çevir.

            return await _jobs.EnqueueAsync( // Job enqueue.
                companyId: companyId, // Firma.
                client: JobClient.DesktopAgent, // Agent çalıştıracak.
                type: JobType.PushBankVoucher, // Tip.
                payloadJson: json, // Payload.
                createdByUserId: createdByUserId, // Başlatan.
                ct: ct); // Token.
        }
    }
}
