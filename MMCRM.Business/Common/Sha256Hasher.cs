using System.Security.Cryptography; // SHA256 implementasyonu için gerekli.
using System.Text; // Byte/string dönüşümleri için gerekli.

namespace MMCRM.Business.Common; // Namespace.

public static class Sha256Hasher // Dosya hash’i gibi işleri statik yardımcı sınıfla yapacağız.
{
    public static string ComputeHex(byte[] bytes) // Byte dizisini SHA256 ile özetleyip hex string döndürür.
    {
        using var sha = SHA256.Create(); // SHA256 instance oluşturur (dispose edilmesi gerekir).
        var hash = sha.ComputeHash(bytes); // Hash hesaplar.
        var sb = new StringBuilder(hash.Length * 2); // Hex string için yeterli kapasite açar.

        foreach (var b in hash) // Hash byte’larını gezer.
        {
            sb.Append(b.ToString("x2")); // Her byte’ı 2 haneli hex olarak ekler.
        }

        return sb.ToString(); // Hex string döner.
    }
}
