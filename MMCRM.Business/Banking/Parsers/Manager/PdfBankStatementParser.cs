using System.Globalization;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;
using MMCRM.Business.Banking.Models;
using MMCRM.Business.Banking.Parsers.Interface;

namespace MMCRM.Business.Banking.Parsers.Manager;

public sealed class PdfBankStatementParser : IBankStatementParser
{
    private static readonly CultureInfo Tr = new("tr-TR");
    private static readonly Regex DateRegex = new(@"\b(\d{2}\.\d{2}\.\d{4})\b", RegexOptions.Compiled);
    private static readonly Regex MoneyRegex = new(@"([-+]?\d{1,3}(\.\d{3})*,\d{2})", RegexOptions.Compiled);

    public bool CanParse(string fileName, string? contentType)
        => fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);

    public Task<List<ParsedBankLine>> ParseAsync(byte[] fileBytes, CancellationToken ct)
    {
        var result = new List<ParsedBankLine>();

        using var ms = new MemoryStream(fileBytes);
        using var doc = PdfDocument.Open(ms);

        int rowNo = 0;

        foreach (var page in doc.GetPages())
        {
            ct.ThrowIfCancellationRequested();

            var lines = (page.Text ?? string.Empty)
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrWhiteSpace(l));

            foreach (var line in lines)
            {
                rowNo++;

                var dateMatch = DateRegex.Match(line);
                if (!dateMatch.Success) continue;

                if (!DateTime.TryParseExact(dateMatch.Groups[1].Value, "dd.MM.yyyy", Tr,
                        DateTimeStyles.None, out var date))
                    continue;

                var moneyMatches = MoneyRegex.Matches(line);
                if (moneyMatches.Count < 2) continue;

                var amount = ParseMoney(moneyMatches[0].Value);
                var balance = ParseMoney(moneyMatches[^1].Value);

                decimal debit = 0m;
                decimal credit = 0m;

                if (line.Contains("borç", StringComparison.OrdinalIgnoreCase) ||
                    line.Contains("borc", StringComparison.OrdinalIgnoreCase) ||
                    line.Contains("çıkış", StringComparison.OrdinalIgnoreCase) ||
                    line.Contains("cikis", StringComparison.OrdinalIgnoreCase))
                {
                    debit = Math.Abs(amount);
                }
                else if (line.Contains("alacak", StringComparison.OrdinalIgnoreCase) ||
                         line.Contains("giriş", StringComparison.OrdinalIgnoreCase) ||
                         line.Contains("giris", StringComparison.OrdinalIgnoreCase))
                {
                    credit = Math.Abs(amount);
                }
                else
                {
                    if (amount < 0) debit = Math.Abs(amount);
                    else credit = Math.Abs(amount);
                }

                result.Add(new ParsedBankLine
                {
                    TransactionDate = date,
                    Description = line,
                    Debit = debit,
                    Credit = credit,
                    Balance = balance,
                    RowNo = rowNo
                });
            }
        }

        return Task.FromResult(result);
    }

    private static decimal ParseMoney(string s)
        => decimal.TryParse(s.Trim(), NumberStyles.Any, Tr, out var val) ? val : 0m;
}
