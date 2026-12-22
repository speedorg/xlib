using System.Linq;
using NUnit.Framework;
using Vice.Economy;

/// Session 3 (spec v4 P15.1): buy one $450 pistol from $1,500, once.
public class PurchaseTests
{
    static readonly EconomicOwner Player = new EconomicOwner("story", "slot-1");
    static readonly PriceRow Pistol = new PriceRow("weapon.pistol", 450);
    static readonly AuthorityContext Host = new AuthorityContext(AuthorityKind.StoryHost, "story-host", 1_000);

    [Test]
    public void ECON_PURCHASE_450_once()
    {
        var desk = new PurchaseDesk(new Wallet(Player, 1_500, 1));
        var buy = new PurchaseCommand("op-buy-1", Player, Pistol);

        var first = desk.Buy(buy, Host, out bool replay);
        Assert.That(first.Accepted, Is.True);
        Assert.That(replay, Is.False);
        Assert.That(first.Batch.Postings.Sum(p => p.Delta), Is.EqualTo(0));
        Assert.That(first.Batch.Sequence, Is.EqualTo(2));
        Assert.That(desk.Wallet.Cash, Is.EqualTo(1_050));

        var again = desk.Buy(buy, Host, out replay);
        Assert.That(again.Accepted, Is.True);
        Assert.That(replay, Is.True, "the caller must not grant a second pistol");
        Assert.That(again.Batch, Is.Null);
        Assert.That(desk.Wallet.Cash, Is.EqualTo(1_050));
    }

    [Test]
    public void Too_little_cash_changes_nothing_and_can_be_retried()
    {
        var w = new Wallet(Player, 449, 0);
        var desk = new PurchaseDesk(w);
        var d = desk.Buy(new PurchaseCommand("op-poor", Player, Pistol), Host, out bool replay);
        Assert.That(d.Code, Is.EqualTo(ResultCode.InsufficientFunds));
        Assert.That(d.Batch, Is.Null);
        Assert.That(desk.Wallet, Is.SameAs(w));
        d = desk.Buy(new PurchaseCommand("op-poor", Player, Pistol), Host, out replay);
        Assert.That(replay, Is.False, "a refused intent is not remembered as paid");
    }

    [Test]
    public void The_last_dollar_can_be_spent()
    {
        var d = PurchaseRule.Decide(new Wallet(Player, 450, 0), new PurchaseCommand("op-all", Player, Pistol), Host);
        Assert.That(d.Next.Cash, Is.EqualTo(0));
    }

    [Test]
    public void One_operation_id_cannot_buy_two_different_things()
    {
        var desk = new PurchaseDesk(new Wallet(Player, 1_500, 0));
        desk.Buy(new PurchaseCommand("op-x", Player, Pistol), Host, out _);
        var d = desk.Buy(new PurchaseCommand("op-x", Player, new PriceRow("weapon.smg", 900)), Host, out bool replay);
        Assert.That(d.Code, Is.EqualTo(ResultCode.OperationConflict));
        Assert.That(replay, Is.False);
        Assert.That(desk.Wallet.Cash, Is.EqualTo(1_050));
    }

    [Test]
    public void Another_players_command_never_touches_this_wallet()
    {
        var desk = new PurchaseDesk(new Wallet(Player, 1_500, 0));
        var d = desk.Buy(new PurchaseCommand("op-o", new EconomicOwner("story", "slot-2"), Pistol), Host, out _);
        Assert.That(d.Code, Is.EqualTo(ResultCode.Unauthorized));
        Assert.That(desk.Wallet.Cash, Is.EqualTo(1_500));
    }
}
