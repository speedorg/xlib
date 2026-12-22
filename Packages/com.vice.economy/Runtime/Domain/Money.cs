using System;

namespace Vice.Economy
{
    /// Whole dollars as checked Int64 (spec v4 P08.1). Cash and entitlements live in 0..Max; posting deltas in -Max..Max.
    /// Never wraps, saturates, clips or goes through floating point: an out-of-domain result is a RangeExceeded decision.
    public static class Money
    {
        public const long Max = long.MaxValue;

        /// cash + delta when the result stays in 0..Max, else false (no partial result).
        public static bool TryAddCash(long cash, long delta, out long result)
        {
            result = cash;
            if (cash < 0) return false;
            if (delta > 0 && cash > Max - delta) return false;
            long r = cash + delta;
            if (r < 0) return false;
            result = r;
            return true;
        }
    }
}
