using MMCRM.Entities.Jobs;


namespace MMCRM.Business.Jobs.Interface
{
    public interface IJobManager
    {
        Task<BackgroundJob> EnqueueAsync( // Yeni job oluşturup kuyruğa atar.
       Guid companyId, // İşin hangi firmaya ait olduğunu belirler.
       JobClient client, // İşin nerede çalışacağını belirler (Agent/Server).
       JobType type, // İşin tipini belirler.
       string payloadJson, // Job’un çalışması için gereken veriyi JSON taşıyoruz.
       Guid createdByUserId, // Job’u başlatan kullanıcı.
       CancellationToken ct); // İptal token’ı.
        Task<BackgroundJob?> GetAsync( // Job detayını getirir.
            Guid jobId, // Job kimliği.
            CancellationToken ct); // İptal token’ı.

        Task<List<BackgroundJob>> ListCompanyJobsAsync( // Firmanın job listesini getirir.
            Guid companyId, // Firma kimliği.
            int take, // Kaç kayıt alacağız.
            CancellationToken ct); // İptal token’ı.

        Task<BackgroundJob?> ClaimNextAsync( // Desktop Agent’ın sıradaki işi “üzerine alması”.
            Guid officeId, // Agent hangi mali müşavir ofisine bağlıysa o officeId.
            CancellationToken ct); // İptal token’ı.

        Task UpdateProgressAsync( // Job ilerlemesini günceller.
            Guid jobId, // Job kimliği.
            JobStatus status, // Yeni durum.
            int progressPercent, // % kaçta?
            string? message, // UI’da gösterilecek kısa mesaj.
            string? error, // Hata varsa metni.
            CancellationToken ct); // İptal token’ı.
    }
}
