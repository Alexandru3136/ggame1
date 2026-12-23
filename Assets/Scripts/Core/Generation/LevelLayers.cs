using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Makes two-layer crates (<see cref="CrateSpec.Under"/>): a plain crate at the front of its column or right behind it, one a
    /// column, takes the back crate of one of the deepest other columns under it, if that is another color. The level keeps
    /// its cats, and has a crate less on the board for each.
    /// </summary>
    public static class LevelLayers
    {
        public static IReadOnlyList<IReadOnlyList<CrateSpec>> Make(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int wanted, Rng rng)
        {
            var columns = crates.Select(col => col.ToList()).ToList();
            var order = Enumerable.Range(0, columns.Count).ToList();
            rng.Shuffle(order);
            var made = 0;
            foreach (var c in order)
            {
                if (made == wanted) break;
                var column = columns[c];
                var spots = Enumerable.Range(0, column.Count).Where(k => k >= column.Count - 2 && LevelMarks.Plain(column[k])).ToList();
                rng.Shuffle(spots);
                var deepest = columns.Max(col => col.Count);
                foreach (var k in spots)
                {
                    var top = column[k].Coat;
                    var donors = order.Where(d => d != c && deepest > 1 && columns[d].Count == deepest && columns[d][0].Under == null && columns[d][0].Coat != top).ToList();
                    if (donors.Count == 0) continue;
                    column[k] = new CrateSpec(top, under: columns[donors[0]][0].Coat);
                    columns[donors[0]].RemoveAt(0);
                    made++;
                    break;
                }
            }
            return columns.Select(col => (IReadOnlyList<CrateSpec>)col).ToList();
        }
    }
}
