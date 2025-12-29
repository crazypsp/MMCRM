using MMCRM.Entities.Common;
using MMCRM.Entities.Files;
using MMCRM.Entities.Identity;

namespace MMCRM.Entities.Messaging
{
    public class ChatMessage : BaseEntity // Oda içindeki mesaj.
    {
        public Guid ConversationId { get; set; } // Hangi oda?

        public Conversation? Conversation { get; set; } // EF navigation.

        public Guid SenderUserId { get; set; } // Gönderen kullanıcı id.

        public ApplicationUser? SenderUser { get; set; } // EF navigation.

        public string MessageText { get; set; } = ""; // Mesaj metni.

        public DateTime SentAtUtc { get; set; } = DateTime.UtcNow; // Gönderim zamanı UTC.

        public Guid? StoredFileId { get; set; } // Mesaja dosya eklendiyse dosya id.

        public StoredFile? StoredFile { get; set; } // EF navigation: dosya.
    } // ChatMessage bitti.
}
