using Microsoft.Extensions.DependencyInjection;
using MMCRM.Business.Banking.Interface;
using MMCRM.Business.Banking.Manager;
using MMCRM.Business.Banking.Parsers.Interface;
using MMCRM.Business.Banking.Parsers.Manager;
using MMCRM.Business.Jobs.Interface;
using MMCRM.Business.Jobs.Manager;
using MMCRM.Business.Transfers.Interface;
using MMCRM.Business.Transfers.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMCRM.Business
{
    public static class DependencyInjection // Business servislerini kolay register etmek için.
    {
        public static IServiceCollection AddBusiness(this IServiceCollection services) // Extension method.
        {
            services.AddScoped<IJobManager, JobManager>(); // Job işlemleri DI’a eklenir.
            services.AddScoped<IBankImportManager, BankImportManager>(); // Import işlemleri DI’a eklenir.
            services.AddScoped<ITransferManager, TransferManager>(); // Transfer/job enqueue işlemleri DI’a eklenir.

            services.AddSingleton<IBankStatementParser, ExcelBankStatementParser>(); // Excel parser singleton (stateless).
            services.AddSingleton<IBankStatementParser, PdfBankStatementParser>(); // PDF parser singleton (stateless).
            services.AddSingleton<BankStatementParserFactory>(); // Factory singleton.

            return services; // Zincirleme kullanım için geri dön.
        }
    }
}
