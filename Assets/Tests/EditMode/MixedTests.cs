using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class MixedTests
    {
        private const string Crates = "R|G|B|Y";
        private const string Baskets = "R/G/R R R|G/R/G G G|B B B|Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        private static GameSession Session(string baskets = Baskets) => new GameSession(LevelText.Parse(20, Crates, baskets), BeltLayout.Default);

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That(level.Mixed[0][0], Is.EqualTo(new[] { Coat.Red, Coat.Green, Coat.Red }));
            Assert.That(level.Mixed[0][1], Is.Null);
            Assert.That(LevelText.FormatBaskets(level), Is.EqualTo(Baskets));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, Crates, "R/R/R R R|G G G|B B B|Y Y Y"), "one color is no mix");
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, Crates, "R/G/R R R|G G G|B B B|Y Y Y"), "the colors no longer balance");
        }

        [Test]
        public void EachHoleTakesOnlyItsColor()
        {
            var session = Session();
            var basket = session.BasketColumn(0)[0];
            session.TapCrate(0);
            for (var t = 0; t < 500; t++) session.Tick();
            Assert.That(basket.Count, Is.EqualTo(2), "its two red holes, with red cats still on the belt");
            Assert.That(basket.Wants(Coat.Red), Is.False);
            Assert.That(basket.Wants(Coat.Green), Is.True);
            Assert.That(session.DrainEvents().Where(e => e.Type == GameEventType.CatDropped && e.Column == 0).Select(e => e.Hole), Is.EqualTo(new[] { 0, 2 }));
            Assert.That(session.BasketColumn(1)[0].Count, Is.EqualTo(1));
        }

        [Test]
        public void TheMagnetFillsOnlyTheHolesOfTheColor()
        {
            var session = Session();
            session.TapCrate(0);
            for (var t = 0; t < 500 && session.PendingCount > 0; t++) session.Tick();
            session.Magnet();
            Assert.That(session.BasketColumn(0)[0].Count, Is.EqualTo(2));
            Assert.That(session.BasketColumn(1)[0].Count, Is.EqualTo(1));
            Assert.That(session.CanMagnet, Is.False);
        }

        [Test]
        public void ItClearsWithNoColorAndTheLevelIsWon()
        {
            var session = Session();
            var events = new List<GameEvent>();
            for (var t = 0; t < 5000 && session.Status == GameStatus.Playing; t++)
            {
                if (session.PendingCount == 0 && session.Belt.Count < 10)
                    for (var c = 0; c < session.CrateColumnCount && session.PendingCount == 0; c++) session.TapCrate(c);
                session.Tick();
                events.AddRange(session.DrainEvents());
            }
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
            var cleared = events.Where(e => e.Type == GameEventType.BasketCleared && e.Column == 0).ToList();
            Assert.That(cleared[0].Color, Is.Null);
            Assert.That(cleared[1].Color, Is.EqualTo(Coat.Red));
        }

        [Test]
        public void GeneratedLevelsPairThemBehindTheFront()
        {
            var seen = 0;
            for (var n = LevelPatterns.FirstMixed; n < LevelPatterns.FirstMixed + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Mixed) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var spots = level.Mixed.SelectMany(col => col.Select((mix, k) => (mix, k)).Where(x => x.mix != null)).ToList();
                Assert.That(spots.Count, Is.EqualTo(2 * DifficultyCurve.PatternMixed), $"level {n}");
                Assert.That(spots.All(x => x.k is 1 or 2), Is.True, $"level {n}");
                seen++;
            }
            Assert.That(seen, Is.GreaterThan(0));
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var hint = Tutorials.Due(Session("R R R/G/R|G G/R/G G|B B B|Y Y Y"), LevelPatterns.FirstMixed, Tutorials.All.Where(t => t != Tutorial.MixedBasket).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.MixedBasket));
            Assert.That(hint.Value.Column, Is.EqualTo(1));
            Assert.That(Tutorials.Key(Tutorial.MixedBasket), Is.EqualTo("mixed_basket"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.MixedBasket), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.RainbowBasket)));
                Assert.That(Texts.TutorialBody(Tutorial.MixedBasket), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.RainbowBasket)));
            }
        }
    }
}
