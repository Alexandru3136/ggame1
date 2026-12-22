using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Adds rainbow baskets (<see cref="Basket.Rainbow"/>) to a level's baskets: each goes second or third in a column
    /// of its own, so it is in sight before it comes to the front. The colored baskets stay as they were. Color baskets
    /// (<see cref="Basket.Shift"/>) go the same way, each starting in a color of the level.
    /// </summary>
    public static class LevelRainbow
    {
        public static LevelData Make(int capacity, IReadOnlyList<IReadOnlyList<CrateSpec>> crates, IReadOnlyList<IReadOnlyList<Coat>> baskets,
            int wanted, Rng rng, bool shifting = false)
        {
            var levelCoats = baskets.SelectMany(col => col).Distinct().OrderBy(c => c).ToList();
            var columns = Enumerable.Range(0, baskets.Count).ToList();
            rng.Shuffle(columns);
            var coats = baskets.Select(col => col.ToList()).ToList();
            var rainbow = baskets.Select(col => col.Select(_ => false).ToList()).ToList();
            foreach (var c in columns.Take(wanted))
            {
                var k = 1 + rng.Next(System.Math.Min(2, coats[c].Count));
                coats[c].Insert(k, shifting ? levelCoats[rng.Next(levelCoats.Count)] : default);
                rainbow[c].Insert(k, true);
            }
            var marked = rainbow.Select(col => (IReadOnlyList<bool>)col).ToList();
            var colored = coats.Select(col => (IReadOnlyList<Coat>)col).ToList();
            return shifting ? new LevelData(capacity, crates, colored, shifting: marked) : new LevelData(capacity, crates, colored, rainbow: marked);
        }
    }
}
