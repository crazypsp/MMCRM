

namespace MMCRM.Entities.Common   // Ortak enumlar için namespace.
{
    public enum ErpSystemType // Firmanın kullandığı muhasebe/ERP türünü belirtir.
    {
        ZirveMaliMusavir = 1, // Zirve Mali Müşavir (SQL tabanlı DB şeması var).
        Zirve = 2, // Zirve (ticari vb.) - çoğunlukla SQL tabanlı varsayılır.
        Luca = 3, // Luca - genellikle login/web servis yaklaşımı.
        Micro = 4, // Micro - çoğunlukla SQL tabanlı varsayılır.
        LogoTiger = 5, // Logo Tiger - Logo Objects (COM) ile iletişim.
        LogoGo3 = 6, // Logo Go3 - bazı kurulumlarda SQL/servis hibrit olabilir.
        Netsis = 7 // Netsis - NetOpenX (COM) ile iletişim.
    } // Enum bitti.
    public enum JobType // Kuyruğa atılabilecek iş türleri.
    {
        PullChartOfAccounts = 1, // ERP'den hesap planı çekme işi.
        PushBankVoucher = 2 // Banka ekstresinden fiş oluşturup ERP'ye yazma işi.
    } // Enum bitti.

    public enum JobStatus // Job'un yaşam döngüsü durumları.
    {
        Pending = 1, // Job kuyruğa alındı ve agent bekliyor.
        Running = 2, // Agent job'u aldı, çalıştırıyor.
        Succeeded = 3, // Job başarıyla tamamlandı.
        Failed = 4 // Job hata ile bitti.
    } // Enum bitti.

    public enum TaskStatus // Görev durumları.
    {
        Open = 1, // Yeni/açık görev.
        InProgress = 2, // Üzerinde çalışılıyor.
        Done = 3 // Tamamlandı.
    } // Enum bitti.

    public enum DocumentStatus // Evrak takip durumları.
    {
        Waiting = 1, // Evrak bekleniyor.
        Received = 2, // Evrak geldi.
        Approved = 3 // Evrak onaylandı.
    } // Enum bitti.
}
