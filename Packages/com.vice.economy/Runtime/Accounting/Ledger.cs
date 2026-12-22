using System;
using System.Collections.Generic;

namespace Vice.Economy
{
    /// Where a posting lands: a player's wallet, or the source account money comes from (an employer, a shop).
    public enum AccountKind : byte { Wallet = 1, EmploymentSource = 2 }

    public readonly struct Posting
    {
        public readonly AccountKind Kind;
        public readonly string Account;   // owner key for wallets, catalogue row id for sources
        public readonly long Delta;
        public Posting(AccountKind kind, string account, long delta) { Kind = kind; Account = account; Delta = delta; }
        public override string ToString() => $"{Kind}:{Account} {(Delta >= 0 ? "+" : "")}{Delta}";
    }

    /// One committed economic effect (spec 12.8, 15.4): its postings sum to zero, so money is never created or lost
    /// inside the ledger; it only moves between a source and a wallet.
    public sealed class LedgerBatch
    {
        public string OperationId { get; }
        public string Reason { get; }
        public long Sequence { get; }
        public long EconomicTime { get; }
        public IReadOnlyList<Posting> Postings { get; }

        public LedgerBatch(string operationId, string reason, long sequence, long economicTime, Posting[] postings)
        {
            long sum = 0;
            foreach (var p in postings) sum = checked(sum + p.Delta);
            if (sum != 0) throw new InvalidOperationException($"ledger batch {operationId} does not balance ({sum})");
            OperationId = operationId; Reason = reason; Sequence = sequence; EconomicTime = economicTime;
            Postings = Array.AsReadOnly((Posting[])postings.Clone());
        }
    }
}
