using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>What the pieces of a board must keep (<see cref="CrateSpec.Piece"/>, <see cref="CrateSpec.Gate"/>).</summary>
    public sealed partial class LevelData
    {
        // A column's crates, those behind its gate twice, for their cats come out twice.
        private static IEnumerable<CrateSpec> Loads(IReadOnlyList<CrateSpec> column)
        {
            var gate = -1;
            for (var k = 0; k < column.Count; k++) if (column[k].Gate) gate = k;
            for (var k = 0; k < column.Count; k++)
            {
                if (column[k].Wall) continue;
                yield return column[k];
                if (k < gate) yield return column[k];
            }
        }

        private void ValidatePieces()
        {
            var all = Crates.SelectMany(col => col).ToList();
            if (!all.Any(s => s.Piece || s.Gate)) return;
            if (!Board) throw new ArgumentException("Arrows, wooden crates, sacks and gates stand on a board.");
            if (all.Any(s => s.Piece && ((s.Way != Way.None ? 1 : 0) + (s.Sack ? 1 : 0) + (s.Box > 0 ? 1 : 0) > 1 || s.Tied || !Plain(new CrateSpec(s.Coat, s.Hidden, s.Sleepy,
                    s.Lock, s.Piled, s.Tied, s.Frozen, s.Fuse, s.Chameleon, s.Key, s.Twin, s.Turn, s.Glass, s.Portal, s.Second, s.Clock, s.Under, s.Masked, s.Wall)))))
                throw new ArgumentException("An arrow, a sack or a crate under wood has nothing else on it.");
            var at = new BoardGrid(Crates);
            foreach (var box in at.All.Where(x => x.Spec.Box > 0).GroupBy(x => x.Spec.Box))
            {
                int column = box.Min(x => x.Column), row = box.Min(x => x.Row);
                if (box.Count() != 4 || box.Any(x => x.Column > column + 1 || x.Row > row + 1)) throw new ArgumentException("A wooden crate covers a square of two by two crates.");
            }
            foreach (var x in at.All.Where(x => x.Spec.Way != Way.None))
            {
                var (column, row) = BoardGrid.Toward(x.Column, x.Row, x.Spec.Way);
                if (!(at.At(column, row) is CrateSpec ahead) || ahead.Wall || ahead.Box > 0) throw new ArgumentException("An arrow points at a crate.");
            }
            var gates = at.All.Where(x => x.Spec.Gate).OrderBy(x => x.Row).ThenBy(x => x.Column).ToList();
            if (gates.GroupBy(x => x.Column).Any(g => g.Count() > 1) || gates.Count % 2 != 0
                || gates.Where((x, i) => i % 2 == 1).Where((x, i) => x.Row != gates[2 * i].Row || x.Column != gates[2 * i].Column + 1).Any())
                throw new ArgumentException("A gate stands across two neighboring columns, one a column.");
        }

        /// <summary>
        /// Whether every crate of a board, given as columns back to front, comes out in the end, opening all that can: from the
        /// front row or beside an empty place, an arrow once the place it points at is empty, and those under a wooden crate
        /// once enough crates beside it opened. Opening one never shuts another in, so the order does not matter.
        /// </summary>
        internal static bool Opens(IReadOnlyList<IReadOnlyList<CrateSpec>> columns)
        {
            var waves = Waves(columns);
            return waves.Sum(wave => wave.Count) == columns.Sum(col => col.Count(s => !s.Wall && !s.Piled));
        }

        /// <summary>The crates of a board in the order they can come out: all those of the first wave at once, then what they let out, and so on.</summary>
        internal static List<List<BoardGrid.Spot>> Waves(IReadOnlyList<IReadOnlyList<CrateSpec>> columns)
        {
            var waves = new List<List<BoardGrid.Spot>>();
            var grid = new BoardGrid(columns);
            var empty = new HashSet<(int, int)>();
            var left = grid.All.Where(x => !x.Spec.Wall).ToList();
            var beside = left.Where(x => x.Spec.Box > 0).GroupBy(x => x.Spec.Box).ToDictionary(g => g.Key, g => g.SelectMany(x => BoardGrid.Around(x.Column, x.Row))
                .Where(p => grid.At(p.Column, p.Row) is CrateSpec s && !s.Wall && s.Box != g.Key).Distinct().ToList());
            bool Burst(int box) => beside[box].Count(empty.Contains) >= Math.Min(GameSession.BoxHits, beside[box].Count);
            bool Out(BoardGrid.Spot x) => x.Spec.Box > 0 && !Burst(x.Spec.Box) ? false
                : x.Spec.Way != Way.None ? empty.Contains(BoardGrid.Toward(x.Column, x.Row, x.Spec.Way))
                : x.Row == 0 || BoardGrid.Around(x.Column, x.Row).Any(empty.Contains);
            while (left.Count > 0)
            {
                var opened = left.Where(Out).ToList();
                if (opened.Count == 0) break;
                waves.Add(opened);
                foreach (var x in opened) empty.Add((x.Column, x.Row));
                left.RemoveAll(x => empty.Contains((x.Column, x.Row)));
            }
            return waves;
        }
    }

    /// <summary>The places of a board, given as columns back to front, by column and row from the front; piled crates have none.</summary>
    internal sealed class BoardGrid
    {
        internal readonly struct Spot
        {
            public Spot(int column, int row, CrateSpec spec) { Column = column; Row = row; Spec = spec; }
            public int Column { get; }
            public int Row { get; }
            public CrateSpec Spec { get; }
        }

        private readonly IReadOnlyList<IReadOnlyList<CrateSpec>> columns;

        public BoardGrid(IReadOnlyList<IReadOnlyList<CrateSpec>> columns)
        {
            this.columns = columns;
            All = columns.SelectMany((col, c) => col.Select((s, k) => new Spot(c, col.Count - 1 - k, s)).Where(x => !x.Spec.Piled)).ToList();
        }

        /// <summary>Every place, gaps included.</summary>
        public IReadOnlyList<Spot> All { get; }

        /// <summary>What stands at a column and row; null off the board.</summary>
        public CrateSpec? At(int column, int row)
        {
            if (column < 0 || column >= columns.Count || row < 0 || row >= columns[column].Count) return null;
            var spec = columns[column][columns[column].Count - 1 - row];
            return spec.Piled ? (CrateSpec?)null : spec;
        }

        public static (int Column, int Row) Toward(int column, int row, Way way) =>
            way == Way.Front ? (column, row - 1) : way == Way.Back ? (column, row + 1) : way == Way.Left ? (column - 1, row) : (column + 1, row);

        public static IEnumerable<(int Column, int Row)> Around(int column, int row) =>
            new[] { Toward(column, row, Way.Front), Toward(column, row, Way.Back), Toward(column, row, Way.Left), Toward(column, row, Way.Right) };
    }
}
