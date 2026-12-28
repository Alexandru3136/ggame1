using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Deals the crates of a level with a gate (<see cref="CrateSpec.Gate"/>): each crate behind it counts as two of the
    /// level's crates, for its cats come out twice, so it takes the place of two of its color.
    /// </summary>
    public sealed class LevelGates
    {
        /// <summary>The crates behind a gate, at least and at most: more would fill the belt with one tap after another.</summary>
        public const int LeastBehind = 2, MostBehind = 4;
        private const int Outlines = 40;

        /// <summary>The crates by column, back to front, without the gate.</summary>
        public List<List<Coat>> Columns { get; private set; }
        /// <summary>The first of the two columns the gate stands across, and its row from the front.</summary>
        public int Column { get; private set; }
        public int Row { get; private set; }

        /// <summary>Whether a place, by column and row from the front on the board with the gate, is behind it.</summary>
        public bool Behind(int column, int row) => (column == Column || column == Column + 1) && row > Row;

        /// <summary>Deals <paramref name="coats"/>, a level's crates by color; null when no board of that many has room for a gate.</summary>
        public static LevelGates Deal(List<Coat> coats, Rng rng)
        {
            for (var attempt = 0; attempt < Outlines; attempt++) // Not every outline has room for it.
            {
                var behind = LeastBehind + rng.Next(MostBehind - LeastBehind + 1);
                var doubled = new List<Coat>();
                var rest = coats.ToList();
                foreach (var coat in coats.Distinct().ToList())
                {
                    if (doubled.Count == behind) break;
                    if (rest.Count(c => c == coat) < 2) continue;
                    doubled.Add(coat);
                    rest.Remove(coat);
                    rest.Remove(coat);
                }
                if (doubled.Count < behind) continue;
                var across = LevelBoards.Across(rest.Count + behind + 2);
                var columns = LevelBoards.Deal(rest.Concat(doubled).ToList(), new int[across], rng);
                var spots = (from c in Enumerable.Range(0, across - 1) from row in new[] { 0, 1, 2, 3 } where Fits(columns, c, row, behind) select (c, row)).ToList();
                if (spots.Count == 0) continue;
                var (column, at) = spots[rng.Next(spots.Count)];
                var gate = new LevelGates { Columns = columns, Column = column, Row = at };
                var (next, twice) = (0, 0); // The colors go again: the doubled ones behind the gate, the rest everywhere else.
                for (var c = 0; c < across; c++)
                    for (var k = 0; k < columns[c].Count; k++) columns[c][k] = (c == column || c == column + 1) && k < columns[c].Count - at ? doubled[twice++] : rest[next++];
                return gate;
            }
            return null;
        }

        /// <summary>The board with the gate standing on it.</summary>
        public IReadOnlyList<IReadOnlyList<CrateSpec>> Stand(IReadOnlyList<IReadOnlyList<CrateSpec>> crates) => Stand(crates, Column, Row);

        private static IReadOnlyList<IReadOnlyList<CrateSpec>> Stand(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int column, int row) => crates.Select((col, c) =>
        {
            if (c != column && c != column + 1) return col;
            var open = col.ToList();
            open.Insert(col.Count - row, new CrateSpec(default, wall: true, gate: true));
            return open;
        }).ToList();

        // Room for the gate, that many crates behind it, both columns reaching back past it, enough crates in front, and all coming out.
        private static bool Fits(List<List<Coat>> columns, int column, int row, int behind)
        {
            int left = columns[column].Count, right = columns[column + 1].Count;
            if (left - row < 1 || right - row < 1 || left + right - 2 * row != behind) return false;
            if (System.Math.Max(left, right) + 1 > LevelGenerator.MaxDepth || row == 0 && columns.Count - 2 < LevelBoards.LeastFront) return false;
            var plain = columns.Select(col => (IReadOnlyList<CrateSpec>)col.Select(coat => new CrateSpec(coat)).ToList()).ToList();
            return LevelData.Opens(Stand(plain, column, row));
        }
    }
}
