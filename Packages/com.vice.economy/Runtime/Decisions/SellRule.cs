namespace Vice.Economy
{
    /// Sells one item back to the shop for half its price.
    public static class SellRule
    {
        public const string Reason = "sell";

        public static Decision Decide(Wallet wallet, in PurchaseCommand cmd, in AuthorityContext ctx)
        {
            if (ctx.Kind != AuthorityKind.StoryHost && ctx.Kind != AuthorityKind.OnlineSession)
                return Decision.Refuse(ResultCode.Unauthorized, wallet, $"{ctx.Kind} cannot create a new sale");
            if (ctx.EconomicTime < 0 || ctx.EconomicTime > AuthorityContext.MaxTimestamp)
                return Decision.Refuse(ResultCode.InvalidTime, wallet, $"economic time {ctx.EconomicTime} outside 0..{AuthorityContext.MaxTimestamp}");

            long refund = cmd.Row.Price / 2;
            long seq = wallet.Sequence + 1;
            var batch = new LedgerBatch(cmd.OperationId, Reason, seq, ctx.EconomicTime, new[]
            {
                new Posting(AccountKind.ShopSink, cmd.Row.Id, -refund),
                new Posting(AccountKind.Wallet, cmd.Buyer.ToString(), refund),
            });
            return Decision.Accept(new Wallet(wallet.Owner, wallet.Cash + refund, seq), batch);
        }
    }
}
