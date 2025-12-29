using MMCRM.Entities.Banking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMCRM.Business.Banking.Interface
{
    public interface IBankImportManager // Import iş katmanı sözleşmesi.
    {
        Task<BankStatementImport> ImportAsync( // Excel/PDF’yi parse edip DB’ye kaydeder.
            Guid companyId, // Firma kimliği.
            string fileName, // Dosya adı.
            byte[] fileBytes, // Dosya içeriği.
            Guid createdByUserId, // Import’u başlatan kullanıcı.
            CancellationToken ct); // İptal token’ı.
    }
}
