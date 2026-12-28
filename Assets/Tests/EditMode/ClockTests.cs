using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class ClockTests
    {
        private const string Baskets = "R R R|G G G|B B B|Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        private static GameSession Session(string crates) => new GameSession(LevelText.Parse(20, crates, Baskets), BeltLayout.Default);

        // Lets the funnel empty before the next tap.
        private static TapResult Tap(GameSession session, int column)
        {
            for (var t = 0; t < 500 && session.PendingCount > 0; t++) session.Tick();
            return session.TapCrate(column);
        }

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, "R^4|G|B|Y", Baskets);
            Assert.That(level.Crates[0][0].Clock, Is.EqualTo(4));
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo("R^4|G|B|Y"));
            Assert.Throws<FormatException>(() => LevelText.Parse(20, "R^0|G|B|Y", Baskets));
        }

        [Test]
        public void ItCountsDownAndOpensItselfAtZero()
        {
            var session = Session("R^2|G|B|Y");
            Tap(session, 1);
            Assert.That(session.FrontCrate(0).Clock, Is.EqualTo(1));
            Assert.That(session.DrainEvents().Any(e => e.Type == GameEventType.ClockChanged && e.Column == 0), Is.True);
            Assert.That(session.Rang, Is.Empty);
            Tap(session, 2);
            Assert.That(session.CrateColumn(0), Is.Empty);
            Assert.That(session.Rang, Is.EqualTo(new[] { 0 }));
        }

        [Test]
        public void WithTheFunnelFullItWaitsForALaterTap()
        {
            var session = Session("R^2|G|B|Y");
            session.AutoSpawn = false;
            session.FunnelRoom = 2 * Crate.CatCount;
            session.TapCrate(1);
            session.TapCrate(2);
            Assert.That(session.FrontCrate(0).Clock, Is.Zero);
            Assert.That(session.PendingCount, Is.EqualTo(session.FunnelRoom), "no room for its cats");
            session.AutoSpawn = true;
            Assert.That(Tap(session, 3), Is.EqualTo(TapResult.Opened));
            Assert.That(session.CrateColumn(0), Is.Empty);
        }

        [Test]
        public void ATapOpensItBeforeItsTime()
        {
            var session = Session("R^4|G|B|Y");
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.Rang, Is.Empty);
        }

        [Test]
        public void ACrateThatRangPoursInTheMachine()
        {
            var driver = new CatConveyor.Machine.MachineDriver(LevelText.Parse(20, "R^1|G|B|Y", Baskets), 7);
            Assert.That(driver.Tap(1), Is.EqualTo(TapResult.Opened));
            Assert.That(driver.Funnel.Balls.Count, Is.EqualTo(2 * Crate.CatCount));
            for (var i = 0; i < 600 && driver.Session.Waiting.Count > 0; i++) driver.Advance(1 / 60f);
            Assert.That(driver.Session.Waiting, Is.Empty);
        }

        [Test]
        public void GeneratedLevelsPutItInSight()
        {
            var seen = 0;
            for (var n = LevelPatterns.FirstClocks; n < LevelPatterns.FirstClocks + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Clocks) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var spots = level.Crates.Select(TestLevels.Shown).SelectMany(col => col.Select((s, k) => (s, k, col.Count)).Where(x => x.s.Clock > 0)).ToList();
                Assert.That(spots.Count, Is.EqualTo(DifficultyCurve.PatternClocks), $"level {n}");
                Assert.That(spots.All(x => x.k >= x.Count - 2 && x.s.Clock >= 3 && x.s.Clock <= 5), Is.True, $"level {n}");
                seen++;
            }
            Assert.That(seen, Is.GreaterThan(0));
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var hint = Tutorials.Due(Session("R|G^3|B|Y"), LevelPatterns.FirstClocks, Tutorials.All.Where(t => t != Tutorial.ClockCrate).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.ClockCrate));
            Assert.That(hint.Value.Column, Is.EqualTo(1));
            Assert.That(Tutorials.Key(Tutorial.ClockCrate), Is.EqualTo("clock_crate"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.ClockCrate), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.FuseCrate)));
                Assert.That(Texts.TutorialBody(Tutorial.ClockCrate), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.FuseCrate)));
            }
        }
    }
}
