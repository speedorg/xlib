namespace Vice.Economy
{
    /// The shared wage rule (spec 2.4, v4 P15.1 session 1): the game, the headless runner and later the service all call
    /// this one function, so a wage is the same number everywhere.
    public static class WageRule
    {
        public const string Reason = "wage";

        public static Decision Decide(Wallet wallet, in WageCommand cmd, in AuthorityContext ctx)
        {
            if (!wallet.Owner.Equals(cmd.Payee))
                return Decision.Refuse(ResultCode.Unauthorized, wallet, $"wallet {wallet.Owner} is not the payee {cmd.Payee}");
            if (ctx.Kind != AuthorityKind.StoryHost && ctx.Kind != AuthorityKind.OnlineSession)
                return Decision.Refuse(ResultCode.Unauthorized, wallet, $"{ctx.Kind} cannot create a new wage");
            if (ctx.EconomicTime < 0 || ctx.EconomicTime > AuthorityContext.MaxTimestamp)
                return Decision.Refuse(ResultCode.InvalidTime, wallet, $"economic time {ctx.EconomicTime} outside 0..{AuthorityContext.MaxTimestamp}");

            long amount = cmd.Row.Amount;
            if (!Money.TryAddCash(wallet.Cash, amount, out long cash))
                return Decision.Refuse(ResultCode.RangeExceeded, wallet, $"field=cash lower=0 upper={Money.Max} operation={Reason}");
            if (wallet.Sequence == long.MaxValue)
                return Decision.Refuse(ResultCode.RangeExceeded, wallet, $"field=sequence lower=0 upper={long.MaxValue} operation={Reason}");

            long seq = wallet.Sequence + 1;
            var batch = new LedgerBatch(cmd.OperationId, Reason, seq, ctx.EconomicTime, new[]
            {
                new Posting(AccountKind.EmploymentSource, cmd.Row.Id, -amount),
                new Posting(AccountKind.Wallet, wallet.Owner.ToString(), amount),
            });
            return Decision.Accept(new Wallet(wallet.Owner, cash, seq), batch);
        }
    }
}
