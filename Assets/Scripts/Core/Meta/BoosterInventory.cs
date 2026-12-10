using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Boosters the player holds, from the starter pack and win streaks. A held booster is used
    /// before coins or an ad, and only taken when it acted.
    /// </summary>
    public sealed class BoosterInventory
    {
        public static IReadOnlyList<Booster> All { get; } = (Booster[])Enum.GetValues(typeof(Booster));

        private readonly Dictionary<Booster, int> counts = All.ToDictionary(b => b, b => 0);

        public BoosterInventory(IReadOnlyDictionary<Booster, int> held = null)
        {
            if (held == null) return;
            foreach (var pair in held) counts[pair.Key] = Math.Max(0, pair.Value);
        }

        public int Count(Booster booster) => counts[booster];

        public void Add(Booster booster, int count = 1)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            counts[booster] += count;
        }

        /// <summary>Takes one <paramref name="booster"/>; false, changing nothing, if none is held.</summary>
        public bool TryTake(Booster booster)
        {
            if (counts[booster] == 0) return false;
            counts[booster]--;
            return true;
        }

        /// <summary>A copy of the counts, for the save.</summary>
        public Dictionary<Booster, int> Snapshot() => new Dictionary<Booster, int>(counts);
    }

    /// <summary>The GDD's win streak: every third level won in a row gives a booster at random.</summary>
    public static class WinStreak
    {
        public const int Every = 3;

        /// <summary>The booster a streak of <paramref name="wins"/> gives, or null if it gives none.</summary>
        public static Booster? Reward(int wins, Rng rng) =>
            wins > 0 && wins % Every == 0 ? BoosterInventory.All[rng.Next(BoosterInventory.All.Count)] : (Booster?)null;
    }
}
