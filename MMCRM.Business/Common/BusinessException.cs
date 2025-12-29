namespace MMCRM.Business.Common; // Bu dosyanın namespace’ini Business katmanına sabitliyoruz.

public class BusinessException : Exception // Tüm iş kuralı hataları için ortak “base” exception.
{
    public BusinessException(string message) : base(message) // Sadece mesajla yakalayabileceğimiz en basit constructor.
    {
    } // Constructor biter.
} // Sınıf biter.

public sealed class NotFoundException : BusinessException // Kayıt bulunamadı durumunu tek tip yönetmek için.
{
    public NotFoundException(string message) : base(message) // Mesajı base sınıfa gönderiyoruz.
    {
    } // Constructor biter.
} // Sınıf biter.

public sealed class ValidationException : BusinessException // Validasyon hatalarını tek tip fırlatmak için.
{
    public ValidationException(string message) : base(message) // Mesajı base sınıfa gönderiyoruz.
    {
    } // Constructor biter.
} // Sınıf biter.
