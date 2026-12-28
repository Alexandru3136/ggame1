using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// The board (<see cref="LevelData.Board"/>): crates stand still on a grid. One can be opened in the front row, or once a
    /// place next to it, on any side, is empty; a place that held a crate stays empty. The rules speak of a "column" for each
    /// place, which holds its crate and the pile under it. Places are numbered row by row from the front one, so the front
    /// row's have their column's number. A level without a board is a plain row of places, each a queue of crates.
    /// </summary>
    public sealed partial class GameSession
    {
        private int[][] beside; // Per place: the places next to it, walls left out.

        /// <summary>The board's columns; without a board, the places themselves.</summary>
        public int Across { get; private set; }
        /// <summary>The board's rows, the deepest column's.</summary>
        public int Rows { get; private set; }
        private bool board;

        public int ColumnOf(int place) => place % Across;
        /// <summary>A place's row, 0 for the front one.</summary>
        public int RowOf(int place) => place / Across;
        /// <summary>Whether there is a place: not a wall, nor past the end of a shorter column.</summary>
        public bool IsPlace(int place) => beside[place] != null;

        /// <summary>The crate on a place, open or not; null for none.</summary>
        public Crate CrateAt(int place) => crates[place].Count > 0 ? crates[place][crates[place].Count - 1] : null;

        /// <summary>Whether the crate on a place can come out: in the front row, or next to an empty place; one with an arrow, once the place it points at is empty, and one under wood, once that burst.</summary>
        public bool Reached(int place)
        {
            if (!board) return true;
            if (Boxed(place)) return false;
            if (CrateAt(place) is Crate crate && crate.Way != Way.None) return crates[Toward(place, crate.Way)].Count == 0;
            if (place < Across) return true;
            foreach (var next in beside[place])
                if (crates[next].Count == 0) return true;
            return false;
        }

        // Fills the places from a level's columns, back to front, their piles first.
        private void Lay(LevelData level)
        {
            board = level.Board;
            if (!board)
            {
                Across = Math.Max(1, level.Crates.Count);
                Rows = 1;
                foreach (var column in level.Crates)
                {
                    crates.Add(column.Where(s => !s.Piled).Select(s => new Crate(s)).ToList());
                    piles.Add(column.Where(s => s.Piled).Select(s => new Crate(s)).ToList());
                }
                beside = crates.Select((_, c) => new[] { c - 1, c + 1 }.Where(n => n >= 0 && n < crates.Count).ToArray()).ToArray();
                return;
            }
            Across = level.Crates.Count;
            Rows = level.Crates.Max(column => column.Count(s => !s.Piled));
            for (var place = 0; place < Across * Rows; place++) { crates.Add(new List<Crate>()); piles.Add(new List<Crate>()); }
            var there = new bool[Across * Rows];
            for (var c = 0; c < Across; c++)
            {
                var column = level.Crates[c];
                var piled = column.Count(s => s.Piled);
                for (var k = piled; k < column.Count; k++)
                {
                    var place = (column.Count - 1 - k) * Across + c;
                    if (column[k].Wall) continue;
                    there[place] = true;
                    crates[place].Add(new Crate(column[k]));
                    if (k == piled) piles[place].AddRange(column.Take(piled).Select(s => new Crate(s)));
                }
            }
            beside = there.Select((is_, p) => is_ ? Around(p, Across, Rows).Where(n => there[n]).ToArray() : null).ToArray();
            SetPieces(level);
            foreach (var crate in Enumerable.Range(0, crates.Count).Select(FrontCrate).Where(x => x != null)) crate.Hidden = false;
        }

        /// <summary>The numbers of the places on the four sides of one, on a grid.</summary>
        internal static IEnumerable<int> Around(int place, int across, int rows)
        {
            if (place % across > 0) yield return place - 1;
            if (place % across < across - 1) yield return place + 1;
            if (place >= across) yield return place - across;
            if (place + across < across * rows) yield return place + across;
        }

        // A crate opened: the ones it uncovered show their color.
        private void Reveal(int opened)
        {
            for (var place = board ? 0 : opened; place < (board ? crates.Count : opened + 1); place++)
            {
                var crate = FrontCrate(place);
                if (crate == null || !crate.Hidden) continue;
                crate.Hidden = false;
                events.Add(new GameEvent(GameEventType.CrateRevealed, place));
            }
        }

        // When no crate that can come out opens to a tap, nothing ever would: they all wake, unlock and lose their glass.
        private void Unstick()
        {
            if (!board) return;
            for (var place = 0; place < crates.Count; place++)
                if (FrontCrate(place) is Crate open && !Shut(open)) return;
            for (var place = 0; place < crates.Count; place++)
            {
                var crate = FrontCrate(place);
                if (crate == null) continue;
                if (crate.Glass) Break(place);
                if (crate.Sleepy) events.Add(new GameEvent(GameEventType.CrateWoke, place));
                if (crate.Lock > 0) events.Add(new GameEvent(GameEventType.CrateUnlocked, place));
                crate.Sleepy = false;
                crate.Lock = 0;
            }
        }

        private static bool Shut(Crate crate) => crate.Sleepy || crate.Lock > 0 || crate.Glass;

        // The place a portal to a column opens: the crate nearest the funnel that can come out; -1 for none.
        private int PortalEnd(int column)
        {
            for (var place = column; place < crates.Count; place += Across)
                if (FrontCrate(place) != null) return place;
            return -1;
        }
    }
}
