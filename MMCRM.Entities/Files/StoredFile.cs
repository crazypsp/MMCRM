using MMCRM.Entities.Common;

namespace MMCRM.Entities.Files
{
    public class StoredFile : BaseEntity // Sistemde saklanan dosyanın metadata tablosu.
    {
        public string FileName { get; set; } = ""; // Orijinal dosya adı.

        public string ContentType { get; set; } = ""; // MIME type (application/pdf, image/png vb).

        public long SizeBytes { get; set; } // Dosya boyutu.

        public string StoragePath { get; set; } = ""; // Dosyanın kaydedildiği yol (disk, s3 vb).

        public string Sha256 { get; set; } = ""; // Dosya hash (aynı dosya kontrolü için).

        public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow; // Yükleme zamanı UTC.
    } // StoredFile bitti.
}
