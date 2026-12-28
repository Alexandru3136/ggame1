using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Puts the pieces of the board on a level that is already laid: a wooden crate over four crates, sacks and arrows. Each
    /// is placed only where every crate still comes out in the end and the player keeps enough open crates at the start.
    /// </summary>
    public static class LevelPieces
    {
        /// <summary>
        /// Lays a level with pieces out of its crates' colors. Its baskets come in the order its crates can be opened, not in
        /// that of the rows: what lies under wood, behind a gate or behind an arrow comes out long after its row.
        /// </summary>
        internal static LevelData Lay(LevelParams p, List<Coat> coats, Rng rng)
        {
            var gate = p.Gates > 0 ? LevelGates.Deal(coats, rng) : null;
            var columns = gate?.Columns ?? LevelBoards.Deal(coats, new int[LevelBoards.Across(coats.Count)], rng);
            var crates = LevelGenerator.AddModifiers(columns, new int[columns.Count], p, rng);
            crates = Place(p, gate?.Stand(crates) ?? LevelBoards.Gap(crates, rng), rng); // A gate is a gap already.
            var met = new List<Coat>();
            foreach (var wave in LevelData.Waves(crates))
            {
                var order = wave.ToList();
                rng.Shuffle(order);
                foreach (var x in order) met.AddRange(Enumerable.Repeat(x.Spec.Coat, gate?.Behind(x.Column, x.Row) == true ? 2 : 1));
            }
            return new LevelData(p.Capacity, crates, LevelGenerator.BuildBaskets(met, p.Spread, rng), board: true);
        }

        private static IReadOnlyList<IReadOnlyList<CrateSpec>> Place(LevelParams p, IReadOnlyList<IReadOnlyList<CrateSpec>> crates, Rng rng)
        {
            if (p.Boxes > 0) crates = Boxes(crates, p.Boxes, rng);
            if (p.Arrows > 0) crates = Arrows(crates, p.Arrows, rng);
            if (p.Sacks > 0) crates = Sacks(crates, p.Sacks, rng);
            return crates;
        }

        private static bool Takes(CrateSpec s) => !s.Wall && LevelMarks.Plain(s.Hidden ? new CrateSpec(s.Coat) : s);

        // Lays wood over squares of two by two plain crates; with enough crates beside it to burst it.
        private static IReadOnlyList<IReadOnlyList<CrateSpec>> Boxes(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int wanted, Rng rng)
        {
            for (var number = 1; number <= wanted; number++)
            {
                var grid = new BoardGrid(crates);
                var corners = grid.All.Select(x => (x.Column, x.Row)).ToList();
                rng.Shuffle(corners);
                foreach (var (column, row) in corners)
                {
                    var square = new[] { (column, row), (column + 1, row), (column, row + 1), (column + 1, row + 1) };
                    if (!square.All(at => grid.At(at.Item1, at.Item2) is CrateSpec s && Takes(s))) continue;
                    var beside = square.SelectMany(at => BoardGrid.Around(at.Item1, at.Item2)).Distinct().Where(at => !square.Contains(at))
                        .Count(at => grid.At(at.Column, at.Row) is CrateSpec s && !s.Wall && s.Box == 0);
                    if (beside < GameSession.BoxHits) continue;
                    var laid = With(crates, (c, r, s) => square.Contains((c, r)) ? CrateSpec.Boxed(s.Coat, number) : s);
                    if (!Playable(laid)) continue;
                    crates = laid;
                    break;
                }
            }
            return crates;
        }

        // Draws arrows on plain crates, toward the funnel twice as often as to each side: a chain of them is a riddle in what order.
        private static IReadOnlyList<IReadOnlyList<CrateSpec>> Arrows(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int wanted, Rng rng)
        {
            var spots = new BoardGrid(crates).All.Where(x => Takes(x.Spec)).ToList();
            rng.Shuffle(spots);
            foreach (var spot in spots)
            {
                if (wanted == 0) break;
                var ways = new List<Way> { Way.Front, Way.Front, Way.Left, Way.Right };
                rng.Shuffle(ways);
                foreach (var way in ways)
                {
                    var (column, row) = BoardGrid.Toward(spot.Column, spot.Row, way);
                    if (!(new BoardGrid(crates).At(column, row) is CrateSpec ahead) || ahead.Wall || ahead.Box > 0) continue;
                    var drawn = With(crates, (c, r, s) => c == spot.Column && r == spot.Row ? new CrateSpec(s.Coat, way: way) : s);
                    if (!Playable(drawn)) continue;
                    crates = drawn;
                    wanted--;
                    break;
                }
            }
            return crates;
        }

        // Sacks behind the front row, so the player sees one stand up when its turn comes.
        private static IReadOnlyList<IReadOnlyList<CrateSpec>> Sacks(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int wanted, Rng rng)
        {
            var spots = new BoardGrid(crates).All.Where(x => x.Row > 0 && Takes(x.Spec)).Select(x => (x.Column, x.Row)).ToList();
            rng.Shuffle(spots);
            var sacks = new HashSet<(int, int)>(spots.Take(wanted));
            return With(crates, (c, r, s) => sacks.Contains((c, r)) ? new CrateSpec(s.Coat, sack: true) : s);
        }

        // Every crate comes out in the end, and enough of the front row can be opened at once.
        private static bool Playable(IReadOnlyList<IReadOnlyList<CrateSpec>> crates) =>
            crates.Count(col => col.Count > 0 && !col[col.Count - 1].Wall && col[col.Count - 1].Way == Way.None && col[col.Count - 1].Box == 0)
                >= Math.Min(LevelBoards.LeastFront, crates.Count) && LevelData.Opens(crates);

        // The board with each crate, by column and row from the front, changed; piled ones stay.
        private static IReadOnlyList<IReadOnlyList<CrateSpec>> With(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, Func<int, int, CrateSpec, CrateSpec> change) =>
            crates.Select((col, c) => (IReadOnlyList<CrateSpec>)col.Select((s, k) => s.Piled ? s : change(c, col.Count - 1 - k, s)).ToList()).ToList();
    }
}
