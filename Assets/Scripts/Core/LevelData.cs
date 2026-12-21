using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    public readonly struct CrateSpec
    {
        public CrateSpec(Coat coat, bool hidden = false, bool sleepy = false, int locked = 0, bool piled = false, bool tied = false)
        {
            Tied = tied;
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

        /// <summary>Parses "R", "R?" (hidden), "R*" (sleepy), "R3" (locked for 3 crates) "R+" (piled) or "R~" (tied to the next column's front crate).</summary>
        public static CrateSpec Parse(string token)
        {
            if (string.IsNullOrEmpty(token) || token.Length > 2)
                throw new FormatException($"Invalid crate token '{token}'.");
            var coat = CoatCodes.Parse(token[0]);
            var modifier = token.Length == 2 ? token[1] : ' ';
            var locked = modifier >= '1' && modifier <= '9' ? modifier - '0' : 0;
            if (modifier != ' ' && modifier != '?' && modifier != '*' && modifier != '+' && modifier != '~' && locked == 0)
                throw new FormatException($"Invalid crate modifier in '{token}'.");
            return new CrateSpec(coat, modifier == '?', modifier == '*', locked, modifier == '+', modifier == '~');
        }
    }

    /// <summary>
    /// Immutable level definition. Crate columns are back to front, a column's piled crates first; basket
    /// columns are active first.
    /// </summary>
    public sealed class LevelData
    {
        public LevelData(int capacity, IReadOnlyList<IReadOnlyList<CrateSpec>> crates, IReadOnlyList<IReadOnlyList<Coat>> baskets)
        {
            Capacity = capacity;
            Crates = crates;
            Baskets = baskets;
            Validate();
        }

        public int Capacity { get; }
        public IReadOnlyList<IReadOnlyList<CrateSpec>> Crates { get; }
        public IReadOnlyList<IReadOnlyList<Coat>> Baskets { get; }

        public static LevelData Parse(int capacity, string[][] crates, string[][] baskets)
        {
            var crateColumns = crates.Select(col => (IReadOnlyList<CrateSpec>)col.Select(CrateSpec.Parse).ToList()).ToList();
            var basketColumns = baskets.Select(col => (IReadOnlyList<Coat>)col.Select(t => ParseBasket(t)).ToList()).ToList();
            return new LevelData(capacity, crateColumns, basketColumns);
        }

        private static bool Plain(CrateSpec spec) => !spec.Hidden && !spec.Sleepy && spec.Lock == 0 && !spec.Piled;

        private static Coat ParseBasket(string token)
        {
            if (string.IsNullOrEmpty(token) || token.Length != 1)
                throw new FormatException($"Invalid basket token '{token}'.");
            return CoatCodes.Parse(token[0]);
        }

        // Every crate fills exactly Basket.PerCrate baskets of its coat.
        private void Validate()
        {
            if (Capacity <= 0) throw new ArgumentException("Capacity must be positive.");
            foreach (var column in Crates)
            {
                var piled = column.TakeWhile(c => c.Piled).Count();
                if (column.Skip(piled).Any(c => c.Piled)) throw new ArgumentException("Piled crates come first in their column.");
                if (piled > 0 && piled == column.Count) throw new ArgumentException("A pile needs a crate in front of it.");
                if (column.Any(c => c.Piled && (c.Hidden || c.Sleepy || c.Lock > 0))) throw new ArgumentException("A piled crate is plain.");
            }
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
            var basketCounts = Baskets.SelectMany(c => c).GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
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
