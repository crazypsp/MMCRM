using MMCRM.Entities.Common;
using MMCRM.Entities.Crm;

namespace MMCRM.Entities.Work
{
    public class WorkTask : BaseEntity // Personel görevleri.
    {
        public Guid CompanyId { get; set; } // Görev hangi firmaya ait?

        public ClientCompany? Company { get; set; } // EF navigation.

        public string Title { get; set; } = ""; // Görev başlığı.

        public string Description { get; set; } = ""; // Görev açıklaması.

        public DateTime? DueDate { get; set; } // Son tarih (opsiyonel).

        public Common.TaskStatus Status { get; set; } = Common.TaskStatus.Open; // Görev durum bilgisi.

        public List<WorkTaskAssignment> Assignments { get; set; } = new(); // Atanan kullanıcılar.
    } // WorkTask bitti.
}
