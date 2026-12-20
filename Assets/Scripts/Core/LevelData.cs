using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    public readonly struct CrateSpec
    {
        public CrateSpec(Coat coat, bool hidden = false, bool sleepy = false, int locked = 0)
        {
            Coat = coat;
            Hidden = hidden;
            Sleepy = sleepy;
            Lock = locked;
        }

        public Coat Coat { get; }
        public bool Hidden { get; }
        public bool Sleepy { get; }
        /// <summary>A padlock that opens after this many crates are opened elsewhere; 0 for none.</summary>
        public int Lock { get; }

        /// <summary>Parses "R", "R?" (hidden), "R*" (sleepy) or "R3" (locked for 3 crates).</summary>
        public static CrateSpec Parse(string token)
        {
            if (string.IsNullOrEmpty(token) || token.Length > 2)
                throw new FormatException($"Invalid crate token '{token}'.");
            var coat = CoatCodes.Parse(token[0]);
            var modifier = token.Length == 2 ? token[1] : ' ';
            var locked = modifier >= '1' && modifier <= '9' ? modifier - '0' : 0;
            if (modifier != ' ' && modifier != '?' && modifier != '*' && locked == 0)
                throw new FormatException($"Invalid crate modifier in '{token}'.");
            return new CrateSpec(coat, modifier == '?', modifier == '*', locked);
        }
    }

    /// <summary>Immutable level definition. Crate columns are back to front; basket columns are active first.</summary>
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
