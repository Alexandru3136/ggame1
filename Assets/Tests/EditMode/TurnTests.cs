using System;
using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TurnTests
    {
        private const string Baskets = "R R R|G G G|B B B|Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, "R/|G|B|Y", Baskets);
            Assert.That(level.Crates[0][0].Turn, Is.True);
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo("R/|G|B|Y"));
        }

        [Test]
        public void TheBeltRunsBackAndForth()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B|Y/", Baskets), BeltLayout.Default);
            session.TapCrate(0);
            session.Tick();
            var cat = session.DrainEvents().First(e => e.Type == GameEventType.CatSpawned).Cat.Id;
            int SlotOf() => Enumerable.Range(0, session.Belt.SlotCount).First(s => session.Belt[s]?.Id == cat);
            var from = SlotOf();
            var pocket = session.Belt.PocketAt(from);
            session.Tick();
            Assert.That(SlotOf(), Is.EqualTo(from + 1));
            session.TapCrate(3);
            Assert.That(session.Belt.Reversed, Is.True);
            session.Tick();
            session.Tick();
            Assert.That(SlotOf(), Is.EqualTo(from - 1));
            Assert.That(session.Belt.PocketAt(from - 1), Is.EqualTo(pocket), "the pocket travels with its cat");
        }

        [Test]
        public void OpeningATurnCrateTurnsTheBelt()
        {
            var session = new GameSession(LevelText.Parse(20, "R/|G|B|Y/", Baskets), BeltLayout.Default) { AutoSpawn = false };
            session.TapCrate(0);
            Assert.That(session.Belt.Reversed, Is.True);
            Assert.That(session.DrainEvents().Count(e => e.Type == GameEventType.BeltReversed), Is.EqualTo(1));
            session.TapCrate(1);
            Assert.That(session.Belt.Reversed, Is.True, "a plain crate leaves it as it is");
            session.AutoSpawn = true;
            for (var t = 0; t < 20000 && session.Status == GameStatus.Playing; t++)
            {
                for (var c = 0; c < session.CrateColumnCount && session.PendingCount == 0; c++) session.TapCrate(c);
                session.Tick();
            }
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(session.Belt.Reversed, Is.False, "the second turn crate turned it back");
        }

        [Test]
        public void TheDrawnBeltTurnsWithoutAJump()
        {
            var driver = new MachineDriver(LevelText.Parse(20, "R/|G|B|Y", Baskets), 7);
            driver.Advance(MachineDriver.TickSeconds * .3f);
            var before = driver.SlotPoint(10);
            driver.Tap(0);
            var after = driver.SlotPoint(10);
            Assert.That(Math.Abs(after.X - before.X) + Math.Abs(after.Z - before.Z), Is.LessThan(1e-4));
        }

        [Test]
        public void ALevelOfThePatternHasTurnCratesInSight()
        {
            var seen = 0;
            for (var n = LevelPatterns.FirstTurns; n < LevelPatterns.FirstTurns + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Turns) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var turns = level.Crates.Select(TestLevels.Shown).SelectMany((col, c) => col.Select((s, k) => (s, c, k, back: col.Count - 1 - k)).Where(x => x.s.Turn)).ToList();
                Assert.That(turns.Count, Is.EqualTo(DifficultyCurve.PatternTurns), $"level {n}");
                Assert.That(turns.All(x => x.back <= 1 && !x.s.Hidden), Is.True, $"level {n}");
                seen++;
            }
            Assert.That(seen, Is.GreaterThan(0));
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B/|Y", Baskets), BeltLayout.Default) { AutoSpawn = false };
            var hint = Tutorials.Due(session, LevelPatterns.FirstTurns, Tutorials.All.Where(t => t != Tutorial.TurnCrate).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.TurnCrate));
            Assert.That(hint.Value.Column, Is.EqualTo(2));
            Assert.That(Tutorials.Key(Tutorial.TurnCrate), Is.EqualTo("turn_crate"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.TurnCrate), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.BlinkingBasket)));
                Assert.That(Texts.TutorialBody(Tutorial.TurnCrate), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.BlinkingBasket)));
            }
        }
    }
}
