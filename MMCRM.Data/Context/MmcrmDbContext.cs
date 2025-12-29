using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // IdentityDbContext'i kullanabilmek için gerekir.
using Microsoft.EntityFrameworkCore; // DbContext, DbSet, Fluent API için gerekir.
using MMCRM.Entities.Accounting; // ChartOfAccount entity'si için.
using MMCRM.Entities.Banking; // Bank entity'leri için.
using MMCRM.Entities.Crm; // Dealer/Office/Company entity'leri için.
using MMCRM.Entities.Files; // StoredFile entity'si için.
using MMCRM.Entities.Identity; // ApplicationUser/ApplicationRole için.
using MMCRM.Entities.Integration; // CompanyIntegrationProfile entity'si için.
using MMCRM.Entities.Jobs; // BackgroundJob entity'si için.
using MMCRM.Entities.Messaging; // Chat entity'leri için.
using MMCRM.Entities.Work; // Task/Document entity'leri için.

namespace MMCRM.Data.Context; // Data katmanının DbContext namespace'i.

public class MmcrmDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid> // Identity + kendi tablolarımız aynı DbContext içinde.
{
    public MmcrmDbContext(DbContextOptions<MmcrmDbContext> options) // DI üzerinden DbContext options alınır.
        : base(options) // IdentityDbContext'in constructor'ına options gönderilir.
    {
    }

    // -------------------- CRM --------------------

    public DbSet<Dealer> Dealers => Set<Dealer>(); // Bayiler tablosu.
    public DbSet<AccountantOffice> AccountantOffices => Set<AccountantOffice>(); // Mali müşavir ofisleri tablosu.
    public DbSet<ClientCompany> ClientCompanies => Set<ClientCompany>(); // Firmalar tablosu.

    // -------------------- Integration --------------------

    public DbSet<CompanyIntegrationProfile> CompanyIntegrationProfiles => Set<CompanyIntegrationProfile>(); // ERP bağlantı profilleri tablosu.

    // -------------------- Banking --------------------

    public DbSet<BankStatementImport> BankStatementImports => Set<BankStatementImport>(); // Banka import başlık tablosu.
    public DbSet<BankStatementLine> BankStatementLines => Set<BankStatementLine>(); // Banka import satırları tablosu.
    public DbSet<BankRule> BankRules => Set<BankRule>(); // Banka eşleştirme kuralları tablosu.

    // -------------------- Accounting --------------------

    public DbSet<ChartOfAccount> ChartOfAccounts => Set<ChartOfAccount>(); // Hesap planı tablosu.

    // -------------------- Work (Task/Document) --------------------

    public DbSet<WorkTask> WorkTasks => Set<WorkTask>(); // Görev tablosu.
    public DbSet<WorkTaskAssignment> WorkTaskAssignments => Set<WorkTaskAssignment>(); // Görev atama tablosu.
    public DbSet<CompanyDocument> CompanyDocuments => Set<CompanyDocument>(); // Evrak tablosu.

    // -------------------- Messaging --------------------

    public DbSet<Conversation> Conversations => Set<Conversation>(); // Yazışma odaları tablosu.
    public DbSet<ConversationParticipant> ConversationParticipants => Set<ConversationParticipant>(); // Oda katılımcıları tablosu.
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>(); // Mesajlar tablosu.

    // -------------------- Files --------------------

    public DbSet<StoredFile> StoredFiles => Set<StoredFile>(); // Sistemde saklanan dosyalar tablosu.

    // -------------------- Jobs --------------------

    public DbSet<BackgroundJob> BackgroundJobs => Set<BackgroundJob>(); // Job kuyruğu tablosu.

    public object Companies { get; set; }

