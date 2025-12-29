using Microsoft.EntityFrameworkCore; // DbContextOptionsBuilder için.
using Microsoft.EntityFrameworkCore.Design; // IDesignTimeDbContextFactory için.
using MMCRM.Data.Context; // MmcrmDbContext için.

namespace MMCRM.Data.DesignTime; // DesignTime namespace.

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MmcrmDbContext> // EF Tools bu sınıfı migration sırasında kullanır.
{
    public MmcrmDbContext CreateDbContext(string[] args) // EF tool bu metodu çağırır.
    {
        var optionsBuilder = new DbContextOptionsBuilder<MmcrmDbContext>(); // Options builder oluşturur.

        // Buradaki connection string migration için "tasarım zamanı" bağlantısıdır.
        // Gerçek ortamda API projelerinin appsettings.json içindeki connection string kullanılacak.
        optionsBuilder.UseSqlServer( // SQL Server provider seçilir.
            "Server=.\\SQLEXPRESS;Database=MMCRM;Trusted_Connection=True;TrustServerCertificate=True" // Basit yerel örnek.
        );

        return new MmcrmDbContext(optionsBuilder.Options); // DbContext instance döndürür.
    }
}
