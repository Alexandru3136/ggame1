using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Puts keys in crates (<see cref="CrateSpec.Key"/>) and padlocks on baskets (<see cref="Basket.Locked"/>), one of each
    /// a pair: a key goes in a plain crate in sight at the front or right behind it, a padlock on the second or third basket
    /// of a column, one a column, so the player sees both before it matters. It also pairs twin crates (<see cref="Twins"/>).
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

        /// <summary>
        /// Pairs up twin crates (<see cref="CrateSpec.Twin"/>): each pair a plain front crate and a plain crate in sight in
        /// another column, behind its front one where there is such, so opening one pulls the other out of its column.
        /// </summary>
        public static IReadOnlyList<IReadOnlyList<CrateSpec>> Twins(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int pairs, Rng rng)
        {
            var spots = crates.SelectMany((col, c) => col.Select((s, k) => (s, c, k, front: k == col.Count - 1)).Where(x => Plain(x.s))).ToList();
            rng.Shuffle(spots);
            var twin = new Dictionary<(int, int), int>();
            var used = new HashSet<int>();
            for (var pair = 1; pair <= pairs; pair++)
            {
                var fronts = spots.Where(x => x.front && !used.Contains(x.c)).ToList();
                if (fronts.Count == 0) break;
                var a = fronts[0];
                var others = spots.Where(x => x.c != a.c && !used.Contains(x.c)).OrderBy(x => x.front ? 1 : 0).ToList();
                if (others.Count == 0) break;
                var b = others[0];
                twin[(a.c, a.k)] = twin[(b.c, b.k)] = pair;
                used.Add(a.c);
                used.Add(b.c);
            }
            return crates.Select((col, c) => (IReadOnlyList<CrateSpec>)col.Select((s, k) =>
                twin.TryGetValue((c, k), out var pair) ? new CrateSpec(s.Coat, twin: pair) : s).ToList()).ToList();
        }

        private static bool Plain(CrateSpec s) =>
            !s.Hidden && !s.Sleepy && s.Lock == 0 && !s.Piled && !s.Tied && !s.Frozen && s.Fuse == 0 && !s.Chameleon && !s.Key && s.Twin == 0;
    }
}
