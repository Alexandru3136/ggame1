using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Chains baskets (<see cref="Basket.Chain"/>) and makes moving ones (<see cref="Basket.Way"/>): the second or third basket of a column, one a column, picked at
    /// random, so each is in sight before it matters and acts once its basket comes to the front.
    /// </summary>
    public static class LevelChains
    {
        /// <summary>Per basket, its chain: up to <paramref name="wanted"/> baskets get <see cref="DifficultyCurve.ChainLength"/>.</summary>
        public static IReadOnlyList<IReadOnlyList<int>> Make(IReadOnlyList<IReadOnlyList<Coat>> baskets, int wanted, Rng rng)
        {
            var columns = Enumerable.Range(0, baskets.Count).Where(c => baskets[c].Count > 1).ToList();
            rng.Shuffle(columns);
            var chained = baskets.Select(col => new int[col.Count]).ToList();
            foreach (var c in columns.Take(wanted))
                chained[c][1 + rng.Next(System.Math.Min(2, baskets[c].Count - 1))] = DifficultyCurve.ChainLength;
            return chained.Select(col => (IReadOnlyList<int>)col).ToList();
        }

        /// <summary>Per basket, whether it blinks (or, in its own pattern, is impatient): up to <paramref name="wanted"/> baskets, second or third in their column, one a column.</summary>
        public static IReadOnlyList<IReadOnlyList<bool>> Blinkers(IReadOnlyList<IReadOnlyList<Coat>> baskets, int wanted, Rng rng)
        {
            var columns = Enumerable.Range(0, baskets.Count).Where(c => baskets[c].Count > 1).ToList();
            rng.Shuffle(columns);
            var blinking = baskets.Select(col => new bool[col.Count]).ToList();
            foreach (var c in columns.Take(wanted)) blinking[c][1 + rng.Next(System.Math.Min(2, baskets[c].Count - 1))] = true;
            return blinking.Select(col => (IReadOnlyList<bool>)col).ToList();
        }

        /// <summary>
        /// Per basket, the number of its linked pair, 0 for none: up to <paramref name="pairs"/> pairs, side by side in two neighboring
        /// columns, second or third in both, one pair a column.
        /// </summary>
        public static IReadOnlyList<IReadOnlyList<int>> Links(IReadOnlyList<IReadOnlyList<Coat>> baskets, int pairs, Rng rng)
        {
            var linked = baskets.Select(col => new int[col.Count]).ToList();
            var lefts = Enumerable.Range(0, System.Math.Max(0, baskets.Count - 1)).ToList();
            rng.Shuffle(lefts);
            var made = 0;
            foreach (var c in lefts)
            {
                var depth = System.Math.Min(baskets[c].Count, baskets[c + 1].Count);
                if (made == pairs || depth < 2 || linked[c].Any(n => n > 0) || linked[c + 1].Any(n => n > 0)) continue;
                var k = 1 + rng.Next(System.Math.Min(2, depth - 1));
                linked[c][k] = linked[c + 1][k] = ++made;
            }
            return linked.Select(col => (IReadOnlyList<int>)col).ToList();
        }

        /// <summary>
        /// Per basket, its way: up to <paramref name="wanted"/> baskets, second or third in their column, one a column, move;
        /// one on an edge column heads inwards, the others either way.
        /// </summary>
        public static IReadOnlyList<IReadOnlyList<int>> Movers(IReadOnlyList<IReadOnlyList<Coat>> baskets, int wanted, Rng rng)
        {
            var columns = Enumerable.Range(0, baskets.Count).Where(c => baskets[c].Count > 1).ToList();
            rng.Shuffle(columns);
            var moving = baskets.Select(col => new int[col.Count]).ToList();
            foreach (var c in columns.Take(wanted))
            {
                var way = c == 0 ? 1 : c == baskets.Count - 1 ? -1 : rng.Next(2) == 0 ? -1 : 1;
                moving[c][1 + rng.Next(System.Math.Min(2, baskets[c].Count - 1))] = way;
            }
            return moving.Select(col => (IReadOnlyList<int>)col).ToList();
        }
    }
}
