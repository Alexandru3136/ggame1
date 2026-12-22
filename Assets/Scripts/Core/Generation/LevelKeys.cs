using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Puts keys in crates (<see cref="CrateSpec.Key"/>) and padlocks on baskets (<see cref="Basket.Locked"/>), one of each
    /// a pair: a key goes in a plain crate in sight at the front or right behind it, a padlock on the second or third basket
    /// of a column, one a column, so the player sees both before it matters.
    /// </summary>
    public static class LevelKeys
    {
        public static LevelData Make(int capacity, IReadOnlyList<IReadOnlyList<CrateSpec>> crates, IReadOnlyList<IReadOnlyList<Coat>> baskets,
            int wanted, Rng rng)
        {
            var spots = crates.SelectMany((col, c) => col.Select((s, k) => (s, c, k)).Where(x => x.k >= col.Count - 2 && Plain(x.s)))
                .Select(x => (x.c, x.k)).ToList();
            rng.Shuffle(spots);
            var columns = Enumerable.Range(0, baskets.Count).Where(c => baskets[c].Count > 1).ToList();
            rng.Shuffle(columns);
            var pairs = System.Math.Min(wanted, System.Math.Min(spots.Count, columns.Count));
            var keyed = new HashSet<(int, int)>(spots.Take(pairs));
            var locked = baskets.Select(col => new bool[col.Count]).ToList();
            foreach (var c in columns.Take(pairs)) locked[c][1 + rng.Next(System.Math.Min(2, baskets[c].Count - 1))] = true;
            var keyedCrates = crates.Select((col, c) => (IReadOnlyList<CrateSpec>)col.Select((s, k) =>
                keyed.Contains((c, k)) ? new CrateSpec(s.Coat, key: true) : s).ToList()).ToList();
            return new LevelData(capacity, keyedCrates, baskets, locked: locked.Select(col => (IReadOnlyList<bool>)col).ToList());
        }

        private static bool Plain(CrateSpec s) =>
            !s.Hidden && !s.Sleepy && s.Lock == 0 && !s.Piled && !s.Tied && !s.Frozen && s.Fuse == 0 && !s.Chameleon;
    }
}
