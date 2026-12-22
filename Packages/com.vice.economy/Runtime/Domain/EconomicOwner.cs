using System;

namespace Vice.Economy
{
    /// The one economic-owner key (spec v4 P05.1): an economy namespace plus the account inside it. Every wallet, ledger
    /// sequence and operation is scoped by it, so the same account in two namespaces never shares money.
    public readonly struct EconomicOwner : IEquatable<EconomicOwner>, IComparable<EconomicOwner>
    {
        public readonly string Namespace, Account;
        public EconomicOwner(string ns, string account)
        {
            if (string.IsNullOrEmpty(ns)) throw new ArgumentException("namespace required", nameof(ns));
            if (string.IsNullOrEmpty(account)) throw new ArgumentException("account required", nameof(account));
            Namespace = ns; Account = account;
        }
        public bool Equals(EconomicOwner o) => string.Equals(Namespace, o.Namespace, StringComparison.Ordinal) && string.Equals(Account, o.Account, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is EconomicOwner o && Equals(o);
        public override int GetHashCode() => unchecked((Namespace?.GetHashCode() ?? 0) * 397 ^ (Account?.GetHashCode() ?? 0));
        public int CompareTo(EconomicOwner o)
        {
            int c = string.CompareOrdinal(Namespace, o.Namespace);
            return c != 0 ? c : string.CompareOrdinal(Account, o.Account);
        }
        public override string ToString() => Namespace + "/" + Account;
    }
}
