using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class ImpatientTests
    {
        private const string Crates = "R R|G G|B B|Y Y";
        private const string Baskets = "R! G R R R R|G R G G G G|B B B B B B|Y Y Y Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        private static GameSession Session(string baskets = Baskets) => new GameSession(LevelText.Parse(20, Crates, baskets), BeltLayout.Default);

        // Lets the funnel empty before the next tap.
        private static void Tap(GameSession session, int column)
        {
            for (var t = 0; t < 500 && session.PendingCount > 0; t++) session.Tick();
            Assert.That(session.TapCrate(column), Is.EqualTo(TapResult.Opened));
        }

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That(level.Impatient[0][0], Is.True);
            Assert.That(LevelText.FormatBaskets(level), Is.EqualTo(Baskets));
        }

        [Test]
        public void WithNoCatItGoesToTheBackOfItsColumn()
        {
            var session = Session();
            var basket = session.BasketColumn(0)[0];
            Tap(session, 2);
            Assert.That(basket.Patience, Is.EqualTo(GameSession.Patience - 1));
            Assert.That(session.DrainEvents().Any(e => e.Type == GameEventType.BasketWaited && e.Column == 0), Is.True);
            Tap(session, 3);
            Assert.That(session.BasketColumn(0)[0], Is.SameAs(basket));
            Tap(session, 2);
            Assert.That(session.BasketColumn(0)[0].Coat, Is.EqualTo(Coat.Green));
            Assert.That(session.BasketColumn(0).Last(), Is.SameAs(basket));
            Assert.That(basket.Patience, Is.EqualTo(GameSession.Patience), "it waits as long the next time");
        }

        [Test]
        public void ItsFirstCatMakesItStay()
        {
            var session = Session();
            var basket = session.BasketColumn(0)[0];
            session.TapCrate(0);
            for (var t = 0; t < 500 && basket.Count == 0; t++) session.Tick();
            Assert.That(basket.Count, Is.EqualTo(1));
            session.AutoSpawn = false; // No more cats come in: it stays at what it has.
            var patience = basket.Patience;
            for (var t = 0; t < 3; t++) session.TapCrate(1 + t);
            Assert.That(basket.Patience, Is.EqualTo(patience));
            Assert.That(session.BasketColumn(0)[0], Is.SameAs(basket));
        }

        [Test]
        public void TheLastBasketOfAColumnHasNowhereToGo()
        {
            var session = new GameSession(LevelText.Parse(20, "G|G|B|Y", "G!|G G G G G|B B B|Y Y Y"), BeltLayout.Default);
            Tap(session, 2);
            Tap(session, 3);
            Assert.That(session.BasketColumn(0)[0].Patience, Is.EqualTo(GameSession.Patience));
        }

        [Test]
        public void GeneratedLevelsPutThemBehindTheFront()
        {
            var seen = 0;
            for (var n = LevelPatterns.FirstImpatient; n < LevelPatterns.FirstImpatient + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Impatient) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var spots = level.Impatient.SelectMany(col => col.Select((s, k) => (s, k)).Where(x => x.s)).ToList();
                Assert.That(spots.Count, Is.EqualTo(DifficultyCurve.PatternImpatient), $"level {n}");
                Assert.That(spots.All(x => x.k is 1 or 2), Is.True, $"level {n}");
                seen++;
            }
            Assert.That(seen, Is.GreaterThan(0));
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var hint = Tutorials.Due(Session(), LevelPatterns.FirstImpatient, Tutorials.All.Where(t => t != Tutorial.ImpatientBasket).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.ImpatientBasket));
            Assert.That(hint.Value.Column, Is.EqualTo(0));
            Assert.That(Tutorials.Key(Tutorial.ImpatientBasket), Is.EqualTo("impatient_basket"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.ImpatientBasket), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.MovingBasket)));
                Assert.That(Texts.TutorialBody(Tutorial.ImpatientBasket), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.MovingBasket)));
            }
        }
    }
}
