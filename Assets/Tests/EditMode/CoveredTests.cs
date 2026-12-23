using System;
using System.Collections.Generic;
using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class CoveredTests
    {
        private const string Crates = "R|B|G|Y";
        private const string Baskets = "Y R R|B B? B|G G G|R Y? Y";

        private static GameSession Start(bool autoSpawn = true) =>
            new GameSession(LevelText.Parse(20, Crates, Baskets), BeltLayout.Default) { AutoSpawn = autoSpawn };

        [Test]
        public void ACoveredBasketIsWrittenWithAQuestionMark()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That(level.Covered[1], Is.EqualTo(new[] { false, true, false }));
            Assert.That(LevelText.FormatBaskets(level), Is.EqualTo(Baskets));
            foreach (var bad in new[] { "Y? R R|B B B|G G G|R Y Y", "Y R R|B B~ B|G G G|R Y Y", "Y R R|B B?? B|G G G|R Y Y" })
                Assert.That(() => LevelText.Parse(20, Crates, bad), Throws.InstanceOf<Exception>(), bad);
        }

        [Test]
        public void TheBasketUnderALidShowsItsColorWhenItBecomesActive()
        {
            var session = Start();
            Assert.That(session.BasketColumn(1)[1].Covered, Is.True);
            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Opened));
            var events = new List<GameEvent>();
            for (var i = 0; i < 500 && !events.Any(e => e.Type == GameEventType.BasketCleared && e.Column == 1); i++)
            {
                session.Tick();
                events.AddRange(session.DrainEvents());
            }
            var cleared = events.FindIndex(e => e.Type == GameEventType.BasketCleared && e.Column == 1);
            Assert.That(cleared, Is.GreaterThanOrEqualTo(0), "the first blue basket fills");
            Assert.That(events.Skip(cleared).Any(e => e.Type == GameEventType.BasketUncovered && e.Column == 1), Is.True);
            Assert.That(session.ActiveBasket(1).Covered, Is.False);
            Assert.That(events.Count(e => e.Type == GameEventType.BasketUncovered), Is.EqualTo(1), "the other lid stays on");
        }

        [Test]
        public void AShuffleBringsACoveredBasketForwardUncovered()
        {
            var session = Start(autoSpawn: false);
            session.TapCrate(3); // Nine yellow cats wait; column 3's covered basket is yellow.
            session.DrainEvents();
            Assert.That(session.Shuffle(), Is.True);
            Assert.That(session.ActiveBasket(3).Coat, Is.EqualTo(Coat.Yellow));
            Assert.That(session.ActiveBasket(3).Covered, Is.False);
            Assert.That(session.DrainEvents().Single(e => e.Type == GameEventType.BasketUncovered).Column, Is.EqualTo(3));
        }

        [Test]
        public void TheBotAndTheFunnelWinALevelWithCoveredBaskets()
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
        public void TheTutorialPointsAtTheFirstColumnWithALid()
        {
            var hint = Tutorials.Due(Start(), LevelPatterns.FirstCovered, new HashSet<Tutorial>(Tutorials.All.Where(t => t != Tutorial.CoveredBasket)));
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.CoveredBasket));
            Assert.That(hint?.Column, Is.EqualTo(1));
            Assert.That(hint?.Index, Is.EqualTo(TutorialHint.Basket));
        }

        [Test]
        public void GeneratedLevelsCoverAShareOfTheWaitingBaskets()
        {
            for (var level = 21; level <= 400; level++)
            {
                var p = DifficultyCurve.For(level);
                var data = LevelGenerator.Generate(p, Rng.Seed(level, 0)); // LevelData keeps the active baskets uncovered.
                var waiting = data.Baskets.Sum(col => col.Count - 1);
                var covered = data.Covered.Sum(col => col.Count(x => x));
                Assert.That(covered, Is.EqualTo((int)Math.Round(p.Covered * waiting)), $"level {level}");
                Assert.That(p.Covered > 0, Is.EqualTo(p.Pattern == LevelPattern.Covered), $"level {level}");
                Assert.That(p.Covered > 0, Is.EqualTo(level >= LevelPatterns.FirstCovered && level % 10 == 1), $"level {level}");
            }
        }
    }
}
