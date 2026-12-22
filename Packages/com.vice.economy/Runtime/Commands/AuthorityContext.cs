using System;

namespace Vice.Economy
{
    /// Who may cause this effect (spec 2.2, v4 P07.2). The first slice knows the Story host; online kinds come with Gate R.
    public enum AuthorityKind : byte { StoryHost = 1, OnlineSession = 2, ServiceSettlement = 3 }

    /// Explicit facts a decision needs from outside: the acting authority and the trusted economic time (whole seconds,
    /// v4 P08.1). The library never samples a clock (spec 9.6); the adapter passes the sample in.
    public readonly struct AuthorityContext
    {
        public const long MaxTimestamp = 253_402_300_799;

        public readonly AuthorityKind Kind;
        public readonly string Actor;
        public readonly long EconomicTime;

        public AuthorityContext(AuthorityKind kind, string actor, long economicTime)
        {
            if (string.IsNullOrEmpty(actor)) throw new ArgumentException("actor required", nameof(actor));
            Kind = kind; Actor = actor; EconomicTime = economicTime;
        }
    }
}
