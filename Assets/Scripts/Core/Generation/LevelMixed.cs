using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Makes mixed baskets (<see cref="Basket.Mix"/>) in pairs: two baskets of two colors, second or third in two columns,
    /// become one with holes red, green, red and one with green, red, green, so each color keeps as many holes as it had.
    /// </summary>
    public static class LevelMixed
    {
        /// <summary>Per basket, the colors of its holes, null for one left as it was: up to <paramref name="pairs"/> pairs.</summary>
        public static IReadOnlyList<IReadOnlyList<IReadOnlyList<Coat>>> Make(IReadOnlyList<IReadOnlyList<Coat>> baskets, int pairs, Rng rng)
        {
            var mixed = baskets.Select(col => new IReadOnlyList<Coat>[col.Count]).ToList();
            var spots = baskets.SelectMany((col, c) => col.Select((coat, k) => (coat, c, k)).Where(x => x.k == 1 || x.k == 2)).ToList();
            rng.Shuffle(spots);
            for (var p = 0; p < pairs; p++)
            {
                var found = spots.SelectMany(a => spots.Where(b => b.c != a.c && b.coat != a.coat).Select(b => (a, b))).Take(1).ToList();
                if (found.Count == 0) break;
                var (first, second) = found[0];
                mixed[first.c][first.k] = new[] { first.coat, second.coat, first.coat };
                mixed[second.c][second.k] = new[] { second.coat, first.coat, second.coat };
                spots.RemoveAll(x => x.c == first.c || x.c == second.c);
            }
            return mixed.Select(col => (IReadOnlyList<IReadOnlyList<Coat>>)col).ToList();
        }
    }
}
