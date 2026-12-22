using System.Collections.Generic;

namespace Vice.Economy
{
    /// Applies purchases to one wallet and remembers each accepted intent, so a repeated click or a resent command never
    /// charges twice. In-process only: surviving a crash belongs to capability 04. Not thread safe: one simulation thread.
    public sealed class PurchaseDesk
    {
        readonly Dictionary<string, string> m_Done = new Dictionary<string, string>();   // operation id -> fingerprint
        public Wallet Wallet { get; private set; }

        public PurchaseDesk(Wallet wallet) => Wallet = wallet ?? throw new System.ArgumentNullException(nameof(wallet));

        /// replay is true when this intent was already paid: nothing is charged and the caller grants nothing.
        public Decision Buy(in PurchaseCommand cmd, in AuthorityContext ctx, out bool replay)
        {
            replay = false;
            if (Wallet.Owner.Equals(cmd.Buyer) && m_Done.TryGetValue(cmd.OperationId, out string done))
            {
                if (done != cmd.Fingerprint)
                    return Decision.Refuse(ResultCode.OperationConflict, Wallet, $"operation {cmd.OperationId} was {done}, now {cmd.Fingerprint}");
                replay = true;
                return Decision.Replay(Wallet);
            }
            var d = PurchaseRule.Decide(Wallet, cmd, ctx);
            if (d.Accepted) { Wallet = d.Next; m_Done.Add(cmd.OperationId, cmd.Fingerprint); }
            return d;
        }
    }
}
