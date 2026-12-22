namespace Vice.Economy
{
    /// The shared purchase rule (v4 P15.1 session 3). It moves money only: the caller grants the item when the decision is
    /// accepted and not a replay.
    public static class PurchaseRule
    {
        public const string Reason = "purchase";

        public static Decision Decide(Wallet wallet, in PurchaseCommand cmd, in AuthorityContext ctx)
        {
            if (!wallet.Owner.Equals(cmd.Buyer))
                return Decision.Refuse(ResultCode.Unauthorized, wallet, $"wallet {wallet.Owner} is not the buyer {cmd.Buyer}");
            if (ctx.Kind != AuthorityKind.StoryHost && ctx.Kind != AuthorityKind.OnlineSession)
                return Decision.Refuse(ResultCode.Unauthorized, wallet, $"{ctx.Kind} cannot create a new purchase");
            if (ctx.EconomicTime < 0 || ctx.EconomicTime > AuthorityContext.MaxTimestamp)
                return Decision.Refuse(ResultCode.InvalidTime, wallet, $"economic time {ctx.EconomicTime} outside 0..{AuthorityContext.MaxTimestamp}");

            long price = cmd.Row.Price;
            if (wallet.Cash < price)
                return Decision.Refuse(ResultCode.InsufficientFunds, wallet, $"cash {wallet.Cash} price {price}");
            if (wallet.Sequence == long.MaxValue)
                return Decision.Refuse(ResultCode.RangeExceeded, wallet, $"field=sequence lower=0 upper={long.MaxValue} operation={Reason}");

            long seq = wallet.Sequence + 1;
            var batch = new LedgerBatch(cmd.OperationId, Reason, seq, ctx.EconomicTime, new[]
            {
                new Posting(AccountKind.Wallet, wallet.Owner.ToString(), -price),
                new Posting(AccountKind.ShopSink, cmd.Row.Id, price),
            });
            return Decision.Accept(new Wallet(wallet.Owner, wallet.Cash - price, seq), batch);
        }
    }
}