    protected override void OnModelCreating(ModelBuilder builder) // EF Core model yapılandırması burada yapılır.
    {
        base.OnModelCreating(builder); // Identity tablolarının (AspNetUsers, AspNetRoles...) yapılandırmasını ekler.

        // ===================== Identity ilişkileri =====================

        builder.Entity<ApplicationUser>(e => // ApplicationUser için Fluent config başlatır.
        {
            e.HasOne(x => x.Dealer) // User -> Dealer navigation.
             .WithMany() // Dealer tarafında User koleksiyonu tutmuyoruz (isteğe bağlı eklenebilir).
             .HasForeignKey(x => x.DealerId) // FK alanı.
             .OnDelete(DeleteBehavior.Restrict); // Bayi silinirse user'lar silinmesin (kayıp olmasın).

            e.HasOne(x => x.AccountantOffice) // User -> Office navigation.
             .WithMany() // Office tarafında User koleksiyonu yok.
             .HasForeignKey(x => x.AccountantOfficeId) // FK alanı.
             .OnDelete(DeleteBehavior.Restrict); // Ofis silinirse user silinmesin.

            e.HasOne(x => x.Company) // User -> Company navigation.
             .WithMany() // Company tarafında User koleksiyonu yok.
             .HasForeignKey(x => x.CompanyId) // FK alanı.
             .OnDelete(DeleteBehavior.Restrict); // Firma silinirse user silinmesin.
        });

        // ===================== CRM =====================

        builder.Entity<Dealer>(e => // Dealer yapılandırması.
        {
            e.Property(x => x.Name) // Name kolonunu seç.
             .HasMaxLength(200) // Maksimum uzunluk (veri kalitesi).
             .IsRequired(); // Boş geçilemesin.

            e.Property(x => x.Code) // Code kolonunu seç.
             .HasMaxLength(50) // Bayi kodu için yeterli alan.
             .IsRequired(); // Boş geçilemesin.

            e.HasIndex(x => x.Code) // Code alanına index.
             .IsUnique(); // Bayi kodu benzersiz olsun.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete: IsDeleted=true olanları default sorgularda getirme.
        });

        builder.Entity<AccountantOffice>(e => // AccountantOffice yapılandırması.
        {
            e.Property(x => x.Title) // Ünvan.
             .HasMaxLength(250) // Uzunluk.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.TaxNo) // Vergi no.
             .HasMaxLength(20) // 10-11 hane + boşluk ihtimali.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.Phone) // Telefon.
             .HasMaxLength(30); // Zorunlu yapmadık.

            e.Property(x => x.Email) // Email.
             .HasMaxLength(200); // Zorunlu yapmadık.

            e.HasOne(x => x.Dealer) // Office -> Dealer.
             .WithMany(x => x.AccountantOffices) // Dealer içinde offices listesi var.
             .HasForeignKey(x => x.DealerId) // FK.
             .OnDelete(DeleteBehavior.Restrict); // Bayi silinince ofisleri otomatik silme (kontrollü silme isteriz).

            e.HasIndex(x => new { x.DealerId, x.TaxNo }) // Bayi içinde vergi no index.
             .IsUnique(); // Aynı bayide aynı taxno ile 2 ofis olmasın.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        builder.Entity<ClientCompany>(e => // ClientCompany yapılandırması.
        {
            e.Property(x => x.Name) // Firma adı.
             .HasMaxLength(250) // Uzunluk.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.TaxNo) // VKN/TCKN.
             .HasMaxLength(20) // Uzunluk.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.Address) // Adres.
             .HasMaxLength(1000); // Uzun adres ihtimali.

            e.HasOne(x => x.Dealer) // Company -> Dealer.
             .WithMany() // Dealer tarafında Company koleksiyonu yok.
             .HasForeignKey(x => x.DealerId) // FK.
             .OnDelete(DeleteBehavior.Restrict); // Bayi silinince firma silinmesin.

            e.HasOne(x => x.AccountantOffice) // Company -> Office.
             .WithMany(x => x.Companies) // Office tarafında Companies listesi var.
             .HasForeignKey(x => x.AccountantOfficeId) // FK.
             .OnDelete(DeleteBehavior.Restrict); // Ofis silinince firmalar silinmesin.

            e.HasIndex(x => x.TaxNo) // TaxNo index.
             .IsUnique(); // Ülkede VKN tekil varsayımı ile unique yaptık.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        // ===================== Integration =====================

        builder.Entity<CompanyIntegrationProfile>(e => // Integration profile yapılandırması.
        {
            e.Property(x => x.ProfileName) // Profil adı.
             .HasMaxLength(200) // Uzunluk.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.ConnectionJson) // Bağlantı JSON.
             .HasColumnType("nvarchar(max)") // Büyük JSON saklayabiliriz.
             .IsRequired(); // Zorunlu.

            e.HasOne(x => x.Company) // Profile -> Company.
             .WithMany(x => x.IntegrationProfiles) // Company tarafında profile listesi var.
             .HasForeignKey(x => x.CompanyId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Firma silinirse profilleri de sil (mantıklı).

            e.HasIndex(x => new { x.CompanyId, x.IsActive }) // Firma bazında aktif profil araması için index.
             .HasDatabaseName("IX_CompanyIntegrationProfile_Company_Active"); // Index adı.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        // ===================== Banking =====================

        builder.Entity<BankStatementImport>(e => // Import başlığı.
        {
            e.Property(x => x.OriginalFileName) // Dosya adı.
             .HasMaxLength(260) // Windows path limitlerine uygun.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.FileHash) // Hash.
             .HasMaxLength(128) // SHA-256 hex gibi.
             .IsRequired(); // Zorunlu.

            e.HasOne(x => x.Company) // Import -> Company.
             .WithMany() // Company tarafında import koleksiyonu yok (istersen eklenir).
             .HasForeignKey(x => x.CompanyId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Firma silinirse importlar da silinebilir.

            e.HasIndex(x => new { x.CompanyId, x.FileHash }) // Aynı firmada aynı dosya tekrar import edilmesin.
             .IsUnique(); // Unique.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        builder.Entity<BankStatementLine>(e => // Import satırı.
        {
            e.Property(x => x.Description) // Açıklama.
             .HasMaxLength(2000) // Uzun açıklamalar olabilir.
             .IsRequired(); // Boş olmasın.

            e.HasOne(x => x.Import) // Line -> Import.
             .WithMany(x => x.Lines) // Import içinde Lines koleksiyonu var.
             .HasForeignKey(x => x.ImportId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Import silinirse satırlar da silinsin.

            e.HasIndex(x => new { x.ImportId, x.TransactionDate }) // Import + tarih araması için index.
             .HasDatabaseName("IX_BankLine_Import_Date"); // Index adı.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        builder.Entity<BankRule>(e => // BankRule yapılandırması.
        {
            e.Property(x => x.ContainsText) // İçeriyorsa kural çalışır.
             .HasMaxLength(250) // Çok uzun olmasın.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.BankAccountCode) // Banka hesap kodu.
             .HasMaxLength(50) // Hesap kodu.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.CounterAccountCode) // Karşı hesap kodu.
             .HasMaxLength(50) // Hesap kodu.
             .IsRequired(); // Zorunlu.

            e.HasOne(x => x.Company) // Rule -> Company.
             .WithMany() // Company tarafında kural koleksiyonu yok.
             .HasForeignKey(x => x.CompanyId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Firma silinirse kurallar da silinsin.

            e.HasIndex(x => new { x.CompanyId, x.ContainsText }) // Firma + contains text araması için index.
             .HasDatabaseName("IX_BankRule_Company_Text"); // Index adı.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        // ===================== Accounting =====================

        builder.Entity<ChartOfAccount>(e => // Hesap planı yapılandırması.
        {
            e.Property(x => x.Code) // Hesap kodu.
             .HasMaxLength(50) // Kod.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.Name) // Hesap adı.
             .HasMaxLength(250) // Ad.
             .IsRequired(); // Zorunlu.

            e.HasOne(x => x.Company) // COA -> Company.
             .WithMany() // Company tarafında COA koleksiyonu yok.
             .HasForeignKey(x => x.CompanyId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Firma silinirse COA da silinir.

            e.HasIndex(x => new { x.CompanyId, x.Code }) // Aynı firmada aynı kod tekrarlanmasın.
             .IsUnique(); // Unique.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        // ===================== Files =====================

        builder.Entity<StoredFile>(e => // StoredFile yapılandırması.
        {
            e.Property(x => x.FileName) // Orijinal dosya adı.
             .HasMaxLength(260) // Dosya adı limiti.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.ContentType) // MIME.
             .HasMaxLength(150) // Uygun uzunluk.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.StoragePath) // Disk/S3 yolu.
             .HasMaxLength(1000) // Uzun path olabilir.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.Sha256) // Hash.
             .HasMaxLength(128) // Hash uzunluğu.
             .IsRequired(); // Zorunlu.

            e.HasIndex(x => x.Sha256) // Hash index.
             .IsUnique(false); // İstersen dedup yaparsın, şimdilik unique zorunlu değil.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        // ===================== Work (Task/Document) =====================

        builder.Entity<WorkTask>(e => // WorkTask yapılandırması.
        {
            e.Property(x => x.Title) // Başlık.
             .HasMaxLength(250) // Uzunluk.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.Description) // Açıklama.
             .HasMaxLength(4000); // Uzun açıklama.

            e.HasOne(x => x.Company) // Task -> Company.
             .WithMany() // Company tarafında task koleksiyonu yok.
             .HasForeignKey(x => x.CompanyId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Firma silinirse görevler de silinebilir.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        builder.Entity<WorkTaskAssignment>(e => // Assignment yapılandırması.
        {
            e.HasOne(x => x.Task) // Assignment -> Task.
             .WithMany(x => x.Assignments) // Task içinde Assignments listesi var.
             .HasForeignKey(x => x.TaskId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Task silinirse assignment silinsin.

            e.HasOne(x => x.User) // Assignment -> User.
             .WithMany() // User tarafında assignment koleksiyonu yok.
             .HasForeignKey(x => x.UserId) // FK.
             .OnDelete(DeleteBehavior.Restrict); // Kullanıcı silinirse assignment otomatik silinmesin.

            e.HasIndex(x => new { x.TaskId, x.UserId }) // Aynı kullanıcı aynı göreve iki kez atanmasın.
             .IsUnique(); // Unique.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        builder.Entity<CompanyDocument>(e => // Document yapılandırması.
        {
            e.Property(x => x.Name) // Evrak adı.
             .HasMaxLength(250) // Uzunluk.
             .IsRequired(); // Zorunlu.

            e.Property(x => x.Category) // Kategori.
             .HasMaxLength(150) // Uzunluk.
             .IsRequired(); // Zorunlu.

            e.HasOne(x => x.Company) // Document -> Company.
             .WithMany() // Company tarafında doc koleksiyonu yok.
             .HasForeignKey(x => x.CompanyId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Firma silinirse evraklar silinebilir.

            e.HasOne(x => x.StoredFile) // Document -> StoredFile.
             .WithMany() // StoredFile tarafında doc koleksiyonu yok.
             .HasForeignKey(x => x.StoredFileId) // FK.
             .OnDelete(DeleteBehavior.SetNull); // Dosya silinirse evrak kaydı kalsın, file null olsun.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        // ===================== Messaging =====================

        builder.Entity<Conversation>(e => // Conversation yapılandırması.
        {
            e.Property(x => x.Title) // Oda başlığı.
             .HasMaxLength(250) // Uzunluk.
             .IsRequired(); // Zorunlu.

            e.HasOne(x => x.Company) // Conversation -> Company.
             .WithMany() // Company tarafında conversation koleksiyonu yok.
             .HasForeignKey(x => x.CompanyId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Firma silinirse konuşmalar silinir.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        builder.Entity<ConversationParticipant>(e => // Participant yapılandırması.
        {
            e.HasOne(x => x.Conversation) // Participant -> Conversation.
             .WithMany(x => x.Participants) // Conversation içinde Participants listesi var.
             .HasForeignKey(x => x.ConversationId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Conversation silinirse participant silinir.

            e.HasOne(x => x.User) // Participant -> User.
             .WithMany() // User tarafında participant koleksiyonu yok.
             .HasForeignKey(x => x.UserId) // FK.
             .OnDelete(DeleteBehavior.Restrict); // User silinirse participant otomatik silinmesin.

            e.HasIndex(x => new { x.ConversationId, x.UserId }) // Aynı kullanıcı aynı odaya iki kez eklenmesin.
             .IsUnique(); // Unique.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        builder.Entity<ChatMessage>(e => // ChatMessage yapılandırması.
        {
            e.Property(x => x.MessageText) // Mesaj metni.
             .HasMaxLength(4000) // Uzunluk.
             .IsRequired(); // Zorunlu.

            e.HasOne(x => x.Conversation) // Message -> Conversation.
             .WithMany(x => x.Messages) // Conversation içinde Messages listesi var.
             .HasForeignKey(x => x.ConversationId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Conversation silinirse mesajlar silinir.

            e.HasOne(x => x.SenderUser) // Message -> Sender user.
             .WithMany() // User tarafında messages koleksiyonu yok.
             .HasForeignKey(x => x.SenderUserId) // FK.
             .OnDelete(DeleteBehavior.Restrict); // User silinince mesajlar silinmesin.

            e.HasOne(x => x.StoredFile) // Message -> File.
             .WithMany() // File tarafında message koleksiyonu yok.
             .HasForeignKey(x => x.StoredFileId) // FK.
             .OnDelete(DeleteBehavior.SetNull); // Dosya silinirse mesaj metni kalsın, file null olsun.

            e.HasIndex(x => new { x.ConversationId, x.SentAtUtc }) // Mesajları konuşma içinde tarih sırası ile çekmek için index.
             .HasDatabaseName("IX_ChatMessage_Conversation_SentAt"); // Index adı.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });

        // ===================== Jobs =====================

        builder.Entity<BackgroundJob>(e => // Job yapılandırması.
        {
            e.Property(x => x.PayloadJson) // Job payload.
             .HasColumnType("nvarchar(max)") // Büyük JSON.
             .IsRequired(); // Zorunlu.

            e.HasOne(x => x.Company) // Job -> Company.
             .WithMany() // Company tarafında job koleksiyonu yok.
             .HasForeignKey(x => x.CompanyId) // FK.
             .OnDelete(DeleteBehavior.Cascade); // Firma silinirse joblar silinebilir.

            e.HasIndex(x => new { x.Status, x.CreatedAtUtc2 }) // Pending jobları FIFO çekmek için index.
             .HasDatabaseName("IX_BackgroundJob_Status_Created"); // Index adı.

            e.HasIndex(x => new { x.CompanyId, x.CreatedAtUtc2 }) // Firma job takip ekranı için index.
             .HasDatabaseName("IX_BackgroundJob_Company_Created"); // Index adı.

            e.HasQueryFilter(x => !x.IsDeleted); // Soft delete filter.
        });
    }
}
