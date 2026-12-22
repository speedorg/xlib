namespace Vice.Economy
{
    /// Spec 9.8 result codes (v4 P08.3 adds RangeExceeded). Only the codes the first slice can return exist yet.
    public enum ResultCode : byte { Accepted = 0, RangeExceeded = 1, Unauthorized = 2, InvalidTime = 3 }

    /// A pure decision: the next wallet and the batch to commit, or a refusal that changes nothing.
    public sealed class Decision
    {
        public ResultCode Code { get; }
        public Wallet Next { get; }
        public LedgerBatch Batch { get; }
        public string Detail { get; }

        Decision(ResultCode code, Wallet next, LedgerBatch batch, string detail) { Code = code; Next = next; Batch = batch; Detail = detail; }

        public bool Accepted => Code == ResultCode.Accepted;
        public static Decision Accept(Wallet next, LedgerBatch batch) => new Decision(ResultCode.Accepted, next, batch, null);
        public static Decision Refuse(ResultCode code, Wallet unchanged, string detail) => new Decision(code, unchanged, null, detail);
    }
}
