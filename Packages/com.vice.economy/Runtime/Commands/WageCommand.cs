using System;

namespace Vice.Economy
{
    /// A catalogue employment row: what one completion of this job pays (spec 2.4). Amounts are authored, not computed.
    public sealed class WageRow
    {
        public const long MaxCatalogueValue = 1_000_000_000;   // v4 P08.1 individual catalogue monetary value
        public string Id { get; }
        public long Amount { get; }
        public WageRow(string id, long amount)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("id required", nameof(id));
            if (amount <= 0 || amount > MaxCatalogueValue) throw new ArgumentOutOfRangeException(nameof(amount));
            Id = id; Amount = amount;
        }
    }

    /// "Pay this owner the wage of this employment row, once": OperationId identifies the intent across retries.
    public readonly struct WageCommand
    {
        public readonly string OperationId;
        public readonly EconomicOwner Payee;
        public readonly WageRow Row;
        public WageCommand(string operationId, EconomicOwner payee, WageRow row)
        {
            if (string.IsNullOrEmpty(operationId)) throw new ArgumentException("operation id required", nameof(operationId));
            OperationId = operationId; Payee = payee; Row = row ?? throw new ArgumentNullException(nameof(row));
        }
    }
}
