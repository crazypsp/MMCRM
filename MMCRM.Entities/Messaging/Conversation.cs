using MMCRM.Entities.Common;
using MMCRM.Entities.Crm;

namespace MMCRM.Entities.Messaging
{
    public class Conversation : BaseEntity // Yazışma odası.
    {
        public Guid CompanyId { get; set; } // Oda hangi firmaya bağlı?

        public ClientCompany? Company { get; set; } // EF navigation.

        public string Title { get; set; } = ""; // Konu başlığı.

        public List<ConversationParticipant> Participants { get; set; } = new(); // Katılımcılar.

        public List<ChatMessage> Messages { get; set; } = new(); // Mesajlar.
    } // Conversation bitti.
}
