using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Chains baskets (<see cref="Basket.Chain"/>): the second or third basket of a column, one a column, picked at
    /// random, so each chain is in sight before it matters and counts down once its basket comes to the front.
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
    }
}
