using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class BlinkingTests
    {
        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        private static GameSession Session(string crates = "R|G|B|Y", string baskets = "R^ R R|G G G|B B B|Y Y Y") =>
            new GameSession(LevelText.Parse(20, crates, baskets), BeltLayout.Default) { AutoSpawn = false };

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, "R|G|B|Y", "R^ R R|G G G|B B B|Y Y Y");
            Assert.That(level.Blinking[0][0], Is.True);
            Assert.That(level.Blinking[0][1], Is.False);
            Assert.That(LevelText.FormatBaskets(level), Is.EqualTo("R^ R R|G G G|B B B|Y Y Y"));
        }

        [Test]
        public void EachTapThatOpensACrateShutsItOrOpensIt()
        {
            var session = Session();
            var basket = session.BasketColumn(0)[0];
            Assert.That(basket.Blink && !basket.Shut, Is.True);
            session.TapCrate(1);
            Assert.That(basket.Shut, Is.True);
            Assert.That(session.DrainEvents().Any(e => e.Type == GameEventType.BasketBlinked), Is.True);
            var second = session.TapCrate(2);
            Assert.That(basket.Shut, Is.EqualTo(second != TapResult.Opened), "it blinks back open on a tap that opens a crate, and only then");
        }

        [Test]
        public void AShutBasketTakesNoCat()
        {
            var session = Session();
            var basket = session.BasketColumn(0)[0];
            session.TapCrate(0);
            session.AutoSpawn = true;
            for (var t = 0; t < 400; t++) session.Tick();
            Assert.That(basket.Shut, Is.True);
            Assert.That(basket.Count, Is.EqualTo(0));
            for (var t = 0; t < 20000 && session.Status == GameStatus.Playing; t++)
            {
                for (var c = 0; c < session.CrateColumnCount && session.PendingCount == 0; c++) session.TapCrate(c);
                session.Tick();
            }
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void ALevelOfThePatternHasBlinkersBehindTheFront()
        {
            var seen = 0;
            for (var n = LevelPatterns.FirstBlinkers; n < LevelPatterns.FirstBlinkers + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Blinkers) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var spots = level.Blinking.SelectMany((col, c) => col.Select((b, k) => (b, c, k)).Where(x => x.b)).ToList();
                Assert.That(spots.Count, Is.EqualTo(DifficultyCurve.PatternBlinkers), $"level {n}");
                Assert.That(spots.All(x => x.k is 1 or 2), Is.True, $"level {n}");
                Assert.That(spots.Select(x => x.c).Distinct().Count(), Is.EqualTo(spots.Count), $"level {n}");
                seen++;
            }
            Assert.That(seen, Is.GreaterThan(0));
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = Session(baskets: "R R R|G G^ G|B B B|Y Y Y");
            var hint = Tutorials.Due(session, LevelPatterns.FirstBlinkers, Tutorials.All.Where(t => t != Tutorial.BlinkingBasket).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.BlinkingBasket));
            Assert.That(hint.Value.Column, Is.EqualTo(1));
            Assert.That(Tutorials.Key(Tutorial.BlinkingBasket), Is.EqualTo("blinking_basket"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.BlinkingBasket), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.TwinCrates)));
                Assert.That(Texts.TutorialBody(Tutorial.BlinkingBasket), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.TwinCrates)));
            }
        }
    }
}
