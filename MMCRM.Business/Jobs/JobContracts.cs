namespace MMCRM.Business.Jobs; // Namespace.

public enum JobClient // Job’u kim çalıştıracak? Web mi Agent mı?
{
    DesktopAgent = 1, // Logo/Netsis gibi yerel bağımlı işler Agent’ta çalışır.
    Server = 2 // Bazı işler sunucuda da çalışabilir (ileride).
}

public enum JobType // Job’un tipi (hangi iş yapılacak?)
{
    PullChartOfAccounts = 1, // ERP’den hesap planı çekme.
    PushBankVoucher = 2, // Banka ekstresinden fiş oluşturup ERP’ye yazma.
}

public enum JobStatus // Job’un durumu
{
    Queued = 1, // Kuyrukta bekliyor.
    Running = 2, // Çalışıyor.
    Succeeded = 3, // Başarılı bitti.
    Failed = 4 // Hata ile bitti.
}
