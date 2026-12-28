using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TwoColorTests
    {
        // A red crate with a row of green and a green one with a row of red: each color still fills three baskets.
        private const string Crates = "R:G|G:R|B|Y";
        private const string Baskets = "R R R|G G G|B B B|Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That(level.Crates[0][0].Second, Is.EqualTo(Coat.Green));
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo(Crates));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "R:G|G|B|Y", Baskets), "the colors no longer balance");
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "R:R|G|B|Y", Baskets), "two colors, not one");
        }

        [Test]
        public void OpeningItPoursBothColorsTheSecondRowLast()
        {
            var session = new GameSession(LevelText.Parse(20, Crates, Baskets), BeltLayout.Default) { AutoSpawn = false };
            session.TapCrate(0);
            var coats = session.Waiting.Select(cat => cat.Coat).ToList();
            Assert.That(coats.Count(c => c == Coat.Red), Is.EqualTo(Crate.CatCount - Crate.TwoColorCount));
            Assert.That(coats.Skip(Crate.CatCount - Crate.TwoColorCount), Is.All.EqualTo(Coat.Green), "the row nearest the funnel");
        }

        [Test]
        public void ALevelOfTwoColorCratesCanBeWon()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That(LevelBot.WinRate(level, BeltLayout.Default, 10, 0, 1), Is.GreaterThan(0));
        }

        [Test]
        public void GeneratedLevelsPairThemInSight()
        {
            var seen = 0;
            for (var n = LevelPatterns.FirstTwoColor; n < LevelPatterns.FirstTwoColor + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.TwoColor) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var spots = level.Crates.Select(TestLevels.Shown).SelectMany(col => col.Select((s, k) => (s, k, col.Count)).Where(x => x.s.Second != null)).ToList();
                Assert.That(spots.Count, Is.EqualTo(2 * DifficultyCurve.PatternTwoColor), $"level {n}");
                Assert.That(spots.All(x => x.k >= x.Count - 2), Is.True, $"level {n}");
                seen++;
            }
            Assert.That(seen, Is.GreaterThan(0));
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = new GameSession(LevelText.Parse(20, "B|R:G|G:R|Y", Baskets), BeltLayout.Default);
            var hint = Tutorials.Due(session, LevelPatterns.FirstTwoColor, Tutorials.All.Where(t => t != Tutorial.TwoColorCrate).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.TwoColorCrate));
            Assert.That(hint.Value.Column, Is.EqualTo(1));
            Assert.That(Tutorials.Key(Tutorial.TwoColorCrate), Is.EqualTo("two_color_crate"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.TwoColorCrate), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.ChameleonCrate)));
                Assert.That(Texts.TutorialBody(Tutorial.TwoColorCrate), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.ChameleonCrate)));
            }
        }
    }
}
