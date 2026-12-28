using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// The shapes of the generated boards: how many columns, how deep each one is, and the gaps between the crates. Two
    /// levels with the same crates play differently, for a crate opens from any empty place next to it.
    /// </summary>
    public static class LevelBoards
    {
        private const int Outlines = 6, Gaps = 5;
        /// <summary>The crates in the front row that stay there whatever the gaps: a player always has a choice.</summary>
        public const int LeastFront = 3;

        /// <summary>The columns a board of that many crates in sight has: small levels are small boards.</summary>
        public static int Across(int shown) => shown <= 6 ? 3 : shown <= 11 ? 4 : shown <= 19 ? 5 : LevelGenerator.CrateColumns;

        /// <summary>The rows a board of that many crates in sight has at most: the fewer rows, the bigger the crates are drawn.</summary>
        public static int Deepest(int shown) => shown <= 16 ? 4 : shown <= 26 ? 5 : LevelGenerator.MaxDepth;

        /// <summary>Deals the crates to columns of an outline drawn at random (even, a hill, a valley, a slope either way or steps), back to front.</summary>
        public static List<List<Coat>> Deal(List<Coat> crateCoats, int[] piled, Rng rng)
        {
            var across = piled.Length;
            var depths = Depths(crateCoats.Count - piled.Sum(), across, rng.Next(Outlines), rng);
            var dealt = new List<List<Coat>>();
            var next = 0;
            for (var c = 0; c < across; c++)
            {
                dealt.Add(crateCoats.GetRange(next, piled[c] + depths[c]));
                next += piled[c] + depths[c];
            }
            return dealt;
        }

        private static int[] Depths(int shown, int across, int outline, Rng rng)
        {
            double Weight(int c)
            {
                var side = across == 1 ? 0 : 2.0 * c / (across - 1) - 1; // -1 on the left to 1 on the right.
                switch (outline)
                {
                    case 1: return 1.45 - .9 * Math.Abs(side);
                    case 2: return .55 + .9 * Math.Abs(side);
                    case 3: return 1 + .45 * side;
                    case 4: return 1 - .45 * side;
                    case 5: return c % 2 == 0 ? 1.3 : .7;
                    default: return 1;
                }
            }
            if (shown < across || shown > across * LevelGenerator.MaxDepth) throw new ArgumentException("The crates do not fit the board.");
            var depths = Enumerable.Repeat(1, across).ToArray();
            for (var left = shown - across; left > 0; left--)
            {
                var room = Enumerable.Range(0, across).Where(c => depths[c] < Deepest(shown)).ToList();
                var most = room.Max(c => Weight(c) / depths[c]);
                var best = room.Where(c => Weight(c) / depths[c] > most - 1e-9).ToList();
                depths[best[rng.Next(best.Count)]]++;
            }
            return depths;
        }

        /// <summary>
        /// Opens gaps in a board: under the outer columns, under the middle ones, under one column, or a hole behind the front
        /// row; or none. Only plain and hidden crates move back from the front row, for the other signs belong there, and
        /// every crate still joins the front row.
        /// </summary>
        public static IReadOnlyList<IReadOnlyList<CrateSpec>> Gap(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, Rng rng)
        {
            int across = crates.Count, deepest = Deepest(crates.Sum(col => col.Count(s => !s.Piled))), kind = rng.Next(Gaps), one = rng.Next(across), row = 1 + rng.Next(2);
            if (kind == 0) return crates;
            bool Under(int c) => kind == 1 ? c == 0 || c == across - 1 : kind == 2 ? c == (across - 1) / 2 || c == across / 2 : c == one;
            var gapped = crates.Select((col, c) =>
            {
                var at = kind == 4 ? row : 0;
                var shown = col.Count(s => !s.Piled);
                if (!Under(c) || shown + 1 > deepest || shown <= at || kind != 4 && !Movable(crates, c)) return col;
                var open = col.ToList();
                open.Insert(col.Count - at, new CrateSpec(default, wall: true));
                return open;
            }).ToList();
            var front = gapped.Count(col => col.Count > 0 && !col[col.Count - 1].Wall);
            return front >= Math.Min(LeastFront, across) && LevelData.Reachable(gapped) ? gapped : crates;
        }

        private static bool Movable(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int c) =>
            crates[c].Count > 0 && (LevelMarks.Plain(crates[c][crates[c].Count - 1]) || crates[c][crates[c].Count - 1].Hidden)
            && (c == 0 || crates[c - 1].Count == 0 || !crates[c - 1][crates[c - 1].Count - 1].Tied);
    }
}
