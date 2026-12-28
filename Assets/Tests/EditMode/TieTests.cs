using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TieTests
    {
        private const string Baskets = "R R R B B B|G G G R R R|Y Y Y G G G|B B B Y Y Y";
        private const string Crates = "R B~|G|Y R|B G Y";

        [Test]
        public void ATapOnEitherTiedCrateOpensBoth()
        {
            foreach (var tapped in new[] { 0, 1 })
            {
                var session = new GameSession(LevelText.Parse(20, Crates, Baskets), BeltLayout.Default) { AutoSpawn = false };
                Assert.That(session.TiedColumn(0), Is.EqualTo(1));
                Assert.That(session.TiedColumn(1), Is.EqualTo(0));
                Assert.That(session.TiedColumn(2), Is.EqualTo(-1));

                Assert.That(session.TapCrate(tapped), Is.EqualTo(TapResult.Opened));
                Assert.That(session.PendingCount, Is.EqualTo(2 * Crate.CatCount));
                Assert.That(session.DrainEvents().Where(e => e.Type == GameEventType.CrateOpened).Select(e => e.Column),
                    Is.EquivalentTo(new[] { 0, 1 }));
                Assert.That(session.FrontCrate(0).Coat, Is.EqualTo(Coat.Red), "the crate behind comes to the front");
                Assert.That(session.FrontCrate(0).Tie, Is.Null, "untied once opened");
                Assert.That(session.TiedColumn(0), Is.EqualTo(-1));
            }
        }

        [Test]
        public void TiedCratesWaitForAnEmptyFunnel()
        {
            var session = new GameSession(LevelText.Parse(20, Crates, Baskets), BeltLayout.Default) { AutoSpawn = false, FunnelRoom = 2 * Crate.CatCount };
            Assert.That(session.TapCrate(2), Is.EqualTo(TapResult.Opened));
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.FunnelFull), "18 cats need the whole funnel");
            Assert.That(session.FrontCrate(1).Tie, Is.Not.Null, "still tied");
        }

        [Test]
        public void EachTiedCrateCountsForAPadlock()
        {
            var session = new GameSession(LevelText.Parse(20, "R B~|G|Y2|B R G Y", Baskets), BeltLayout.Default) { AutoSpawn = false };
            session.TapCrate(0);
            Assert.That(session.FrontCrate(2).Lock, Is.EqualTo(0));
        }

        [Test]
        public void TheTieIsWrittenWithATilde()
        {
            Assert.That(LevelText.FormatCrates(LevelText.Parse(20, Crates, Baskets)), Is.EqualTo(Crates));
            foreach (var bad in new[] { "R~ B|G|Y R|B G Y", "R B|G|Y R|B G Y~", "R B~|G~|Y R|B G Y", "R B~|G*|Y R|B G Y", "R B~|G2|Y R|B G Y" })
                Assert.That(() => LevelText.Parse(20, bad, Baskets), Throws.ArgumentException, bad);
        }

        [Test]
        public void TheBotAndTheFunnelWinALevelWithTies()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That(LevelBot.Play(level, BeltLayout.Default, 1, 0).Won, Is.True);
            var driver = new MachineDriver(level, 1);
            for (var i = 0; i < 20000 && driver.Session.Status == GameStatus.Playing; i++)
            {
                if (driver.Session.PendingCount == 0)
                    for (var c = 0; c < driver.Session.CrateColumnCount; c++)
                        if (driver.Tap(c) == TapResult.Opened) break;
                driver.Advance(1 / 60f);
            }
            Assert.That(driver.Session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void GeneratedTiesJoinPlainNeighbors()
        {
            for (var level = 21; level <= 400; level++)
            {
                var p = DifficultyCurve.For(level);
                var cols = LevelGenerator.Generate(p, Rng.Seed(level, 0)).Crates; // LevelData checks the placement.
                var ties = cols.Count(col => col.Count > 0 && col[col.Count - 1].Tied);
                Assert.That(ties, Is.EqualTo(p.Ties), $"level {level}");
                Assert.That(p.Ties > 0, Is.EqualTo(p.Pattern == LevelPattern.Ties), $"level {level}");
            }
        }
    }
}
