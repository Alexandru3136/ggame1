using System;
using System.Collections.Generic;
using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary>The pieces of the board in the levels, in the machine and on their cards.</summary>
    public class PieceLevelsTests
    {
        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [TestCase(LevelPatterns.FirstArrows)]
        [TestCase(LevelPatterns.FirstBoxes)]
        [TestCase(LevelPatterns.FirstBoxes + 77, Description = "two wooden crates")]
        [TestCase(LevelPatterns.FirstSacks)]
        [TestCase(LevelPatterns.FirstGates)]
        [TestCase(LevelPatterns.FirstPieces)]
        [TestCase(LevelPatterns.FirstPieces + 20)]
        public void ALevelHasThePiecesItAsksForAndEveryCrateComesOut(int level)
        {
            var p = DifficultyCurve.For(level);
            Assert.That(p.HasPieces, Is.True);
            for (ulong seed = 1; seed <= 40; seed++)
            {
                var data = LevelGenerator.Generate(p, seed);
                var all = data.Crates.SelectMany(col => col).ToList();
                Assert.That((all.Count(s => s.Way != Way.None), all.Count(s => s.Box > 0), all.Count(s => s.Sack), all.Count(s => s.Gate)),
                    Is.EqualTo((p.Arrows, 4 * p.Boxes, p.Sacks, 2 * p.Gates)), $"seed {seed}");
                var session = new GameSession(data, BeltLayout.Default) { AutoSpawn = false, FunnelRoom = 10000 };
                List<int> Open() => Enumerable.Range(0, session.CrateColumnCount).Where(c => session.FrontCrate(c) != null).ToList();
                Assert.That(Open().Count, Is.GreaterThanOrEqualTo(LevelBoards.LeastFront), $"seed {seed}: a choice at the start");
                var rng = new Rng(seed);
                while (Open().Count > 0) Assert.That(session.TapCrate(Open()[rng.Next(Open().Count)]), Is.EqualTo(TapResult.Opened));
                Assert.That(Enumerable.Range(0, session.CrateColumnCount).All(c => session.CrateAt(c) == null), Is.True, $"seed {seed}: whatever the order");
                Assert.That(session.PendingCount, Is.EqualTo(p.Crates * Crate.CatCount), $"seed {seed}: behind a gate twice");
            }
        }

        [Test]
        public void ABallSplitsAtTheGateAndNotBefore()
        {
            // The gate stands on places 3 and 4, a green crate behind it on 7.
            var level = LevelText.Parse(36, "#R x B|G x B|Y Y Y", "R R R R R R|G G G G G G|B B B B B B|Y Y Y Y Y Y Y Y Y");
            var driver = new MachineDriver(level, 3);
            driver.Session.FunnelRoom = 1000;
            foreach (var place in new[] { 2, 5, 8 }) driver.Tap(place);
            for (var i = 0; i < 60 * 30 && driver.Funnel.Balls.Count > 0; i++) driver.Advance(1 / 60f);
            Assert.That(driver.Tap(7), Is.EqualTo(TapResult.Opened));
            Assert.That(driver.Funnel.Balls.Count, Is.EqualTo(Crate.CatCount));
            var gate = MachineDriver.PlacePoint(driver.Session, 4).Z;
            var most = 0;
            for (var i = 0; i < 90; i++)
            {
                driver.Advance(1 / 60f);
                if (driver.Funnel.Balls.All(b => b.Z < gate)) Assert.That(driver.Funnel.Balls.Count, Is.EqualTo(Crate.CatCount), "none went through yet");
                most = Math.Max(most, driver.Funnel.Balls.Count);
            }
            Assert.That(driver.Funnel.Splits, Is.EqualTo(Crate.CatCount));
            Assert.That(most, Is.GreaterThan(Crate.CatCount));
        }

        [TestCase(LevelPatterns.FirstGates)]
        [TestCase(LevelPatterns.FirstPieces)]
        public void TheFunnelPlaysThemToTheEnd(int level)
        {
            for (var seed = 1; seed <= 4; seed++)
            {
                GameSession session = null;
                var status = FunnelPlayer.Play(TestLevels.Catalog(level), seed, d => session = d.Session);
                Assert.That(status == GameStatus.Won || session.Belt.Count >= session.Capacity, Is.True, $"seed {seed}: won, or lost with the belt full, never stuck");
            }
        }

        [TestCase(Tutorial.ArrowCrate, LevelPatterns.FirstArrows)]
        [TestCase(Tutorial.WoodenCrate, LevelPatterns.FirstBoxes)]
        [TestCase(Tutorial.SurpriseSack, LevelPatterns.FirstSacks)]
        [TestCase(Tutorial.DoubleGate, LevelPatterns.FirstGates)]
        public void ACardExplainsEachInEveryLanguage(Tutorial tutorial, int level)
        {
            var session = new GameSession(TestLevels.Catalog(level), BeltLayout.Default);
            Assert.That(Tutorials.Due(session, level, Tutorials.All.Where(t => t != tutorial).ToHashSet())?.Tutorial, Is.EqualTo(tutorial));
            var titles = new HashSet<string>();
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(tutorial), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.FullBelt)));
                Assert.That(Texts.TutorialBody(tutorial), Is.Not.EqualTo(Texts.TutorialBody(Tutorial.FullBelt)));
                titles.Add(Texts.TutorialTitle(tutorial));
            }
            Assert.That(titles.Count, Is.GreaterThanOrEqualTo(5), "told in each language");
        }
    }
}
