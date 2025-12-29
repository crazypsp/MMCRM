using MMCRM.Business.Banking.Parsers.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMCRM.Business.Banking.Parsers.Manager
{
    public sealed class BankStatementParserFactory // Uygun parser seçmek için factory.
    {
        private readonly IEnumerable<IBankStatementParser> _parsers; // Sisteme kayıtlı parser’lar.

        public BankStatementParserFactory(IEnumerable<IBankStatementParser> parsers) // DI ile hepsini alırız.
        {
            _parsers = parsers; // Alanı doldururuz.
        }

        public IBankStatementParser Resolve(string fileName, string? contentType) // Uygun parser bulur.
        {
            var parser = _parsers.FirstOrDefault(p => p.CanParse(fileName, contentType)); // Uyan ilk parser.
            if (parser is null) // Hiçbiri uymadıysa.
            {
                throw new InvalidOperationException("Dosya tipi desteklenmiyor (Excel/PDF bekleniyor)."); // Açık hata.
            }

            return parser; // Parser döner.
        }
    }
}
