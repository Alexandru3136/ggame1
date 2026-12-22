using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Adds rainbow baskets (<see cref="Basket.Rainbow"/>) to a level's baskets: each goes second or third in a column
    /// of its own, so it is in sight before it comes to the front. The colored baskets stay as they were.
    /// </summary>
    public static class LevelRainbow
    {
        public static LevelData Make(int capacity, IReadOnlyList<IReadOnlyList<CrateSpec>> crates, IReadOnlyList<IReadOnlyList<Coat>> baskets,
            int wanted, Rng rng)
        {
            var columns = Enumerable.Range(0, baskets.Count).ToList();
            rng.Shuffle(columns);
            var coats = baskets.Select(col => col.ToList()).ToList();
            var rainbow = baskets.Select(col => col.Select(_ => false).ToList()).ToList();
            foreach (var c in columns.Take(wanted))
            {
                var k = 1 + rng.Next(System.Math.Min(2, coats[c].Count));
                coats[c].Insert(k, default);
                rainbow[c].Insert(k, true);
            }
            return new LevelData(capacity, crates, coats.Select(col => (IReadOnlyList<Coat>)col).ToList(), rainbow: rainbow.Select(col => (IReadOnlyList<bool>)col).ToList());
        }
    }
}
