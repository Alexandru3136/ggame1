using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class RainbowTests
    {
        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        // Plays to the end, opening crates in order; returns every event.
        private static List<GameEvent> Play(GameSession session)
        {
            var events = new List<GameEvent>();
            for (var t = 0; t < 20000 && session.Status == GameStatus.Playing; t++)
            {
                for (var c = 0; c < session.CrateColumnCount && session.PendingCount == 0; c++) session.TapCrate(c);
                session.Tick();
                events.AddRange(session.DrainEvents());
            }
            return events;
        }

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, "R|G|B|Y", "R R R|G G G|B B B|Y * Y Y");
            Assert.That(level.Rainbow[3], Is.EqualTo(new[] { false, true, false, false }));
            Assert.That(LevelText.FormatBaskets(level), Is.EqualTo("R R R|G G G|B B B|Y * Y Y"));
            Assert.That(new GameSession(level, BeltLayout.Default).BasketColumn(3)[1].Holes, Is.EqualTo(2 * Basket.Size));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "R@|G|B|Y", "R R R|G G G|B B B|Y * Y Y"));
        }

        [Test]
        public void ItTakesOnlyCatsNoActiveBasketTakesAndTheLevelStillEnds()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B|Y", "* R R R|G G G|B B B|Y Y Y"), BeltLayout.Default);
            var events = Play(session);
            var clears = events.Where(e => e.Type == GameEventType.BasketCleared).ToList();
            var at = events.FindIndex(e => e.Type == GameEventType.BasketCleared && e.Column == 0);
            var rainbow = events[at];
            Assert.That(rainbow.Color, Is.Null);
            Assert.That(rainbow.Holes, Is.EqualTo(2 * Basket.Size));
            var intoRainbow = events.Take(at).Where(e => e.Type == GameEventType.CatDropped && e.Column == 0);
            Assert.That(intoRainbow.Select(e => e.Cat.Coat).Distinct(), Is.EqualTo(new[] { Coat.Red }));
            // Six red cats went to the rainbow: the red baskets take the other three and leave as they are.
            Assert.That(clears.Where(e => e.Color == Coat.Red).Sum(e => e.Holes), Is.EqualTo(Crate.CatCount - 2 * Basket.Size));
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void ALevelOfThePatternHasOneRainbowBasketInSight()
        {
            for (var n = LevelPatterns.FirstRainbows; n < LevelPatterns.FirstRainbows + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Rainbows) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var rainbows = level.Rainbow.SelectMany(col => col.Select((r, k) => (r, k)).Where(b => b.r)).ToList();
                Assert.That(rainbows.Count, Is.EqualTo(1), $"level {n}");
                Assert.That(rainbows[0].k, Is.InRange(1, 2), $"level {n}");
            }
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B|Y", "R R R|G G G|B B B|Y * Y Y"), BeltLayout.Default) { AutoSpawn = false };
            var hint = Tutorials.Due(session, LevelPatterns.FirstRainbows, Tutorials.All.Where(t => t != Tutorial.RainbowBasket).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.RainbowBasket));
            Assert.That(hint.Value.Column, Is.EqualTo(3));
            Assert.That(Tutorials.Key(Tutorial.RainbowBasket), Is.EqualTo("rainbow_basket"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.RainbowBasket), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.MovingBasket)));
                Assert.That(Texts.TutorialBody(Tutorial.RainbowBasket), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.MovingBasket)));
            }
        }
    }
}
