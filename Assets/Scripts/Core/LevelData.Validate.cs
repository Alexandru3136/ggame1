using System;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>The rules a level must keep; breaking one throws <see cref="ArgumentException"/>.</summary>
    public sealed partial class LevelData
    {
        private static bool Plain(CrateSpec spec) => !spec.Hidden && !spec.Sleepy && spec.Lock == 0 && !spec.Piled && !spec.Frozen && spec.Fuse == 0 && !spec.Chameleon && !spec.Key && spec.Twin == 0 && !spec.Turn && !spec.Glass && spec.Portal == 0 && spec.Second == null && spec.Clock == 0 && spec.Under == null && !spec.Masked && !spec.Wall && !spec.Piece;

        // Every crate fills exactly Basket.PerCrate baskets of its coat; a double basket counts as two.
        private void Validate()
        {
            if (Capacity <= 0) throw new ArgumentException("Capacity must be positive.");
            if (Puppy < 0 || Puppy > 0 && (Capacity < 2 || Puppy >= Baskets.Sum(col => col.Count)))
                throw new ArgumentException("A puppy leaves room on the belt, and gets off before the last basket.");
            if (Covered.Count != Baskets.Count || Covered.Where((col, c) => col.Count != Baskets[c].Count).Any())
                throw new ArgumentException("Covered must match the baskets.");
            if (Covered.Any(col => col.Count > 0 && col[0])) throw new ArgumentException("The active basket is never covered.");
            if (Doubled.Count != Baskets.Count || Doubled.Where((col, c) => col.Count != Baskets[c].Count).Any())
                throw new ArgumentException("Doubled must match the baskets.");
            if (Doubled.Where((col, c) => col.Where((d, k) => d && Covered[c][k]).Any()).Any()) throw new ArgumentException("A double basket is never covered.");
            if (Chained.Count != Baskets.Count || Chained.Where((col, c) => col.Count != Baskets[c].Count).Any())
                throw new ArgumentException("Chained must match the baskets.");
            if (Chained.Where((col, c) => col.Where((n, k) => n < 0 || n > 0 && (k == 0 || Covered[c][k] || Doubled[c][k])).Any()).Any())
                throw new ArgumentException("A chained basket waits behind the active one, with nothing else on it.");
            if (Moving.Count != Baskets.Count || Moving.Where((col, c) => col.Count != Baskets[c].Count || col.Where((w, k) =>
                    w < -1 || w > 1 || w != 0 && (Covered[c][k] || Doubled[c][k] || Chained[c][k] > 0)).Any()).Any())
                throw new ArgumentException("A moving basket goes one column at a time, with nothing else on it.");
            if (Rainbow.Count != Baskets.Count || Rainbow.Where((col, c) => col.Count != Baskets[c].Count || col.Where((r, k) =>
                    r && (Covered[c][k] || Doubled[c][k] || Chained[c][k] > 0 || Moving[c][k] != 0)).Any()).Any())
                throw new ArgumentException("A rainbow basket has nothing else on it.");
            if (Rainbow.Any(col => col.Any(r => r)) && Crates.Any(col => col.Any(s => s.Chameleon)))
                throw new ArgumentException("A rainbow basket never shares a level with a chameleon crate.");
            if (Locked.Count != Baskets.Count || Locked.Where((col, c) => col.Count != Baskets[c].Count || col.Where((l, k) =>
                    l && (Covered[c][k] || Doubled[c][k] || Chained[c][k] > 0 || Moving[c][k] != 0 || Rainbow[c][k])).Any()).Any())
                throw new ArgumentException("A locked basket has nothing else on it.");
            if (Blinking.Count != Baskets.Count || Blinking.Where((col, c) => col.Count != Baskets[c].Count || col.Where((b, k) =>
                    b && (Covered[c][k] || Doubled[c][k] || Chained[c][k] > 0 || Moving[c][k] != 0 || Rainbow[c][k] || Locked[c][k])).Any()).Any())
                throw new ArgumentException("A blinking basket has nothing else on it.");
            if (Shifting.Count != Baskets.Count || Shifting.Where((col, c) => col.Count != Baskets[c].Count || col.Where((s, k) => s && (Covered[c][k]
                    || Doubled[c][k] || Chained[c][k] > 0 || Moving[c][k] != 0 || Rainbow[c][k] || Locked[c][k] || Blinking[c][k])).Any()).Any()
                || Shifting.Any(col => col.Any(s => s)) && Crates.Any(col => col.Any(s => s.Chameleon)))
                throw new ArgumentException("A color basket has nothing else on it, and no chameleon crate in its level.");
            if (Impatient.Count != Baskets.Count || Impatient.Where((col, c) => col.Count != Baskets[c].Count || col.Where((i, k) => i && (Covered[c][k]
                    || Doubled[c][k] || Chained[c][k] > 0 || Moving[c][k] != 0 || Rainbow[c][k] || Locked[c][k] || Blinking[c][k] || Shifting[c][k])).Any()).Any())
                throw new ArgumentException("An impatient basket has nothing else on it.");
            if (Mixed.Count != Baskets.Count || Mixed.Where((col, c) => col.Count != Baskets[c].Count || col.Where((m, k) => m != null && (m.Count != Basket.Size
                    || m.Distinct().Count() < 2 || Covered[c][k] || Doubled[c][k] || Chained[c][k] > 0 || Moving[c][k] != 0 || Rainbow[c][k] || Locked[c][k]
                    || Blinking[c][k] || Shifting[c][k] || Impatient[c][k])).Any()).Any())
                throw new ArgumentException("A mixed basket has a color for each hole, not all the same, and nothing else on it.");
            if (Linked.Count != Baskets.Count || Linked.Where((col, c) => col.Count != Baskets[c].Count || col.Count(n => n != 0) > 1 || col.Where((n, k) => n != 0
                    && (Covered[c][k] || Doubled[c][k] || Chained[c][k] > 0 || Moving[c][k] != 0 || Rainbow[c][k] || Locked[c][k] || Blinking[c][k]
                    || Shifting[c][k] || Impatient[c][k] || Mixed[c][k] != null)).Any()).Any()
                || Linked.SelectMany((col, c) => col.Where(n => n != 0).Select(n => (n, c))).GroupBy(x => x.n).Any(g => g.Count() != 2 || g.Last().c - g.First().c != 1))
                throw new ArgumentException("Linked baskets come in pairs across two neighboring columns, one a column, with nothing else on them.");
            var keys = Crates.SelectMany(col => col).Where(s => s.Key).ToList();
            if (keys.Any(s => s.Hidden || s.Sleepy || s.Lock > 0 || s.Piled || s.Tied || s.Frozen || s.Fuse > 0 || s.Chameleon))
                throw new ArgumentException("A key crate is in sight, with nothing else on it.");
            if (keys.Count != Locked.Sum(col => col.Count(l => l))) throw new ArgumentException("Each key crate opens one locked basket.");
            var twins = Crates.SelectMany((col, c) => col.Where(s => s.Twin > 0).Select(s => (s, c))).ToList();
            if (twins.Any(x => x.s.Hidden || x.s.Sleepy || x.s.Lock > 0 || x.s.Piled || x.s.Tied || x.s.Frozen || x.s.Fuse > 0 || x.s.Chameleon || x.s.Key)
                || twins.GroupBy(x => x.s.Twin).Any(g => g.Count() != 2 || g.First().c == g.Last().c))
                throw new ArgumentException("Twin crates come in pairs across two columns, in sight, with nothing else on them.");
            if (Crates.SelectMany(col => col).Any(s => s.Turn && (s.Hidden || s.Sleepy || s.Lock > 0 || s.Piled || s.Tied || s.Frozen || s.Fuse > 0 || s.Chameleon || s.Key || s.Twin > 0)))
                throw new ArgumentException("A turn crate is in sight, with nothing else on it.");
            if (Crates.SelectMany(col => col).Any(s => s.Glass && (s.Hidden || s.Sleepy || s.Lock > 0 || s.Piled || s.Tied || s.Frozen || s.Fuse > 0
                    || s.Chameleon || s.Key || s.Twin > 0 || s.Turn)) || Crates.Count < 2 && Crates.Any(col => col.Any(s => s.Glass)))
                throw new ArgumentException("A glass crate is in sight, with nothing else on it, beside another column.");
            if (Crates.Where((col, c) => col.Any(s => s.Portal > 0 && (s.Portal > Crates.Count || s.Portal == c + 1 || s.Hidden || s.Sleepy || s.Lock > 0
                    || s.Piled || s.Tied || s.Frozen || s.Fuse > 0 || s.Chameleon || s.Key || s.Twin > 0 || s.Turn || s.Glass))).Any())
                throw new ArgumentException("A portal crate is in sight, with nothing else on it, and points to another column.");
            if (Crates.SelectMany(col => col).Any(s => s.Second != null && (s.Second == s.Coat || s.Hidden || s.Sleepy || s.Lock > 0 || s.Piled || s.Tied
                    || s.Frozen || s.Fuse > 0 || s.Chameleon || s.Key || s.Twin > 0 || s.Turn || s.Glass || s.Portal > 0)))
                throw new ArgumentException("A two-color crate has two colors and nothing else on it.");
            if (Crates.SelectMany(col => col).Any(s => s.Clock > 0 && (s.Hidden || s.Sleepy || s.Lock > 0 || s.Piled || s.Tied || s.Frozen || s.Fuse > 0
                    || s.Chameleon || s.Key || s.Twin > 0 || s.Turn || s.Glass || s.Portal > 0 || s.Second != null)))
                throw new ArgumentException("A clock crate is in sight, with nothing else on it.");
            if (Crates.SelectMany(col => col).Any(s => s.Under != null && (s.Under == s.Coat || s.Tied || !Plain(new CrateSpec(s.Coat, s.Hidden, s.Sleepy, s.Lock, s.Piled,
                    s.Tied, s.Frozen, s.Fuse, s.Chameleon, s.Key, s.Twin, s.Turn, s.Glass, s.Portal, s.Second, s.Clock, masked: s.Masked)))))
                throw new ArgumentException("A two-layer crate has two colors and nothing else on it.");
            if (Crates.SelectMany(col => col).Any(s => s.Masked && (s.Tied || !Plain(new CrateSpec(s.Coat, s.Hidden, s.Sleepy, s.Lock, s.Piled,
                    s.Tied, s.Frozen, s.Fuse, s.Chameleon, s.Key, s.Twin, s.Turn, s.Glass, s.Portal, s.Second, s.Clock, s.Under)))))
                throw new ArgumentException("A crate of masked cats has nothing else on it.");
            foreach (var column in Crates)
            {
                var piled = column.TakeWhile(c => c.Piled).Count();
                if (column.Skip(piled).Any(c => c.Piled)) throw new ArgumentException("Piled crates come first in their column.");
                if (piled > 0 && piled == column.Count) throw new ArgumentException("A pile needs a crate in front of it.");
                if (column.Any(c => c.Piled && (c.Hidden || c.Sleepy || c.Lock > 0))) throw new ArgumentException("A piled crate is plain.");
            }
            if (Crates.SelectMany(col => col).Any(s => s.Frozen && (s.Hidden || s.Sleepy || s.Lock > 0 || s.Piled || s.Tied)))
                throw new ArgumentException("A frozen crate has nothing else on it.");
            if (Crates.SelectMany(col => col).Any(s => s.Fuse > 0 && (s.Hidden || s.Sleepy || s.Lock > 0 || s.Piled || s.Tied || s.Frozen)))
                throw new ArgumentException("A fuse crate has nothing else on it.");
            if (Crates.Any(col => col.Where((s, k) => s.Chameleon &&
                    (k != col.Count - 1 || s.Tied || s.Hidden || s.Sleepy || s.Lock > 0 || s.Piled || s.Frozen || s.Fuse > 0)).Any()))
                throw new ArgumentException("A chameleon crate is a front crate with nothing else on it.");
            for (var c = 0; c < Crates.Count; c++)
            {
                var tied = Crates[c].Select((spec, k) => (spec, k)).Where(x => x.spec.Tied).ToList();
                if (tied.Count == 0) continue;
                if (tied.Count > 1 || tied[0].k != Crates[c].Count - 1) throw new ArgumentException("Only a front crate is tied.");
                if (c + 1 == Crates.Count || Crates[c + 1].Count == 0) throw new ArgumentException("A tied crate needs a front crate to its right.");
                var right = Crates[c + 1][Crates[c + 1].Count - 1];
                if (!Plain(tied[0].spec) || !Plain(right) || right.Tied) throw new ArgumentException("Tied crates are plain, two at most.");
            }
            ValidatePieces();
            if (Crates.Any(col => col.Any(s => s.Wall)) || Board) ValidateBoard();
            var crateCounts = Crates.SelectMany(Loads).SelectMany(s => Enumerable.Range(0, Crate.CatCount).Select(new Crate(s).CoatAt)
                    .Concat(Enumerable.Repeat(s.Under ?? s.Coat, s.Under == null ? 0 : Crate.CatCount)))
                .GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
            // A double basket counts as two, a rainbow or color one as none: it takes what the others leave.
            var basketCounts = Baskets.SelectMany((col, c) => col.SelectMany((coat, k) => Mixed[c][k] ?? Enumerable.Repeat(coat, Rainbow[c][k] || Shifting[c][k] ? 0 : Doubled[c][k] ? 2 * Basket.Size : Basket.Size)))
                .GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
            foreach (Coat coat in Enum.GetValues(typeof(Coat)))
            {
                crateCounts.TryGetValue(coat, out var crateCount);
                basketCounts.TryGetValue(coat, out var basketCount);
                if (crateCount != basketCount)
                    throw new ArgumentException($"Coat {coat}: the crates hold {crateCount} cats, the baskets take {basketCount}.");
            }
        }
    }
}
