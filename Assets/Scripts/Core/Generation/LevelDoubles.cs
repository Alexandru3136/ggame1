using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Makes double baskets: a basket takes over a basket of its color from another column, met at about the
    /// same time (its row or a neighbor), and holds both baskets' cats. The other column gets one basket shorter.
    /// </summary>
    public static class LevelDoubles
    {
        /// <summary>The baskets, active first, and which of them are double; up to <paramref name="wanted"/> doubles.</summary>
        public static (IReadOnlyList<IReadOnlyList<Coat>> Baskets, IReadOnlyList<IReadOnlyList<bool>> Doubled) Merge(
            IReadOnlyList<IReadOnlyList<Coat>> baskets, int wanted, Rng rng)
        {
            var cols = baskets.Select(col => col.Select(coat => (Coat: coat, Double: false)).ToList()).ToList();
            var spots = cols.SelectMany((col, c) => Enumerable.Range(0, col.Count).Select(k => (c, k))).ToList();
            rng.Shuffle(spots);
            var made = 0;
            foreach (var (c, k) in spots)
            {
                if (made == wanted) break;
                if (k >= cols[c].Count || cols[c][k].Double) continue; // A column grew shorter, or it is double already.
                var partner = Partner(cols, c, k);
                if (partner == null) continue;
                var (c2, k2) = partner.Value;
                cols[c2].RemoveAt(k2);
                cols[c][k] = (cols[c][k].Coat, true);
                made++;
            }
            return (cols.Select(col => (IReadOnlyList<Coat>)col.Select(b => b.Coat).ToList()).ToList(),
                cols.Select(col => (IReadOnlyList<bool>)col.Select(b => b.Double).ToList()).ToList());
        }

        // A single basket of the same color in another column, a row away at most, from a column that keeps a basket.
        private static (int, int)? Partner(List<List<(Coat Coat, bool Double)>> cols, int c, int k)
        {
            for (var d = 0; d <= 1; d++)
                for (var c2 = 0; c2 < cols.Count; c2++)
                {
                    if (c2 == c || cols[c2].Count < 2) continue;
                    foreach (var k2 in new[] { k + d, k - d })
                        if (k2 >= 0 && k2 < cols[c2].Count && !cols[c2][k2].Double && cols[c2][k2].Coat == cols[c][k].Coat) return (c2, k2);
                }
            return null;
        }
    }
}
