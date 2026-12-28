using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary>The rules of arrows, wooden crates, sacks and gates. Boards are written back to front, a column at a time.</summary>
    public class PiecesTests
    {
        // Baskets for so many crates of each color, dealt to four columns.
        private static string Baskets(params (string Coat, int Crates)[] loads)
        {
            var all = loads.SelectMany(l => Enumerable.Repeat(l.Coat, l.Crates * Basket.PerCrate)).ToList();
            return string.Join("|", Enumerable.Range(0, 4).Select(c => string.Join(" ", all.Where((_, i) => i % 4 == c))));
        }

        private static GameSession Start(string crates, params (string Coat, int Crates)[] loads) =>
            new GameSession(LevelText.Parse(36, crates, Baskets(loads)), BeltLayout.Default) { AutoSpawn = false, FunnelRoom = 1000 };

        private static void Open(GameSession session, int place) => Assert.That(session.TapCrate(place), Is.EqualTo(TapResult.Opened), $"place {place}");

        [Test]
        public void TheTokensReadAndWriteBack()
        {
            const string crates = "#Rv R|G< x R|G[1 B[1 x R|G[1 B[1 R|B_ Y> Y";
            var level = LevelText.Parse(36, "#Rv R|G< R|G[1 B[1 R|G[1 B[1 R|B_ Y^ Y", Baskets(("R", 5), ("G", 3), ("B", 3), ("Y", 2)));
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo("#Rv R|G< R|G[1 B[1 R|G[1 B[1 R|B_ Y^ Y"));
            Assert.That(level.Crates[0][0].Way, Is.EqualTo(Way.Front));
            Assert.That(level.Crates[4][0].Sack, Is.True);
            Assert.That(level.Crates[2].Select(s => s.Box), Is.EqualTo(new[] { 1, 1, 0 }));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(36, crates, Baskets(("R", 5))), "half a gate");
        }

        [Test]
        public void AnArrowOpensOnlyOnceTheCrateItPointsAtIsGone()
        {
            // Place 3 is behind 0, 4 behind 1; the arrow on 4 points at 3, the one on 2 (in the front row) at 1.
            var session = Start("#G R|B< R|Y<", ("R", 2), ("G", 1), ("B", 1), ("Y", 1));
            Assert.That(session.FrontCrate(2), Is.Null, "in the front row, but its arrow holds it");
            Assert.That(session.TapCrate(2), Is.EqualTo(TapResult.Blocked));
            Open(session, 1);
            Assert.That(session.FrontCrate(2), Is.Not.Null, "the place it points at is empty");
            Assert.That(session.FrontCrate(4), Is.Null, "a place beside it is empty, but not the one it points at");
            Open(session, 0);
            Open(session, 3);
            Open(session, 4);
            Open(session, 2);
        }

        [Test]
        public void AWoodenCrateTakesThreeCratesOpenedBesideItAndThenItsFourFollowTheRule()
        {
            // The wood lies over places 1, 2 (front row) and 5, 6; 0, 3, 4 and 7 stand beside it.
            var session = Start("#R G|R[1 G[1|B[1 Y[1|B Y", ("R", 2), ("G", 2), ("B", 2), ("Y", 2));
            Assert.That(session.BoxPlaces(1), Is.EqualTo(new[] { 1, 2, 5, 6 }));
            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Blocked));
            var left = 3;
            foreach (var place in new[] { 0, 3, 4 })
            {
                session.DrainEvents();
                Assert.That(session.TapCrate(place), Is.EqualTo(TapResult.Opened));
                var hit = session.DrainEvents().Single(e => e.Type == GameEventType.BoxHit);
                Assert.That((hit.Column, hit.Slot, session.BoxLeft(1)), Is.EqualTo((1, --left, left)));
            }
            Assert.That(session.Boxed(1), Is.False);
            Assert.That(new[] { 1, 2, 5, 6 }.Count(p => session.FrontCrate(p) != null), Is.EqualTo(3), "6 has no empty place beside it yet");
            Assert.That(session.FrontCrate(6), Is.Null);
        }

        [Test]
        public void AWoodenCrateWithNoCrateLeftBesideItBursts()
        {
            var session = Start("#R[1 G[1|B[1 Y[1|R G", ("R", 2), ("G", 2), ("B", 1), ("Y", 1));
            Open(session, 2);
            Assert.That(session.BoxLeft(1), Is.EqualTo(2));
            Open(session, 5);
            Assert.That(session.BoxLeft(1), Is.Zero, "two were all there were");
            Assert.That(session.FrontCrate(0), Is.Not.Null);
        }

        [Test]
        public void EveryCatBehindAGateComesOutTwice()
        {
            // The gate stands at 3 and 4: behind it 6 (red) and 7 (green), which only 8 lets out.
            var session = Start("#R x B|G x B|Y Y Y", ("R", 2), ("G", 2), ("B", 2), ("Y", 3));
            Assert.That(session.Gates, Is.EqualTo(new[] { 3, 4 }));
            Open(session, 0);
            Assert.That(session.FrontCrate(6), Is.Null, "a gate is no empty place");
            Open(session, 2);
            Open(session, 5);
            Open(session, 8);
            Assert.That(session.FrontCrate(7)?.Cats, Is.EqualTo(18));
            var before = session.PendingCount;
            Open(session, 7);
            var poured = session.Waiting.Skip(before).ToList();
            Assert.That(poured.Count, Is.EqualTo(18));
            Assert.That(poured.All(cat => cat.Coat == Coat.Green), Is.True);
            Assert.That(poured.Select(cat => cat.Id).Distinct().Count(), Is.EqualTo(18));
        }

        [Test]
        public void ACrateBehindAGateOpensOnlyIfAllItsCatsFit()
        {
            var session = Start("#R x B|G x B|Y Y Y", ("R", 2), ("G", 2), ("B", 2), ("Y", 3));
            foreach (var place in new[] { 0, 2, 5, 8 }) Open(session, place);
            session.FunnelRoom = session.PendingCount + 17;
            Assert.That(session.TapCrate(7), Is.EqualTo(TapResult.FunnelFull));
            session.FunnelRoom++;
            Assert.That(session.TapCrate(7), Is.EqualTo(TapResult.Opened));
        }

        [TestCase("#R> G<|G", "R1G2", Description = "off the board and nothing to free it")]
        [TestCase("#R<", "R1", Description = "off the board")]
        [TestCase("#Rv x|R x", "R4", Description = "at a gate")]
        [TestCase("#G>|G<", "G2", Description = "at each other")]
        [TestCase("#R[1 R[1|R[1 R", "R4", Description = "three under the wood")]

        [TestCase("#R x R|R x R x R|R", "R9", Description = "two gates in a column")]
        public void ABoardThatBreaksTheRulesIsRefused(string crates, string loads)
        {
            var baskets = Baskets(Enumerable.Range(0, loads.Length / 2).Select(i => (loads.Substring(2 * i, 1), loads[2 * i + 1] - '0')).ToArray());

            Assert.Throws<ArgumentException>(() => LevelText.Parse(36, crates, baskets));
        }

        [Test]
        public void PiecesStandOnABoardWithNothingElseOnThem()
        {
            Assert.Throws<ArgumentException>(() => LevelText.Parse(36, "R_|G", Baskets(("R", 1), ("G", 1))), "no board");
            Assert.Throws<ArgumentException>(() => new LevelData(36, new[] { new[] { new CrateSpec(Coat.Red, frozen: true, sack: true) } },
                new[] { new[] { Coat.Red, Coat.Red, Coat.Red } }, board: true));
        }
    }
}
