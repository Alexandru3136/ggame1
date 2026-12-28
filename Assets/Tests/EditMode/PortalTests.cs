using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class PortalTests
    {
        private const string Baskets = "R R R|G G G|B B B|Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        private static GameSession Session(string crates) =>
            new GameSession(LevelText.Parse(20, crates, Baskets), BeltLayout.Default) { AutoSpawn = false };

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, "R>3|G|B|Y", Baskets);
            Assert.That(level.Crates[0][0].Portal, Is.EqualTo(3));
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo("R>3|G|B|Y"));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "R>1|G|B|Y", Baskets), "a portal to its own column");
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "R>5|G|B|Y", Baskets), "a portal to no column");
        }

        [Test]
        public void OpeningItOpensTheFrontCrateItPointsTo()
        {
            var session = Session("R>3|G|B|Y");
            Assert.That(session.PortalAt(0), Is.EqualTo(2));
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.CrateColumn(2), Is.Empty);
            Assert.That(session.CrateColumn(1).Count, Is.EqualTo(1));
            Assert.That(session.Waiting.Count, Is.EqualTo(2 * Crate.CatCount));
        }

        [Test]
        public void ItOpensACrateWhateverHoldsItShut()
        {
            var session = Session("R>2|G*|B|Y");
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.CrateColumn(1), Is.Empty, "a sleepy crate opens through the portal");
        }

        [Test]
        public void ItNeedsRoomForBothCratesCats()
        {
            var session = Session("R>3|G|B|Y");
            session.FunnelRoom = 2 * Crate.CatCount;
            session.TapCrate(3);
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.FunnelFull));
        }

        [Test]
        public void ThePortalPoursBothCratesInTheMachine()
        {
            var driver = new CatConveyor.Machine.MachineDriver(LevelText.Parse(20, "R|G|B>1|Y", Baskets), 7);
            Assert.That(driver.Tap(2), Is.EqualTo(TapResult.Opened));
            Assert.That(driver.Funnel.Balls.Count, Is.EqualTo(2 * Crate.CatCount));
            for (var i = 0; i < 600 && driver.Session.Waiting.Count > 0; i++) driver.Advance(1 / 60f);
            Assert.That(driver.Session.Waiting, Is.Empty);
        }

        [Test]
        public void GeneratedLevelsPutItInSight()
        {
            var seen = 0;
            for (var n = LevelPatterns.FirstPortals; n < LevelPatterns.FirstPortals + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Portals) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var spots = level.Crates.Select(TestLevels.Shown).SelectMany((col, c) => col.Select((s, k) => (s, k, c, col.Count)).Where(x => x.s.Portal > 0)).ToList();
                Assert.That(spots.Count, Is.EqualTo(DifficultyCurve.PatternPortals), $"level {n}");
                Assert.That(spots.All(x => x.k >= x.Count - 2 && x.s.Portal != x.c + 1), Is.True, $"level {n}");
                seen++;
            }
            Assert.That(seen, Is.GreaterThan(0));
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = Session("R|G>4|B|Y");
            var hint = Tutorials.Due(session, LevelPatterns.FirstPortals, Tutorials.All.Where(t => t != Tutorial.PortalCrate).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.PortalCrate));
            Assert.That(hint.Value.Column, Is.EqualTo(1));
            Assert.That(Tutorials.Key(Tutorial.PortalCrate), Is.EqualTo("portal_crate"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.PortalCrate), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.TwinCrates)));
                Assert.That(Texts.TutorialBody(Tutorial.PortalCrate), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.TwinCrates)));
            }
        }
    }
}
