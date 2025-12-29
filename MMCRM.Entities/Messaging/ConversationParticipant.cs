using MMCRM.Entities.Common;
using MMCRM.Entities.Identity;

namespace MMCRM.Entities.Messaging
{
    public class ConversationParticipant : BaseEntity // Odaya katılan kullanıcı.
    {
        public Guid ConversationId { get; set; } // Hangi oda?

        public Conversation? Conversation { get; set; } // EF navigation.

        public Guid UserId { get; set; } // Hangi kullanıcı?

        public ApplicationUser? User { get; set; } // EF navigation.
    } // ConversationParticipant bitti.
}
