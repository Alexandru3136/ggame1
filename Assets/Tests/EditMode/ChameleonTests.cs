using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class ChameleonTests
    {
        private const string Baskets = "R R R B B B|G G G R R R|Y Y Y G G G|B B B Y Y Y";
        private const string Crates = "R B@|G Y|Y R@|B G@";

        private static GameSession Start(string crates = Crates) =>
            new GameSession(LevelText.Parse(20, crates, Baskets), BeltLayout.Default) { AutoSpawn = false };

        private static Coat[] Fronts(GameSession s) => new[] { 0, 2, 3 }.Select(c => s.FrontCrate(c).Coat).ToArray();

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That(level.Crates[0][1].Chameleon, Is.True);
            Assert.That(level.Crates[0][0].Chameleon, Is.False);
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo(Crates));
        }

        [Test]
        public void OnlyAFrontCrateWithNothingElseIsAChameleon()
        {
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "R@ B|G|Y R|B G Y", Baskets));
            Assert.Throws<FormatException>(() => CrateSpec.Parse("R@?"));
        }

        [Test]
        public void EachCrateOpenedPassesTheColorsOneToTheLeft()
        {
            var session = Start();
            Assert.That(Fronts(session), Is.EqualTo(new[] { Coat.Blue, Coat.Red, Coat.Green }));
            Assert.That(new[] { 0, 2, 3 }.Select(c => session.NextCoat(c)), Is.EqualTo(new Coat?[] { Coat.Red, Coat.Green, Coat.Blue }));
            Assert.That(session.NextCoat(1), Is.Null);
            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Opened));
            Assert.That(Fronts(session), Is.EqualTo(new[] { Coat.Red, Coat.Green, Coat.Blue }));
            Assert.That(session.DrainEvents().Count(e => e.Type == GameEventType.CrateRecolored), Is.EqualTo(3));
        }

        [Test]
        public void AnOpenedChameleonGivesItsColorNowAndTheOthersGoOn()
        {
            var session = Start();
            Assert.That(session.TapCrate(2), Is.EqualTo(TapResult.Opened));
            Assert.That(session.Waiting.Take(Crate.CatCount).All(c => c.Coat == Coat.Red), Is.True);
            // Blue and green are left: they swap.
            Assert.That((session.FrontCrate(0).Coat, session.FrontCrate(3).Coat), Is.EqualTo((Coat.Green, Coat.Blue)));
            Assert.That(session.TapCrate(3), Is.EqualTo(TapResult.Opened));
            // One chameleon alone keeps its color.
            Assert.That(session.FrontCrate(0).Coat, Is.EqualTo(Coat.Green));
            Assert.That(session.NextCoat(0), Is.Null);
        }

        [Test]
        public void ALevelOfThePatternHasChameleonsOfDifferentColors()
        {
            for (var n = LevelPatterns.FirstChameleons; n < LevelPatterns.FirstChameleons + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Chameleons) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var coats = level.Crates.Where(col => col.Count > 0 && col[col.Count - 1].Chameleon).Select(col => col[col.Count - 1].Coat).ToList();
                Assert.That(coats.Count, Is.InRange(2, DifficultyCurve.PatternChameleons), $"level {n}");
                Assert.That(coats.Distinct().Count(), Is.EqualTo(coats.Count), $"level {n}");
            }
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var hint = Tutorials.Due(Start("R B|G Y|Y R@|B G@"), LevelPatterns.FirstChameleons,
                Tutorials.All.Where(t => t != Tutorial.ChameleonCrate).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.ChameleonCrate));
            Assert.That((hint.Value.Column, hint.Value.Index), Is.EqualTo((2, 1)));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.ChameleonCrate), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.FullBelt)));
                Assert.That(Texts.TutorialBody(Tutorial.ChameleonCrate), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.FullBelt)));
            }
        }
    }
}
