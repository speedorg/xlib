namespace Vice.Economy
{
    /// One spendable balance (spec 2.1), immutable. A decision returns the next wallet; nothing mutates in place.
    public sealed class Wallet
    {
        public EconomicOwner Owner { get; }
        public long Cash { get; }
        /// Ledger entries applied to this wallet so far (the next batch gets Sequence + 1).
        public long Sequence { get; }

        public Wallet(EconomicOwner owner, long cash, long sequence)
        {
            if (cash < 0) throw new System.ArgumentOutOfRangeException(nameof(cash));
            if (sequence < 0) throw new System.ArgumentOutOfRangeException(nameof(sequence));
            Owner = owner; Cash = cash; Sequence = sequence;
        }

        public static Wallet Open(EconomicOwner owner) => new Wallet(owner, 0, 0);
    }
}
