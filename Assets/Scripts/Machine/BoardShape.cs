using System;
using System.Collections.Generic;
using System.Linq;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Machine
{
    /// <summary>
    /// The solid blocks that fill the back of the machine around a level's board, so its walls follow the shape of the
    /// places: everything between the machine's sides that is not a place, the gaps in the board too.
    /// </summary>
    public static class BoardShape
    {
        /// <summary>The play between a place and the block beside it, and how round the blocks' corners are, on a board of pitch 1.</summary>
        public const float Play = .06f, Corner = .2f;
        // A strip between the board and the machine's side or back that shows less than this is no wall of its own: it goes on
        // as the place beside it, so a board as wide as the machine has plain floor along the rim, not a sliver.
        private const float Least = .3f;
        // How far the blocks run on under the rim.
        private const float Under = .15f;

        /// <summary>The blocks' outlines, counter-clockwise, for a board whose places <paramref name="isPlace"/> tells by column and row.</summary>
        public static List<P2[]> Blocks(int across, int rows, Func<int, int, bool> isPlace)
        {
            var pitch = CratePitch(across, rows);
            float left = -across * pitch / 2, front = CratePoint(0, 0, across, rows).Z + pitch / 2;
            // Lines of a grid with a margin at each side and at the back: the places' cells and the blocks' share it.
            var xs = Enumerable.Range(0, across + 3).Select(i => i == 0 ? -HalfWidth - Under : i == across + 2 ? HalfWidth + Under : left + (i - 1) * pitch).ToArray();
            var zs = Enumerable.Range(0, rows + 2).Select(j => j == 0 ? front + 2 * Play * pitch : j == rows + 1 ? FunnelBackZ - Under : front - j * pitch).ToArray();
            bool thinSides = HalfWidth + left < Least, thinBack = front - rows * pitch - FunnelBackZ < Least;
            bool Solid(int i, int j)
            {
                if (i < 0 || j < 0 || i > across + 1 || j > rows) return false;
                if (thinSides) i = Math.Max(1, Math.Min(across, i));
                if (thinBack) j = Math.Min(rows - 1, j);
                return i == 0 || i == across + 1 || j == rows || !isPlace(Side > 0 ? i - 1 : across - i, j);
            }
            return Loops(across + 2, rows + 1, Solid)
                .Select(loop => Outline.CounterClockwise(loop.Select(v => new P2(xs[v.I], zs[v.J])).ToList()))
                .Select(points => Outline.Rounded(Outline.Inset(points, Play * pitch), Corner * pitch)).ToList();
        }

        // The borders of the solid cells, as the grid points where they turn. Cells that only touch at a corner stay apart.
        private static IEnumerable<List<(int I, int J)>> Loops(int width, int depth, Func<int, int, bool> solid)
        {
            var next = new Dictionary<(int, int), List<(int I, int J)>>();
            void Edge((int, int) from, (int, int) to)
            {
                if (!next.TryGetValue(from, out var ends)) next[from] = ends = new List<(int, int)>();
                ends.Add(to);
            }
            for (var i = 0; i < width; i++)
            for (var j = 0; j < depth; j++)
            {
                if (!solid(i, j)) continue;
                if (!solid(i, j - 1)) Edge((i, j), (i + 1, j));
                if (!solid(i + 1, j)) Edge((i + 1, j), (i + 1, j + 1));
                if (!solid(i, j + 1)) Edge((i + 1, j + 1), (i, j + 1));
                if (!solid(i - 1, j)) Edge((i, j + 1), (i, j));
            }
            while (next.Count > 0)
            {
                var start = next.First(p => p.Value.Count == 1).Key; // A point only one cell turns at, so coming back to it ends the loop.
                var loop = new List<(int I, int J)>();
                (int I, int J) at = start, way = (0, 0);
                do
                {
                    var ends = next[at];
                    var turn = (-way.J, way.I); // To the left, round the same cell, where there is a choice.
                    var here = at;
                    var k = Math.Max(0, ends.FindIndex(e => (e.I - here.I, e.J - here.J) == turn));
                    var to = ends[k];
                    ends.RemoveAt(k);
                    if (ends.Count == 0) next.Remove(at);
                    var step = (to.I - at.I, to.J - at.J);
                    if (step != way) loop.Add(at);
                    way = step;
                    at = to;
                }
                while (at != start);
                if (loop.Count > 4 && Straight(loop[loop.Count - 1], loop[0], loop[1])) loop.RemoveAt(0);
                yield return loop;
            }
        }

        private static bool Straight((int I, int J) a, (int I, int J) b, (int I, int J) c) => (a.I == b.I && b.I == c.I) || (a.J == b.J && b.J == c.J);
    }
}
