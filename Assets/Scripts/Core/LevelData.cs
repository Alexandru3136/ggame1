using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Immutable level definition. Crate columns are back to front, a column's piled crates first; basket
    /// columns are active first, and <see cref="Covered"/> marks the baskets under a lid.
    /// </summary>
    public sealed class LevelData
    {
        public LevelData(int capacity, IReadOnlyList<IReadOnlyList<CrateSpec>> crates, IReadOnlyList<IReadOnlyList<Coat>> baskets,
            IReadOnlyList<IReadOnlyList<bool>> covered = null, IReadOnlyList<IReadOnlyList<bool>> doubled = null,
            IReadOnlyList<IReadOnlyList<int>> chained = null, IReadOnlyList<IReadOnlyList<int>> moving = null,
            IReadOnlyList<IReadOnlyList<bool>> rainbow = null, IReadOnlyList<IReadOnlyList<bool>> locked = null,
            IReadOnlyList<IReadOnlyList<bool>> blinking = null, IReadOnlyList<IReadOnlyList<bool>> shifting = null,
            IReadOnlyList<IReadOnlyList<bool>> impatient = null, IReadOnlyList<IReadOnlyList<IReadOnlyList<Coat>>> mixed = null)
        {
            Capacity = capacity;
            Crates = crates;
            Baskets = baskets;
            Covered = covered ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Doubled = doubled ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Chained = chained ?? baskets.Select(col => (IReadOnlyList<int>)new int[col.Count]).ToList();
            Moving = moving ?? baskets.Select(col => (IReadOnlyList<int>)new int[col.Count]).ToList();
            Rainbow = rainbow ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Locked = locked ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Blinking = blinking ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Shifting = shifting ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Impatient = impatient ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Mixed = mixed ?? baskets.Select(col => (IReadOnlyList<IReadOnlyList<Coat>>)new IReadOnlyList<Coat>[col.Count]).ToList();
            Validate();
        }

        public int Capacity { get; }
        public IReadOnlyList<IReadOnlyList<CrateSpec>> Crates { get; }
        public IReadOnlyList<IReadOnlyList<Coat>> Baskets { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: under a lid until it becomes the active one. Never the active basket.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Covered { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: a double basket, which takes the cats of two. Never covered.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Doubled { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: its chain (<see cref="Basket.Chain"/>), 0 for none. Never the active
        /// basket, nor a covered or double one.</summary>
        public IReadOnlyList<IReadOnlyList<int>> Chained { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: the way a moving basket goes (<see cref="Basket.Way"/>), 0 for none.
        /// Never a covered, double or chained one.</summary>
        public IReadOnlyList<IReadOnlyList<int>> Moving { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: a rainbow basket (<see cref="Basket.Rainbow"/>), whose coat means nothing.
        /// Nothing else on it, and no chameleon crate in its level.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Rainbow { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: under a padlock (<see cref="Basket.Locked"/>), one for each key crate.
        /// Nothing else on it.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Locked { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: a blinking one (<see cref="Basket.Blink"/>), open at the start. Nothing else on it.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Blinking { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: a color basket (<see cref="Basket.Shift"/>), starting in its coat. Nothing
        /// else on it, no chameleon crate in its level, and it counts for no color.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Shifting { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: an impatient one (<see cref="Basket.Patience"/>). Nothing else on it.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Impatient { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: the colors of a mixed one's holes (<see cref="Basket.Mix"/>), else null. Nothing else on it.</summary>
        public IReadOnlyList<IReadOnlyList<IReadOnlyList<Coat>>> Mixed { get; }

        public static LevelData Parse(int capacity, string[][] crates, string[][] baskets)
        {
            var crateColumns = crates.Select(col => (IReadOnlyList<CrateSpec>)col.Select(CrateSpec.Parse).ToList()).ToList();
            var basketColumns = baskets.Select(col => (IReadOnlyList<Coat>)col.Select(ParseBasket).ToList()).ToList();
            var covered = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.EndsWith("?")).ToList()).ToList();
            var doubled = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.Length == 2 && t[1] == '2').ToList()).ToList();
            var chained = baskets.Select(col => (IReadOnlyList<int>)col.Select(t => t.Length == 3 ? t[2] - '0' : 0).ToList()).ToList();
            var moving = baskets.Select(col => (IReadOnlyList<int>)col.Select(t => t.EndsWith(">") ? 1 : t.EndsWith("<") ? -1 : 0).ToList()).ToList();
            var rainbow = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t == "*").ToList()).ToList();
            var locked = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.EndsWith("%")).ToList()).ToList();
            var blinking = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.EndsWith("^")).ToList()).ToList();
            var shifting = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.EndsWith("@")).ToList()).ToList();
            return new LevelData(capacity, crateColumns, basketColumns, covered, doubled, chained, moving, rainbow, locked, blinking, shifting,
                baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.EndsWith("!")).ToList()).ToList(),
                baskets.Select(col => (IReadOnlyList<IReadOnlyList<Coat>>)col.Select(t => t.Length < 5 ? null : new[] { CoatCodes.Parse(t[0]), CoatCodes.Parse(t[2]), CoatCodes.Parse(t[4]) }).ToList()).ToList());
        }

        private static bool Plain(CrateSpec spec) => !spec.Hidden && !spec.Sleepy && spec.Lock == 0 && !spec.Piled && !spec.Frozen && spec.Fuse == 0 && !spec.Chameleon && !spec.Key && spec.Twin == 0 && !spec.Turn && !spec.Glass && spec.Portal == 0 && spec.Second == null && spec.Clock == 0;

        // "R", "R?" for a covered basket, "R2" for a double one, "R=3" for one chained for 3 baskets "R>" ("R<") for one moving right (left), "*" for a rainbow one "R%" for a locked one "R^" for a blinking one "R@" for a color one "R!" for an impatient one or "R/G/R" for a mixed one.
        private static Coat ParseBasket(string token)
        {
            if (token == "*") return default;
            if (token != null && token.Length == 5 && token[1] == '/' && token[3] == '/') return CoatCodes.Parse(token[0]);
            if (token != null && token.Length == 3 && token[1] == '=' && token[2] >= '1' && token[2] <= '9') return CoatCodes.Parse(token[0]);
            if (string.IsNullOrEmpty(token) || token.Length > 2 || (token.Length == 2 && token[1] != '?' && token[1] != '2' && token[1] != '>' && token[1] != '<' && token[1] != '%' && token[1] != '^' && token[1] != '@' && token[1] != '!'))
                throw new FormatException($"Invalid basket token '{token}'.");
            return CoatCodes.Parse(token[0]);
        }

        // Every crate fills exactly Basket.PerCrate baskets of its coat; a double basket counts as two.
        private void Validate()
        {
            if (Capacity <= 0) throw new ArgumentException("Capacity must be positive.");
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
            var crateCounts = Crates.SelectMany(c => c).SelectMany(s => Enumerable.Range(0, Crate.CatCount).Select(new Crate(s).CoatAt))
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
