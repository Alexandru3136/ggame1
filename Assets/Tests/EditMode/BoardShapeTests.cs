using System.Collections.Generic;
using System.Linq;
using CatConveyor.Core;
using CatConveyor.Machine;
using NUnit.Framework;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Tests
{
    /// <summary>The walls that follow the board's shape: solid everywhere but at its places.</summary>
    public class BoardShapeTests
    {
        [Test]
        public void TheLevelsWallsKeepOffItsPlacesAndFillItsGaps()
        {
            for (var level = 1; level <= 500; level += level < 20 ? 1 : 10) // The handmade ones and a tenth of the rest, to be quick.
            {
                var session = new GameSession(LevelCatalog.Get(level).Data, BeltLayout.Default);
                int across = session.Across, rows = session.Rows;
                bool IsPlace(int column, int row) => session.IsPlace(row * across + column);
                var blocks = BoardShape.Blocks(across, rows, IsPlace);
                var half = CratePitch(across, rows) / 2;
                for (var row = 0; row < rows; row++)
                for (var column = 0; column < across; column++)
                {
                    var at = CratePoint(column, row, across, rows);
                    if (!IsPlace(column, row)) Assert.That(blocks.Any(b => Inside(b, at)), $"level {level}: the gap at {column}, {row} is open");
                    else
                        foreach (var corner in new[] { new P2(at.X - half, at.Z - half), new P2(at.X + half, at.Z + half), new P2(at.X - half, at.Z + half), new P2(at.X + half, at.Z - half), at })
                            Assert.That(!blocks.Any(b => Inside(b, corner)), $"level {level}: a wall over the place at {column}, {row}");
                }
            }
        }

        [Test]
        public void EveryWallIsAWholeShapeThatCanBeDrawn()
        {
            // A strip too thin for its round corners crossed itself, and was drawn as a big dark triangle over the board.
            for (var level = 1; level <= 500; level += level < 120 ? 1 : 4)
            {
                var data = LevelCatalog.Get(level).Data;
                var session = new GameSession(data, BeltLayout.Default);
                foreach (var block in BoardShape.Blocks(session.Across, session.Rows, (column, row) => session.IsPlace(row * session.Across + column) || session.Gates.Contains(row * session.Across + column)))
                {
                    var top = Outline.Inset(block, .05f); // As ToyMesh.Slab rounds its edge off.
                    var ears = Outline.Triangulate(top);
                    var area = 0f;
                    for (var i = 0; i < ears.Length; i += 3)
                    {
                        var ear = Outline.Area2(new[] { top[ears[i]], top[ears[i + 1]], top[ears[i + 2]] });
                        Assert.That(ear, Is.GreaterThan(-1e-4f), $"level {level}: a wall folds over itself");
                        area += ear;
                    }
                    Assert.That(area, Is.EqualTo(Outline.Area2(top)).Within(.01f), $"level {level}: a wall is drawn wrong");
                    Assert.That(Crosses(top), Is.False, $"level {level}: a wall crosses itself");
                }
            }
        }

        private static bool Crosses(P2[] p)
        {
            float Side(P2 a, P2 b, P2 c) => (b.X - a.X) * (c.Z - a.Z) - (b.Z - a.Z) * (c.X - a.X);
            for (var i = 0; i < p.Length; i++)
            for (var j = i + 2; j < p.Length; j++)
            {
                if (i == 0 && j == p.Length - 1) continue;
                P2 a = p[i], b = p[i + 1], c = p[j], d = p[(j + 1) % p.Length];
                if (Side(a, b, c) * Side(a, b, d) < -1e-9f && Side(c, d, a) * Side(c, d, b) < -1e-9f) return true;
            }
            return false;
        }

        [Test]
        public void TheWallsReachTheMachinesSidesAndBackButNotTheFunnel()
        {
            var block = BoardShape.Blocks(4, 4, (column, row) => true).Single();
            Assert.That(block.Min(p => p.X), Is.LessThan(-HalfWidth));
            Assert.That(block.Max(p => p.X), Is.GreaterThan(HalfWidth));
            Assert.That(block.Min(p => p.Z), Is.LessThan(FunnelBackZ));
            Assert.That(block.Max(p => p.Z), Is.LessThan(FunnelTopZ));
        }

        [Test]
        public void GapsThatOnlyTouchAtACornerStayApart()
        {
            // Two gaps on a slant in the middle of a board: two blocks of their own beside the walls around the board.
            var blocks = BoardShape.Blocks(4, 4, (column, row) => !(column == 1 && row == 1) && !(column == 2 && row == 2));
            Assert.That(blocks.Count, Is.EqualTo(3));
            foreach (var block in blocks) Assert.That(Outline.Area2(block), Is.GreaterThan(0));
        }

        [Test]
        public void RoundCornersStayInsideTheOutline()
        {
            var square = new[] { new P2(0, 0), new P2(1, 0), new P2(1, 1), new P2(0, 1) };
            var round = Outline.Rounded(square, .2f);
            Assert.That(round.All(p => p.X >= 0 && p.X <= 1 && p.Z >= 0 && p.Z <= 1));
            Assert.That(round.Any(p => p.X < .01f && p.Z < .01f), Is.False);
            Assert.That(Outline.Rounded(square, .2f, 4, 0).Length, Is.EqualTo(8)); // One corner of five points, three left alone.
        }

        private static bool Inside(IReadOnlyList<P2> shape, P2 p)
        {
            var inside = false;
            for (int i = 0, j = shape.Count - 1; i < shape.Count; j = i++)
                if (shape[i].Z > p.Z != shape[j].Z > p.Z && p.X < (shape[j].X - shape[i].X) * (p.Z - shape[i].Z) / (shape[j].Z - shape[i].Z) + shape[i].X) inside = !inside;
            return inside;
        }
    }
}
