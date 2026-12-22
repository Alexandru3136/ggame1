using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    public readonly struct CrateSpec
    {
        public CrateSpec(Coat coat, bool hidden = false, bool sleepy = false, int locked = 0, bool piled = false, bool tied = false, bool frozen = false,
            int fuse = 0, bool chameleon = false)
        {
            Chameleon = chameleon;
            Tied = tied;
            Frozen = frozen;
            Fuse = fuse;
            Coat = coat;
            Hidden = hidden;
            Sleepy = sleepy;
            Lock = locked;
            Piled = piled;
        }

        public Coat Coat { get; }
        public bool Hidden { get; }
        public bool Sleepy { get; }
        /// <summary>A padlock that opens after this many crates are opened elsewhere; 0 for none.</summary>
        public int Lock { get; }
        /// <summary>
        /// Waits in the pile behind its column, unseen: each crate opened in the column brings the next one
        /// out of the pile, at the back. A piled crate has nothing else on it.
        /// </summary>
        public bool Piled { get; }
        /// <summary>A front crate tied to the front crate of the column to its right: a tap on either opens both.</summary>
        public bool Tied { get; }
        /// <summary>Under ice: the first tap at the front cracks it, the next opens the crate. A frozen crate has nothing else on it.</summary>
        public bool Frozen { get; }
        /// <summary>
        /// A lit fuse of this many steps on a front crate: each crate opened elsewhere while it is at the front burns one,
        /// and the level is lost if it burns down before the crate opens; 0 for none. A fuse crate has nothing else on it.
        /// </summary>
        public int Fuse { get; }
        /// <summary>
        /// A front crate whose color moves on: each crate opened anywhere passes the colors of the front chameleon crates
        /// one to the left, so each takes the color of the next one to its right (the last the first's). A chameleon crate
        /// has nothing else on it.
        /// </summary>
        public bool Chameleon { get; }

        /// <summary>
        /// Parses "R", "R?" (hidden), "R*" (sleepy), "R3" (locked for 3 crates) "R+" (piled), "R~" (tied to the next column's
        /// front crate), "R#" (frozen), "R!5" (a fuse of 5) or "R@" (a chameleon).
        /// </summary>
        public static CrateSpec Parse(string token)
        {
            if (token != null && token.Length == 3 && token[1] == '!' && token[2] >= '1' && token[2] <= '9')
                return new CrateSpec(CoatCodes.Parse(token[0]), fuse: token[2] - '0');
            if (string.IsNullOrEmpty(token) || token.Length > 2)
                throw new FormatException($"Invalid crate token '{token}'.");
            var coat = CoatCodes.Parse(token[0]);
            var modifier = token.Length == 2 ? token[1] : ' ';
            var locked = modifier >= '1' && modifier <= '9' ? modifier - '0' : 0;
            if (modifier != ' ' && modifier != '?' && modifier != '*' && modifier != '+' && modifier != '~' && modifier != '#' && modifier != '@'
                && locked == 0)
                throw new FormatException($"Invalid crate modifier in '{token}'.");
            return new CrateSpec(coat, modifier == '?', modifier == '*', locked, modifier == '+', modifier == '~', modifier == '#', chameleon: modifier == '@');
        }
    }

    /// <summary>
    /// Immutable level definition. Crate columns are back to front, a column's piled crates first; basket
    /// columns are active first, and <see cref="Covered"/> marks the baskets under a lid.
    /// </summary>
    public sealed class LevelData
    {
        public LevelData(int capacity, IReadOnlyList<IReadOnlyList<CrateSpec>> crates, IReadOnlyList<IReadOnlyList<Coat>> baskets,
            IReadOnlyList<IReadOnlyList<bool>> covered = null, IReadOnlyList<IReadOnlyList<bool>> doubled = null,
            IReadOnlyList<IReadOnlyList<int>> chained = null, IReadOnlyList<IReadOnlyList<int>> moving = null,
            IReadOnlyList<IReadOnlyList<bool>> rainbow = null)
        {
            Capacity = capacity;
            Crates = crates;
            Baskets = baskets;
            Covered = covered ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Doubled = doubled ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Chained = chained ?? baskets.Select(col => (IReadOnlyList<int>)new int[col.Count]).ToList();
            Moving = moving ?? baskets.Select(col => (IReadOnlyList<int>)new int[col.Count]).ToList();
            Rainbow = rainbow ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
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

        public static LevelData Parse(int capacity, string[][] crates, string[][] baskets)
        {
            var crateColumns = crates.Select(col => (IReadOnlyList<CrateSpec>)col.Select(CrateSpec.Parse).ToList()).ToList();
            var basketColumns = baskets.Select(col => (IReadOnlyList<Coat>)col.Select(ParseBasket).ToList()).ToList();
            var covered = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.EndsWith("?")).ToList()).ToList();
            var doubled = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.Length == 2 && t[1] == '2').ToList()).ToList();
            var chained = baskets.Select(col => (IReadOnlyList<int>)col.Select(t => t.Length == 3 ? t[2] - '0' : 0).ToList()).ToList();
            var moving = baskets.Select(col => (IReadOnlyList<int>)col.Select(t => t.EndsWith(">") ? 1 : t.EndsWith("<") ? -1 : 0).ToList()).ToList();
            var rainbow = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t == "*").ToList()).ToList();
            return new LevelData(capacity, crateColumns, basketColumns, covered, doubled, chained, moving, rainbow);
        }

        private static bool Plain(CrateSpec spec) => !spec.Hidden && !spec.Sleepy && spec.Lock == 0 && !spec.Piled && !spec.Frozen && spec.Fuse == 0 && !spec.Chameleon;

        // "R", "R?" for a covered basket, "R2" for a double one, "R=3" for one chained for 3 baskets "R>" ("R<") for one moving right (left), or "*" for a rainbow one.
        private static Coat ParseBasket(string token)
        {
            if (token == "*") return default;
            if (token != null && token.Length == 3 && token[1] == '=' && token[2] >= '1' && token[2] <= '9') return CoatCodes.Parse(token[0]);
            if (string.IsNullOrEmpty(token) || token.Length > 2 || (token.Length == 2 && token[1] != '?' && token[1] != '2' && token[1] != '>' && token[1] != '<'))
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
            var crateCounts = Crates.SelectMany(c => c).GroupBy(c => c.Coat).ToDictionary(g => g.Key, g => g.Count());
            // A double basket counts as two, a rainbow one as none: it takes what the others leave.
            var basketCounts = Baskets.SelectMany((col, c) => col.SelectMany((coat, k) => Enumerable.Repeat(coat, Rainbow[c][k] ? 0 : Doubled[c][k] ? 2 : 1)))
                .GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
            foreach (Coat coat in Enum.GetValues(typeof(Coat)))
            {
                crateCounts.TryGetValue(coat, out var crateCount);
                basketCounts.TryGetValue(coat, out var basketCount);
                if (crateCount * Basket.PerCrate != basketCount)
                    throw new ArgumentException($"Coat {coat}: {crateCount} crates need {crateCount * Basket.PerCrate} baskets, got {basketCount}.");
            }
        }
    }
}
