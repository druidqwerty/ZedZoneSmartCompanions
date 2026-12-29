using System;
using System.Collections.Generic;

namespace ZedZone.SmartCompanions
{
    internal static class LootRotation
    {
        internal const int Limit = 6;

        // A full bag can reject ordinary materials while another companion has
        // room. Consider each alternative once without requeuing the same stop.
        internal static int Eligible(int first, int count, Func<int, bool> accepts)
        {
            for (int n = 0; n < count; n++)
            {
                int index = (first + n) % count;
                if (accepts(index)) return index;
            }
            return -1;
        }

        // A second order can arrive before the first queue drains. Check at most
        // one full rotation per candidate, using live counts (including aliases).
        internal static int Next<T>(IReadOnlyList<T> workers, ref int cursor, Func<T, int> pending)
        {
            for (int n = 0; n < workers.Count; n++)
            {
                int index = cursor;
                cursor = (cursor + 1) % workers.Count;
                if (pending(workers[index]) < Limit) return index;
            }
            return -1;
        }
    }
}
