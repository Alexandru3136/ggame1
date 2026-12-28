using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class FrozenTests
    {
        private const string Baskets = "R R R B B B|G G G R R R|Y Y Y G G G|B B B Y Y Y";
        private const string Crates = "R B#|G|Y# R|B G Y";

        private static GameSession Start(string crates = Crates) =>
            new GameSession(LevelText.Parse(20, crates, Baskets), BeltLayout.Default) { AutoSpawn = false };

        [Test]
        public void TheFirstTapCracksTheIceAndTheNextOpensTheCrate()
        {
            var session = Start();
            Assert.That(session.FrontCrate(0).Frozen, Is.True);
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Cracked));
            Assert.That(session.PendingCount, Is.Zero, "nothing opens yet");
            Assert.That(session.DrainEvents().Select(e => (e.Type, e.Column)), Is.EqualTo(new[] { (GameEventType.CrateThawed, 0) }));
            Assert.That(session.FrontCrate(0).Frozen, Is.False);
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.PendingCount, Is.EqualTo(Crate.CatCount));
        }

        [Test]
        public void TheIceCracksEvenWithTheFunnelFull()
        {
            var session = Start();
            session.FunnelRoom = 2 * Crate.CatCount;
            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Opened));
            Assert.That(session.TapCrate(3), Is.EqualTo(TapResult.Opened));
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Cracked), "cracked ahead while the funnel is full");
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.FunnelFull));
        }

        [Test]
        public void ACrateBehindStaysFrozenWhenItComesToTheFront()
        {
            var session = Start();
            Assert.That(session.TapCrate(2), Is.EqualTo(TapResult.Opened));
            Assert.That(session.FrontCrate(2).Frozen, Is.True, "the ice was on the crate behind");
            Assert.That(session.TapCrate(2), Is.EqualTo(TapResult.Cracked));
        }

        [Test]
        public void TheIceIsWrittenWithAHash()
        {
            Assert.That(LevelText.FormatCrates(LevelText.Parse(20, Crates, Baskets)), Is.EqualTo(Crates));
            Assert.That(() => new LevelData(20, new[] { new[] { new CrateSpec(Coat.Red, sleepy: true, frozen: true) } },
                new[] { new[] { Coat.Red, Coat.Red, Coat.Red } }), Throws.ArgumentException, "ice on nothing else");
            Assert.That(() => LevelText.Parse(20, "R B#~|G|Y R|B G Y", Baskets), Throws.Exception);
        }

        [Test]
        public void TheBotAndTheFunnelWinALevelWithIce()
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
        public void GeneratedIceSitsOnlyOnPlainVisibleCrates()
        {
            for (var level = 21; level <= 400; level++)
            {
                var p = DifficultyCurve.For(level);
                var specs = LevelGenerator.Generate(p, Rng.Seed(level, 0)).Crates.SelectMany(col => col).ToList(); // LevelData checks the placement.
                var frozen = specs.Count(s => s.Frozen);
                Assert.That(frozen > 0, Is.EqualTo(p.Pattern == LevelPattern.Frozen), $"level {level}");
                Assert.That(p.Frozen > 0, Is.EqualTo(p.Pattern == LevelPattern.Frozen), $"level {level}");
            }
        }
    }
}
