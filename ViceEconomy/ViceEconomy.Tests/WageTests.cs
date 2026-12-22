using System.Linq;
using NUnit.Framework;
using Vice.Economy;

/// Session 1 (spec v4 P15.1): the shared wage decision, headless.
public class WageTests
{
    static readonly EconomicOwner Player = new EconomicOwner("story", "slot-1");
    static readonly WageRow Trial = new WageRow("employment.laundry_trial", 1_500);
    static readonly AuthorityContext Host = new AuthorityContext(AuthorityKind.StoryHost, "story-host", 1_000);

    static string Vector(Wallet before, Decision d) => LedgerVector.Wage(before.Cash, d).Replace('|', '\n');

    [Test]
    public void ECON_WAGE_1500()
    {
        var w = Wallet.Open(Player);
        var d = WageRule.Decide(w, new WageCommand("op-wage-1", Player, Trial), Host);

        Assert.That(d.Code, Is.EqualTo(ResultCode.Accepted));
        Assert.That(Vector(w, d), Is.EqualTo(
            "Opening wallet 0\n" +
            "Authorized wage 1500\n" +
            "Employment source -1500\n" +
            "Wallet posting +1500\n" +
            "Closing wallet 1500"));
        Assert.That(d.Batch.Postings.Sum(p => p.Delta), Is.EqualTo(0), "a batch balances");
        Assert.That(d.Batch.OperationId, Is.EqualTo("op-wage-1"));
        Assert.That(d.Batch.Sequence, Is.EqualTo(1));
        Assert.That(d.Batch.EconomicTime, Is.EqualTo(1_000));
        Assert.That(w.Cash, Is.EqualTo(0), "the opening wallet is immutable");
        TestContext.Out.WriteLine("ECON_WAGE_1500 PASS\n" + Vector(w, d));
    }

    [Test]
    public void Wage_to_max_cash_is_exact()   // v4 P08.4 row 1
    {
        var w = new Wallet(Player, Money.Max - 1_500, 7);
        var d = WageRule.Decide(w, new WageCommand("op-max", Player, Trial), Host);
        Assert.That(d.Code, Is.EqualTo(ResultCode.Accepted));
        Assert.That(d.Next.Cash, Is.EqualTo(Money.Max));
    }

    [Test]
    public void Wage_past_max_cash_is_RangeExceeded_and_changes_nothing()   // v4 P08.4 row 2
    {
        var w = new Wallet(Player, Money.Max - 100, 7);
        var d = WageRule.Decide(w, new WageCommand("op-over", Player, Trial), Host);
        Assert.That(d.Code, Is.EqualTo(ResultCode.RangeExceeded));
        Assert.That(d.Batch, Is.Null);
        Assert.That(d.Next, Is.SameAs(w));
    }

    [Test]
    public void Same_account_in_two_namespaces_never_shares_a_wallet()   // v4 P05.1
    {
        var release = new EconomicOwner("release-economy-1", "slot-1");
        var d = WageRule.Decide(Wallet.Open(release), new WageCommand("op-ns", Player, Trial), Host);
        Assert.That(d.Code, Is.EqualTo(ResultCode.Unauthorized));
    }

    [Test]
    public void A_settlement_actor_cannot_mint_a_new_wage()   // v4 P07.4: it only applies existing obligations
    {
        var ctx = new AuthorityContext(AuthorityKind.ServiceSettlement, "svc", 1_000);
        var d = WageRule.Decide(Wallet.Open(Player), new WageCommand("op-svc", Player, Trial), ctx);
        Assert.That(d.Code, Is.EqualTo(ResultCode.Unauthorized));
    }

    [Test]
    public void ECON_LIBRARY_NO_ENGINE_REFERENCE()
    {
        var refs = typeof(WageRule).Assembly.GetReferencedAssemblies().Select(a => a.Name).ToArray();
        Assert.That(refs.Where(n => n.StartsWith("UnityEngine") || n.StartsWith("Unity.")), Is.Empty, string.Join(", ", refs));
    }
}
