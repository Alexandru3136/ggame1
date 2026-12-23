using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>Builds a valid level from <see cref="LevelParams"/> and a seed. Same input, same level.</summary>
    public static class LevelGenerator
    {
        public const int CrateColumns = 5, MaxDepth = 3, BasketColumns = 4;
        /// <summary>The crates a padlock asks for, at least and at most.</summary>
        public const int MinLock = 2, MaxLock = 4;
        /// <summary>The crates a pile holds, at least and at most.</summary>
        public const int MinPile = 2, MaxPile = 3;

        public static LevelData Generate(LevelParams p, ulong seed)
        {
            if (p.Crates > CrateColumns * MaxDepth + p.Piles * (MaxPile - 1)) throw new ArgumentException("Too many crates for the board.");
            if (p.Colors < 1 || p.Colors > p.Crates) throw new ArgumentException("Colors must be between 1 and the crate count.");
            var rng = new Rng(seed);

            var coats = Enum.GetValues(typeof(Coat)).Cast<Coat>().ToList();
            rng.Shuffle(coats);
            var crateCoats = new List<Coat>();
            for (var i = 0; i < p.Crates; i++) crateCoats.Add(coats[i % p.Colors]); // Balanced: counts differ by at most one.
            rng.Shuffle(crateCoats);

            var piled = new int[CrateColumns];
            var columns = p.Piles > 0 ? LevelPiles.Deal(crateCoats, p.Piles, piled, rng) : DealColumns(crateCoats, rng); // No draw without piles.
            var crates = AddModifiers(columns, piled, p, rng);
            var baskets = BuildBaskets(columns, p.Spread, rng);
            var covered = p.Covered > 0 ? Cover(baskets, p.Covered, rng) : null; // No draw otherwise, so other levels stay the same.
            if (p.Frozen > 0) crates = Freeze(crates, p.Frozen, rng); // Nor here.
            if (p.Fuses > 0) crates = Light(crates, p.Fuses, rng); // Nor here.
            if (p.Chameleons > 0) crates = LevelChameleons.Make(crates, p.Chameleons, rng); // Nor here.
            var chained = p.Chains > 0 ? LevelChains.Make(baskets, p.Chains, rng) : null; // Nor here.
            var moving = p.Movers > 0 ? LevelChains.Movers(baskets, p.Movers, rng) : null; // Nor here.
            if (p.Blinkers > 0) return new LevelData(p.Capacity, crates, baskets, blinking: LevelChains.Blinkers(baskets, p.Blinkers, rng)); // Nor here.
            if (p.Impatient > 0) return new LevelData(p.Capacity, crates, baskets, impatient: LevelChains.Blinkers(baskets, p.Impatient, rng)); // Nor here.
            if (p.Mixed > 0) return new LevelData(p.Capacity, crates, baskets, mixed: LevelMixed.Make(baskets, p.Mixed, rng)); // Nor here.
            if (p.Linked > 0) return new LevelData(p.Capacity, crates, baskets, linked: LevelChains.Links(baskets, p.Linked, rng)); // Nor here.
            if (p.Rainbows > 0) return LevelRainbow.Make(p.Capacity, crates, baskets, p.Rainbows, rng); // Nor here: one pattern a level.
            if (p.Shifters > 0) return LevelRainbow.Make(p.Capacity, crates, baskets, p.Shifters, rng, shifting: true); // Nor here.
            if (p.Keys > 0) return LevelKeys.Make(p.Capacity, crates, baskets, p.Keys, rng); // Nor here.
            if (p.Twins > 0) crates = LevelKeys.Twins(crates, p.Twins, rng); // Nor here.
            crates = LevelMarks.ForPattern(p, crates, rng); // Signs on crates in sight: turn, glass, two colors, clock, portal.
            if (p.Doubles == 0) return new LevelData(p.Capacity, crates, baskets, covered, null, chained, moving, puppy: p.Puppy); // Nor here.
            var (merged, doubled) = LevelDoubles.Merge(baskets, p.Doubles, rng); // Never with covered baskets: one pattern a level.
            return new LevelData(p.Capacity, crates, merged, null, doubled);
        }

        // Spreads crates over the columns as evenly as possible; deeper columns go to random positions.
        private static List<List<Coat>> DealColumns(List<Coat> crateCoats, Rng rng)
        {
            var depths = Enumerable.Repeat(crateCoats.Count / CrateColumns, CrateColumns).ToArray();
            var order = Enumerable.Range(0, CrateColumns).ToList();
            rng.Shuffle(order);
            for (var i = 0; i < crateCoats.Count % CrateColumns; i++) depths[order[i]]++;
            var columns = new List<List<Coat>>();
            var next = 0;
            foreach (var depth in depths)
            {
                columns.Add(crateCoats.GetRange(next, depth));
                next += depth;
            }
            return columns;
        }

        // Hidden only behind the front crate (the front is always readable). Sleepy and padlocked only on front crates,
        // never on two neighbors and never on every column, so a tap can always wake each one.
        private static IReadOnlyList<IReadOnlyList<CrateSpec>> AddModifiers(List<List<Coat>> columns, int[] piled, LevelParams p, Rng rng)
        {
            var sleepy = new bool[columns.Count];
            var sleepyCount = 0;
            var order = Enumerable.Range(0, columns.Count).ToList();
            rng.Shuffle(order);
            foreach (var c in order)
            {
                if (columns[c].Count == 0 || rng.NextDouble() >= p.SleepyRatio) continue;
                if ((c > 0 && sleepy[c - 1]) || (c + 1 < columns.Count && sleepy[c + 1])) continue;
                if (!HasAwakeNeighbor(columns, sleepy, c) || sleepyCount + 1 >= columns.Count(col => col.Count > 0)) continue;
                sleepy[c] = true;
                sleepyCount++;
            }
            var locks = new int[columns.Count];
            if (p.Locks > 0) PickLocks(columns, sleepy, locks, p.Locks, rng); // No draw otherwise, so other levels stay the same.
            var tied = new bool[columns.Count];
            if (p.Ties > 0) PickTies(columns, piled, sleepy, locks, tied, p.Ties, rng); // Nor here.
            return columns.Select((col, c) => (IReadOnlyList<CrateSpec>)col.Select((coat, k) =>
            {
                if (k < piled[c]) return new CrateSpec(coat, piled: true);
                var front = k == col.Count - 1;
                return new CrateSpec(coat, hidden: !front && rng.NextDouble() < p.HiddenRatio, sleepy: front && sleepy[c], locked: front ? locks[c] : 0,
                    tied: front && tied[c]);
            }).ToList()).ToList();
        }

        // Padlocks only on front crates away from sleepy ones (whose waking needs an open neighbor), and
        // never more than the crates of the columns without one: opening those opens every padlock, so a
        // level can always go on.
        private static void PickLocks(List<List<Coat>> columns, bool[] sleepy, int[] locks, int wanted, Rng rng)
        {
            var order = Enumerable.Range(0, columns.Count).ToList();
            rng.Shuffle(order);
            var picked = 0;
            foreach (var c in order)
            {
                if (picked == wanted) return;
                var value = MinLock + rng.Next(MaxLock - MinLock + 1);
                if (columns[c].Count == 0 || sleepy[c] || (c > 0 && sleepy[c - 1]) || (c + 1 < columns.Count && sleepy[c + 1])) continue;
                var free = Enumerable.Range(0, columns.Count).Where(i => i != c && locks[i] == 0).Sum(i => columns[i].Count);
                if (value > free || locks.Max() > free) continue;
                locks[c] = value;
                picked++;
            }
        }

        // Ties a front crate to the next column's (tied[c]: column c to c + 1), both awake and unlocked, each in one pair at most.
        private static void PickTies(List<List<Coat>> columns, int[] piled, bool[] sleepy, int[] locks, bool[] tied, int wanted, Rng rng)
        {
            bool Free(int c) => columns[c].Count > piled[c] && !sleepy[c] && locks[c] == 0 && !tied[c] && (c == 0 || !tied[c - 1]);
            var order = Enumerable.Range(0, columns.Count - 1).ToList();
            rng.Shuffle(order);
            var picked = 0;
            foreach (var c in order)
            {
                if (picked == wanted) return;
                if (!Free(c) || !Free(c + 1)) continue;
                tied[c] = true;
                picked++;
            }
        }

        // Puts a lid on that share of the baskets behind the active ones, anywhere in their columns.
        private static IReadOnlyList<IReadOnlyList<bool>> Cover(IReadOnlyList<IReadOnlyList<Coat>> baskets, double share, Rng rng)
        {
            var covered = baskets.Select(col => new bool[col.Count]).ToList();
            var waiting = baskets.SelectMany((col, c) => Enumerable.Range(1, Math.Max(0, col.Count - 1)).Select(k => (c, k))).ToList();
            rng.Shuffle(waiting);
            foreach (var (c, k) in waiting.Take((int)Math.Round(share * waiting.Count))) covered[c][k] = true;
            return covered.Select(col => (IReadOnlyList<bool>)col).ToList();
        }

        // Puts ice on that share of the plain crates a player can see (at least one): any crate not hidden, piled or
        // carrying another mark, at the front or behind it.
        private static IReadOnlyList<IReadOnlyList<CrateSpec>> Freeze(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, double share, Rng rng)
        {
            var plain = crates.SelectMany((col, c) => col.Select((s, k) => (s, c, k)))
                .Where(x => !x.s.Hidden && !x.s.Sleepy && x.s.Lock == 0 && !x.s.Piled && !x.s.Tied).Select(x => (x.c, x.k)).ToList();
            rng.Shuffle(plain);
            var frozen = new HashSet<(int, int)>(plain.Take(Math.Max(1, (int)Math.Round(share * plain.Count))));
            return crates.Select((col, c) => (IReadOnlyList<CrateSpec>)col.Select((s, k) =>
                frozen.Contains((c, k)) ? new CrateSpec(s.Coat, frozen: true) : s).ToList()).ToList();
        }

        // Lights a fuse on that many plain front crates, picked at random: a crate behind would burn unseen.
        private static IReadOnlyList<IReadOnlyList<CrateSpec>> Light(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int count, Rng rng)
        {
            var plain = Enumerable.Range(0, crates.Count).Where(c => crates[c].Count > 0).Select(c => (c, s: crates[c][crates[c].Count - 1]))
                .Where(x => !x.s.Hidden && !x.s.Sleepy && x.s.Lock == 0 && !x.s.Piled && !x.s.Tied && !x.s.Frozen).Select(x => x.c).ToList();
            rng.Shuffle(plain);
            var lit = new HashSet<int>(plain.Take(count));
            return crates.Select((col, c) => (IReadOnlyList<CrateSpec>)col.Select((s, k) =>
                lit.Contains(c) && k == col.Count - 1 ? new CrateSpec(s.Coat, fuse: DifficultyCurve.FuseLength) : s).ToList()).ToList();
        }

        private static bool HasAwakeNeighbor(List<List<Coat>> columns, bool[] sleepy, int c) =>
            (c > 0 && columns[c - 1].Count > 0 && !sleepy[c - 1]) || (c + 1 < columns.Count && columns[c + 1].Count > 0 && !sleepy[c + 1]);

        // Natural order = the order a player meets the crates (front row first). Each crate becomes
        // Basket.PerCrate baskets, then each position swaps with one up to Spread * length ahead (a basket
        // carried forward can be carried again, so a few travel further). They are dealt round-robin to
        // the columns, so a crate's three baskets sit side by side instead of stacked in one column.
        private static IReadOnlyList<IReadOnlyList<Coat>> BuildBaskets(List<List<Coat>> columns, double spread, Rng rng)
        {
            var natural = new List<Coat>();
            var maxDepth = columns.Max(c => c.Count);
            var order = columns.ToList();
            for (var row = 0; row < maxDepth; row++)
            {
                rng.Shuffle(order);
                foreach (var col in order)
                    if (row < col.Count) natural.Add(col[col.Count - 1 - row]);
            }

            var sequence = natural.SelectMany(c => Enumerable.Repeat(c, Basket.PerCrate)).ToList();
            var window = (int)Math.Round(spread * sequence.Count);
            for (var i = 0; i < sequence.Count && window > 0; i++)
            {
                var j = Math.Min(sequence.Count - 1, i + rng.Next(window + 1));
                (sequence[i], sequence[j]) = (sequence[j], sequence[i]);
            }

            var baskets = Enumerable.Range(0, BasketColumns).Select(_ => new List<Coat>()).ToList();
            for (var i = 0; i < sequence.Count; i++) baskets[i % BasketColumns].Add(sequence[i]);
            return baskets.Select(b => (IReadOnlyList<Coat>)b).ToList();
        }
    }
}
