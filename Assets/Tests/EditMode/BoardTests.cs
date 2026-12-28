using System;
using System.Collections.Generic;
using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary>The board: crates stand still, and one opens in the front row or from an empty place next to it.</summary>
    public class BoardTests
    {
        // Three columns, back to front. Places: 0 1 2 are the front row, 3 4 5 the one behind.
        private static GameSession Board(string crates, string baskets = "R R|R R|R R|G G G G G G")
        {
            var coats = crates.Trim('#').Split('|', ' ').Where(t => t != "." && t != "").SelectMany(t => Enumerable.Repeat(t[0].ToString(), 3)).ToList();
            var columns = Enumerable.Range(0, 4).Select(c => string.Join(" ", coats.Where((_, i) => i % 4 == c)));
            return new GameSession(LevelText.Parse(36, crates, string.Join("|", columns)), BeltLayout.Default) { AutoSpawn = false };
        }

        private static List<int> Open(GameSession s) => Enumerable.Range(0, s.CrateColumnCount).Where(p => s.FrontCrate(p) != null).ToList();

        [Test]
        public void OnlyTheFrontRowOpensAtFirst()
        {
            var session = Board("#R G|B Y|P R");
            Assert.That(Open(session), Is.EqualTo(new[] { 0, 1, 2 }));
            Assert.That(session.TapCrate(4), Is.EqualTo(TapResult.Blocked));
            Assert.That(session.CrateAt(4).Coat, Is.EqualTo(Coat.Blue));
        }

        [Test]
        public void AnEmptyPlaceOpensTheCratesOnEverySideAndNothingMoves()
        {
            var session = Board("#R G|B Y|P R");
            session.TapCrate(1);
            Assert.That(session.CrateAt(1), Is.Null, "the place stays empty");
            Assert.That(Open(session), Is.EqualTo(new[] { 0, 2, 4 }), "the crate behind it opens where it stands");
            session.TapCrate(4);
            Assert.That(Open(session), Is.EqualTo(new[] { 0, 2, 3, 5 }), "and then the ones beside that one, behind crates still there");
            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Empty));
        }

        [Test]
        public void AGapInTheBoardLetsNothingOut()
        {
            var session = Board("#R G|B .|P R");
            Assert.That(Open(session), Is.EqualTo(new[] { 0, 2 }), "the crate behind the gap is shut in");
            Assert.That(session.IsPlace(1), Is.False);
            session.TapCrate(0);
            Assert.That(session.FrontCrate(4), Is.Null);
            session.TapCrate(3);
            Assert.That(session.FrontCrate(4).Coat, Is.EqualTo(Coat.Blue));
        }

        [Test]
        public void AHiddenCrateShowsItsColorWhenItCanComeOut()
        {
            var session = Board("#R G|B? Y|P R");
            Assert.That(session.CrateAt(4).Hidden, Is.True);
            session.TapCrate(1);
            Assert.That(session.CrateAt(4).Hidden, Is.False);
            Assert.That(session.DrainEvents().Any(e => e.Type == GameEventType.CrateRevealed && e.Column == 4), Is.True);
        }

        [Test]
        public void APileFillsItsOwnPlaceUntilItIsUsedUp()
        {
            var session = Board("#R+ G+ B|Y|P");
            Assert.That(session.PileCount(0), Is.EqualTo(2));
            foreach (var coat in new[] { Coat.Blue, Coat.Green, Coat.Red })
            {
                Assert.That(session.FrontCrate(0).Coat, Is.EqualTo(coat));
                Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            }
            Assert.That(session.CrateAt(0), Is.Null);
        }

        [Test]
        public void ASleepyCrateWakesWhenAnyNeighborOpensAndNeverStaysStuck()
        {
            var session = Board("#R G*|B Y|P R");
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Sleeping));
            session.TapCrate(1);
            Assert.That(session.CrateAt(0).Sleepy, Is.False);

            var alone = Board("#R*|.|G");
            alone.TapCrate(2);
            Assert.That(alone.TapCrate(0), Is.EqualTo(TapResult.Opened), "nothing else is left to wake it");
        }

        [Test]
        public void APortalOpensTheCrateNearestTheFunnelInItsColumn()
        {
            var session = Board("#R G|B Y|P R>1");
            Assert.That(session.PortalAt(2), Is.Zero);
            session.TapCrate(0);
            Assert.That(session.PortalAt(2), Is.EqualTo(3), "the front one is gone: the one behind it");
            session.TapCrate(2);
            Assert.That(session.CrateAt(3), Is.Null);
        }

        [Test]
        public void TheTextReadsAndWritesBack()
        {
            var level = LevelText.Parse(36, "#R G|B .|P? R", "R R|R R|R R|G G G B B B P P P");
            Assert.That(level.Board, Is.True);
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo("#R G|B .|P? R"));
        }

        [Test]
        public void ABoardWithCratesThatNeverComeOutIsRefused() =>
            Assert.That(() => LevelText.Parse(36, "#R .|G|G .", "R R|R G|G G|G G G"), Throws.TypeOf<ArgumentException>());

        [Test]
        public void EveryCatalogLevelIsABoardWhoseCratesAllComeOut()
        {
            foreach (var n in Enumerable.Range(1, 60))
            {
                var level = TestLevels.Catalog(n);
                Assert.That(level.Board, Is.True, $"level {n}");
                var session = new GameSession(level, BeltLayout.Default) { AutoSpawn = false, FunnelRoom = 1000 };
                for (var tap = 0; tap < 200 && Open(session).Count > 0; tap++)
                    session.TapCrate(Open(session).OrderBy(p => session.FrontCrate(p).Sleepy || session.FrontCrate(p).Lock > 0).First());
                Assert.That(Enumerable.Range(0, session.CrateColumnCount).All(p => session.CrateAt(p) == null), Is.True, $"level {n}");
            }
        }

        [Test]
        public void TheBoardStandsOverTheFunnelInSquarePlaces()
        {
            var front = MachineGeometry.CratePoint(0, 0, 6, 6);
            var next = MachineGeometry.CratePoint(1, 0, 6, 6);
            var behind = MachineGeometry.CratePoint(0, 1, 6, 6);
            Assert.That(Math.Abs(next.X - front.X), Is.EqualTo(front.Z - behind.Z).Within(1e-4f));
            Assert.That(front.Z, Is.LessThan(MachineGeometry.BoardEdgeZ));
            Assert.That(MachineGeometry.CratePoint(0, 5, 6, 6).Z - .5f, Is.GreaterThan(MachineGeometry.FunnelBackZ));
            Assert.That(MachineGeometry.CratePoint(1, 0, 3, 6).X, Is.Zero.Within(1e-4f), "a narrow board stands in the middle");
        }

        [Test]
        public void TheFewerPlacesTheBiggerTheCratesAndAllFit()
        {
            Assert.That(MachineGeometry.CratePitch(6, 6), Is.EqualTo(1).Within(1e-4f));
            Assert.That(MachineGeometry.CratePitch(6, 5), Is.GreaterThan(1.15f));
            for (var across = 1; across <= 6; across++)
            for (var rows = 1; rows <= 6; rows++)
            {
                var half = MachineGeometry.CratePitch(across, rows) / 2;
                var side = MachineGeometry.CratePoint(across - 1, 0, across, rows);
                Assert.That(Math.Abs(side.X) + half, Is.LessThan(MachineGeometry.HalfWidth), $"{across} x {rows}");
                Assert.That(side.Z + half, Is.LessThanOrEqualTo(MachineGeometry.BoardEdgeZ + 1e-4f), $"{across} x {rows}");
                Assert.That(MachineGeometry.CratePoint(0, rows - 1, across, rows).Z - half, Is.GreaterThan(MachineGeometry.FunnelBackZ), $"{across} x {rows}");
            }
        }
    }
}
