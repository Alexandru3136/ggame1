using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class MasksTests
    {
        private const string Crates = "R-|G|B|Y";
        private const string Baskets = "R R R|G G G|B B B|Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That(level.Crates.Select(col => col[0].Masked), Is.EqualTo(new[] { true, false, false, false }));
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo(Crates));
            Assert.Throws<ArgumentException>(() => new LevelData(20, new[] { new[] { new CrateSpec(Coat.Red, frozen: true, masked: true) } },
                new[] { new[] { Coat.Red, Coat.Red, Coat.Red } }), "nothing else on it");
            Assert.Throws<ArgumentException>(() => new LevelData(20, new[] { new[] { new CrateSpec(Coat.Red, under: Coat.Green, masked: true) } },
                new[] { new[] { Coat.Red, Coat.Red, Coat.Red, Coat.Green, Coat.Green, Coat.Green } }), "nor a second layer");
        }

        [Test]
        public void OnlyItsOwnCatsAreMaskedAndTheyFillTheirColorsBaskets()
        {
            var session = new GameSession(LevelText.Parse(20, Crates, Baskets), BeltLayout.Default) { AutoSpawn = false };
            session.TapCrate(0);
            session.TapCrate(1);
            Assert.That(session.Waiting.Take(Crate.CatCount).All(cat => cat.Masked && cat.Coat == Coat.Red), Is.True);
            Assert.That(session.Waiting.Skip(Crate.CatCount).Any(cat => cat.Masked), Is.False);
            session.AutoSpawn = true;
            for (var t = 0; t < 1000; t++) session.Tick();
            Assert.That(session.BasketColumn(0), Is.Empty);
            Assert.That(session.BasketColumn(1), Is.Empty);
        }

        [Test]
        public void TheBotDoesNotKnowTheirColor()
        {
            // The only wanted color is behind masks: without noise a bot that saw it would open that crate first every time.
            var level = LevelText.Parse(20, "R-|G|G|G", "R G G|R G G|R G G|G G G");
            var plain = LevelText.Parse(20, "R|G|G|G", "R G G|R G G|R G G|G G G");
            Assert.That(LevelBot.WinRate(plain, BeltLayout.Default, 40, 0, 1), Is.GreaterThanOrEqualTo(LevelBot.WinRate(level, BeltLayout.Default, 40, 0, 1)));
            Assert.That(LevelBot.WinRate(LevelText.Parse(20, Crates, Baskets), BeltLayout.Default, 10, 0, 1), Is.GreaterThan(0));
        }

        [Test]
        public void ThePatternPutsTwoInSight()
        {
            for (ulong seed = 1; seed <= 60; seed++)
            {
                var level = LevelGenerator.Generate(DifficultyCurve.For(LevelPatterns.FirstMasks), seed);
                var spots = level.Crates.Select(TestLevels.Shown).SelectMany(col => col.Select((s, k) => (s, k, col.Count)).Where(x => x.s.Masked)).ToList();
                Assert.That(spots.Count, Is.EqualTo(DifficultyCurve.PatternMasks), $"seed {seed}");
                Assert.That(spots.All(x => x.k >= x.Count - 2), Is.True, $"seed {seed}");
            }
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = new GameSession(LevelText.Parse(20, "G|R-|B|Y", Baskets), BeltLayout.Default);
            var hint = Tutorials.Due(session, LevelPatterns.FirstMasks, Tutorials.All.Where(t => t != Tutorial.MaskedCats).ToHashSet());
            Assert.That((hint?.Tutorial, hint?.Column), Is.EqualTo(((Tutorial?)Tutorial.MaskedCats, (int?)1)));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.MaskedCats), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.HiddenCrate)));
                Assert.That(Texts.TutorialBody(Tutorial.MaskedCats), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.HiddenCrate)));
            }
        }
    }
}
