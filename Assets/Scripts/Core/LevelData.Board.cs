using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>What a board must keep on top of the other rules: every crate on it can come out in the end.</summary>
    public sealed partial class LevelData
    {
        /// <summary>The same level with its crates on a board, laid out as <paramref name="crates"/>.</summary>
        internal LevelData OnBoard(IReadOnlyList<IReadOnlyList<CrateSpec>> crates) => new LevelData(Capacity, crates, Baskets, Covered, Doubled,
            Chained, Moving, Rainbow, Locked, Blinking, Shifting, Impatient, Mixed, Linked, Puppy, board: true);

        private void ValidateBoard()
        {
            if (!Board) throw new ArgumentException("Only a board has gaps.");
            if (Crates.Any(col => col.Any(s => s.Piled) && col.First(s => !s.Piled).Wall)) throw new ArgumentException("A pile stands under a crate.");
            if (!Reachable(Crates)) throw new ArgumentException("Every crate on a board joins the front row, side by side.");
        }

        /// <summary>Whether every place of a board, given as columns back to front, joins the front row through others.</summary>
        internal static bool Reachable(IReadOnlyList<IReadOnlyList<CrateSpec>> columns)
        {
            var shown = columns.Select(col => col.Where(s => !s.Piled).Reverse().ToList()).ToList(); // Front first.
            int across = columns.Count, rows = shown.Max(col => col.Count);
            bool Place(int p) => p / across < shown[p % across].Count && !shown[p % across][p / across].Wall;
            var seen = new HashSet<int>(Enumerable.Range(0, Math.Min(across, across * rows)).Where(Place));
            var todo = new Queue<int>(seen);
            while (todo.Count > 0)
                foreach (var next in GameSession.Around(todo.Dequeue(), across, rows))
                    if (Place(next) && seen.Add(next)) todo.Enqueue(next);
            return seen.Count == shown.Sum(col => col.Count(s => !s.Wall));
        }
    }
}
