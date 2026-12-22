using System.Linq;
using System.Text;

namespace Vice.Economy
{
    /// The ledger evidence text of one accepted wage (spec v4 P15.1 session 1 layout). The game logs it and the headless
    /// tests build it from the same decision, so ECON_HEADLESS_GAME_VECTOR_EQUAL compares two strings.
    public static class LedgerVector
    {
        public static string Wage(long openingCash, Decision d)
        {
            if (d == null || !d.Accepted) return "refused " + (d?.Code.ToString() ?? "null");
            var sb = new StringBuilder();
            sb.Append("Opening wallet ").Append(openingCash).Append('|');
            sb.Append("Authorized wage ").Append(d.Batch.Postings.Single(p => p.Kind == AccountKind.Wallet).Delta).Append('|');
            foreach (var p in d.Batch.Postings)
                sb.Append(p.Kind == AccountKind.Wallet ? "Wallet posting " : "Employment source ").Append(p.Delta >= 0 ? "+" : "").Append(p.Delta).Append('|');
            sb.Append("Closing wallet ").Append(d.Next.Cash);
            return sb.ToString();
        }
    }
}
