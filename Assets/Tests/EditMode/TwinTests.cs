using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TwinTests
    {
        private const string Baskets = "R R R|G G G|B B B|Y Y Y Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, "R|G|B&1 Y|Y&1", Baskets);
            Assert.That(level.Crates[2][0].Twin, Is.EqualTo(1));
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo("R|G|B&1 Y|Y&1"));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "R|G|B Y|Y&1", Baskets));
        }

        [Test]
        public void OpeningOneAtTheFrontPullsItsTwinOutFromBehind()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B&1 Y|Y&1", Baskets), BeltLayout.Default) { AutoSpawn = false };
            Assert.That(session.TapCrate(3), Is.EqualTo(TapResult.Opened));
            Assert.That(session.DrainEvents().Where(e => e.Type == GameEventType.CrateOpened).Select(e => e.Column), Is.EqualTo(new[] { 3, 2 }));
            Assert.That(session.CrateColumn(2).Select(c => c.Coat), Is.EqualTo(new[] { Coat.Yellow }));
            Assert.That(session.PendingCount, Is.EqualTo(2 * Crate.CatCount));
            session.AutoSpawn = true;
            for (var t = 0; t < 20000 && session.Status == GameStatus.Playing; t++)
            {
                for (var c = 0; c < session.CrateColumnCount && session.PendingCount == 0; c++) session.TapCrate(c);
                session.Tick();
            }
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void BothTwinsPourIntoTheFunnelAndReachTheBelt()
        {
            var driver = new CatConveyor.Machine.MachineDriver(LevelText.Parse(20, "R|G|B&1 Y|Y&1", Baskets), 7);
            Assert.That(driver.Tap(3), Is.EqualTo(TapResult.Opened));
            Assert.That(driver.Funnel.Balls.Count, Is.EqualTo(2 * Crate.CatCount));
            for (var i = 0; i < 600 && driver.Session.Waiting.Count > 0; i++) driver.Advance(1 / 60f);
            Assert.That(driver.Session.Waiting, Is.Empty);
        }

        [Test]
        public void ATwinNeedsRoomForBothCratesCats()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B&1 Y|Y&1", Baskets), BeltLayout.Default) { AutoSpawn = false, FunnelRoom = 2 * Crate.CatCount };
            session.TapCrate(0);
            Assert.That(session.TapCrate(3), Is.EqualTo(TapResult.FunnelFull));
            Assert.That(session.CrateColumn(2).Count, Is.EqualTo(2));
        }

        [Test]
        public void ALevelOfThePatternHasTwoPairsInSight()
        {
            for (var n = LevelPatterns.FirstTwins; n < LevelPatterns.FirstTwins + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Twins) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var twins = level.Crates.SelectMany((col, c) => col.Select((s, k) => (s, c, front: k == col.Count - 1)).Where(x => x.s.Twin > 0)).ToList();
                Assert.That(twins.Count, Is.EqualTo(2 * DifficultyCurve.PatternTwins), $"level {n}");
                foreach (var pair in twins.GroupBy(x => x.s.Twin))
                {
                    Assert.That(pair.Select(x => x.c).Distinct().Count(), Is.EqualTo(2), $"two columns, level {n}");
                    Assert.That(pair.Any(x => x.front), Is.True, $"one at the front, level {n}");
                    Assert.That(pair.All(x => !x.s.Hidden), Is.True, $"level {n}");
                }
            }
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B&1 Y|Y&1", Baskets), BeltLayout.Default) { AutoSpawn = false };
            var hint = Tutorials.Due(session, LevelPatterns.FirstTwins, Tutorials.All.Where(t => t != Tutorial.TwinCrates).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.TwinCrates));
            Assert.That(hint.Value.Column, Is.EqualTo(3));
            Assert.That(Tutorials.Key(Tutorial.TwinCrates), Is.EqualTo("twin_crates"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.TwinCrates), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.KeyCrate)));
                Assert.That(Texts.TutorialBody(Tutorial.TwinCrates), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.KeyCrate)));
            }
        }
    }
}
