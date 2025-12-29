using MMCRM.Entities.Common;
using MMCRM.Entities.Identity;

namespace MMCRM.Entities.Work
{
    public class WorkTaskAssignment : BaseEntity // Görev -> kullanıcı ataması.
    {
        public Guid TaskId { get; set; } // Hangi görev?

        public WorkTask? Task { get; set; } // EF navigation: görev.

        public Guid UserId { get; set; } // Hangi kullanıcıya atandı?

        public ApplicationUser? User { get; set; } // EF navigation: kullanıcı.
    } // WorkTaskAssignment bitti.
}
