

namespace MMCRM.Entities.Common // BaseEntity tüm entity'ler için ortak olduğundan ortak namespace'te tutulur.
{
    public abstract class BaseEntity // Tüm tablolarda olacak ortak alanları toplar.
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Primary key: GUID seçtik (multi-tenant senaryolarda rahat taşınır).

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow; // Kaydın oluşturulduğu zamanı UTC olarak tutar.

        public Guid? CreatedByUserId { get; set; } // Kaydı oluşturan kullanıcı id (opsiyonel: sistem de oluşturabilir).

        public DateTime? UpdatedAtUtc { get; set; } // Kaydın güncellendiği zaman (null ise hiç güncellenmemiştir).

        public Guid? UpdatedByUserId { get; set; } // Kaydı güncelleyen kullanıcı id.

        public bool IsDeleted { get; set; } = false; // Soft delete: silmek yerine işaretleyerek veri kaybını önler.
    } // BaseEntity bitti.
}
