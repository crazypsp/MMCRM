using MMCRM.Business.Banking.Models; // ParsedBankLine için.

namespace MMCRM.Business.Banking.Parsers.Interface
{
    public interface IBankStatementParser
    {
        bool CanParse(string fileName, string? contentType); // Bu parser bu dosyayı okuyabilir mi?
        Task<List<ParsedBankLine>> ParseAsync(byte[] fileBytes, CancellationToken ct); // Okur ve normalize satır listesi döner.
    }
}
