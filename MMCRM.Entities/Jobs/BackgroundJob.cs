using MMCRM.Entities.Common;
using MMCRM.Entities.Crm;

namespace MMCRM.Entities.Jobs
{
    public class BackgroundJob : BaseEntity // Kuyruk işi.
    {
        public Guid CompanyId { get; set; } // Job hangi firmaya ait?

        public ClientCompany? Company { get; set; } // EF navigation.

        public JobType JobType { get; set; } // Job türü (COA çek / Bank fiş yaz).

        public JobStatus Status { get; set; } = JobStatus.Pending; // Başlangıçta pending.

        public string PayloadJson { get; set; } = "{}"; // Job parametreleri (importId, banka hesap kodu vb).

        public int ProgressPercent { get; set; } = 0; // UI progress göstermek için 0-100.

        public string? LastMessage { get; set; } // Job'un son log mesajı (UI toast/job ekranı).

        public DateTime CreatedAtUtc2 { get; set; } = DateTime.UtcNow; // Job yaratılma zamanı.

        public DateTime? StartedAtUtc { get; set; } // Çalışmaya başladığı an.

        public DateTime? FinishedAtUtc { get; set; } // Bittiği an.

        public string? Error { get; set; } // Hata olduysa hata mesajı.
        public int Type { get; set; }
        public int Client { get; set; }
        public string? Message { get; set; }
    } // BackgroundJob bitti.
}
