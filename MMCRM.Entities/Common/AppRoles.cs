

namespace MMCRM.Entities.Common  // Bu dosyadaki tiplerin bulunduğu namespace'i belirler.
{
    public static class AppRoles // Uygulamadaki rol isimlerini tek merkezden yönetmek için static sınıf.
    {
        public const string Admin = "Admin"; // Sistem yöneticisi: tüm rolleri/ekranları yönetir.
        public const string Bayi = "Bayi"; // Bayi: kendi mali müşavirlerini yönetir.
        public const string MaliMusavir = "MaliMusavir"; // Mali Müşavir: kendi firmalarını yönetir.
        public const string MaliMusavirPersoneli = "MaliMusavirPersoneli"; // Personel: görev/evrak/chat işlemleri yapar.
        public const string Firma = "Firma"; // Firma kullanıcıları: evrak/chat gibi sınırlı modülleri kullanır.
    }
}
