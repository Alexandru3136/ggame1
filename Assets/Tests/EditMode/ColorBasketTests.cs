using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class ColorBasketTests
    {
        private const string Crates = "R|G|B|Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        private static GameSession Session(string baskets = "R R R|G@ G G G|B B B|Y Y Y") =>
            new GameSession(LevelText.Parse(20, Crates, baskets), BeltLayout.Default) { AutoSpawn = false };

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, Crates, "R R R|G@ G G G|B B B|Y Y Y");
            Assert.That(level.Shifting[1][0], Is.True);
            Assert.That(LevelText.FormatBaskets(level), Is.EqualTo("R R R|G@ G G G|B B B|Y Y Y"));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, Crates, "R R R|G G G|B B B|Y Y Y Y@ Y"), "it counts for no color");
        }

        [Test]
        public void WhileEmptyItTakesTheNextColorAtEachCrateOpened()
        {
            var session = Session();
            var basket = session.BasketColumn(1)[0];
            Assert.That(basket.Coat, Is.EqualTo(Coat.Green));
            var order = Enum.GetValues(typeof(Coat)).Cast<Coat>().Where(c => c is Coat.Red or Coat.Green or Coat.Blue or Coat.Yellow).OrderBy(c => c).ToList();
            session.TapCrate(0);
            Assert.That(basket.Coat, Is.EqualTo(order[(order.IndexOf(Coat.Green) + 1) % order.Count]));
            Assert.That(session.DrainEvents().Any(e => e.Type == GameEventType.BasketShifted && e.Column == 1), Is.True);
        }

        [Test]
        public void ItsFirstCatFixesItsColor()
        {
            var session = Session();
            var basket = session.BasketColumn(1)[0];
            session.AutoSpawn = true;
            for (var t = 0; t < 20000 && session.Status == GameStatus.Playing && basket.Count == 0; t++)
            {
                for (var c = 0; c < session.CrateColumnCount && session.PendingCount == 0; c++) session.TapCrate(c);
                session.Tick();
            }
            Assert.That(basket.Count, Is.GreaterThan(0));
            var coat = basket.Coat;
            for (var c = 0; c < session.CrateColumnCount; c++) session.TapCrate(c);
            Assert.That(basket.Coat, Is.EqualTo(coat));
            for (var t = 0; t < 20000 && session.Status == GameStatus.Playing; t++)
            {
                for (var c = 0; c < session.CrateColumnCount && session.PendingCount == 0; c++) session.TapCrate(c);
                session.Tick();
            }
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void ALevelOfThePatternHasAColorBasketInSight()
        {
            var seen = 0;
            for (var n = LevelPatterns.FirstShifters; n < LevelPatterns.FirstShifters + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Shifters) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var spots = level.Shifting.SelectMany(col => col.Select((s, k) => (s, k)).Where(x => x.s)).ToList();
                Assert.That(spots.Count, Is.EqualTo(DifficultyCurve.PatternShifters), $"level {n}");
                Assert.That(spots.All(x => x.k is 1 or 2), Is.True, $"level {n}");
                seen++;
            }
            Assert.That(seen, Is.GreaterThan(0));
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = Session("R R R|G G@ G G|B B B|Y Y Y");
            var hint = Tutorials.Due(session, LevelPatterns.FirstShifters, Tutorials.All.Where(t => t != Tutorial.ColorBasket).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.ColorBasket));
            Assert.That(hint.Value.Column, Is.EqualTo(1));
            Assert.That(Tutorials.Key(Tutorial.ColorBasket), Is.EqualTo("color_basket"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.ColorBasket), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.TurnCrate)));
                Assert.That(Texts.TutorialBody(Tutorial.ColorBasket), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.TurnCrate)));
            }
        }
    }
}
