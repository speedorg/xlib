using System;

namespace Vice.Economy
{
    /// A catalogue sale row: what one unit of this item costs (spec 2.4). Prices are authored, not computed.
    public sealed class PriceRow
    {
        public string Id { get; }
        public long Price { get; }
        public PriceRow(string id, long price)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("id required", nameof(id));
            if (price <= 0 || price > WageRow.MaxCatalogueValue) throw new ArgumentOutOfRangeException(nameof(price));
            Id = id; Price = price;
        }
    }

    /// "Sell this owner one unit of the row, once": OperationId identifies the intent across retries.
    public readonly struct PurchaseCommand
    {
        public readonly string OperationId;
        public readonly EconomicOwner Buyer;
        public readonly PriceRow Row;
        public PurchaseCommand(string operationId, EconomicOwner buyer, PriceRow row)
        {
            if (string.IsNullOrEmpty(operationId)) throw new ArgumentException("operation id required", nameof(operationId));
            OperationId = operationId; Buyer = buyer; Row = row ?? throw new ArgumentNullException(nameof(row));
        }
        /// What the intent asks for. The same operation id with another fingerprint is a caller bug, not a retry.
        public string Fingerprint => PurchaseRule.Reason + "|" + Row.Id + "|" + Row.Price;
    }
}
