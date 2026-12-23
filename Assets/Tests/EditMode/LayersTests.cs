using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class LayersTests
    {
        // A red crate over a green one in the first column: the green cats come from there, not from a crate of their own.
        private const string Crates = "Y R=G|B||";
        private const string Baskets = "R R R|G G G|B B B|Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        private static GameSession Session(string crates = Crates) => new GameSession(LevelText.Parse(30, crates, Baskets), BeltLayout.Default) { AutoSpawn = false };

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That((level.Crates[0][1].Coat, level.Crates[0][1].Under), Is.EqualTo((Coat.Red, (Coat?)Coat.Green)));
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo(Crates));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "Y R=G|B|G|", Baskets), "the green cats are too many");
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "Y R=R|B||", "R R R|R R R|B B B|Y Y Y"), "two colors, not one");
            Assert.Throws<ArgumentException>(() => new LevelData(20, new[] { new[] { new CrateSpec(Coat.Red, frozen: true, under: Coat.Green) } },
                new[] { new[] { Coat.Red, Coat.Red, Coat.Red, Coat.Green, Coat.Green, Coat.Green } }), "nothing else on it");
        }

        [Test]
        public void EachTapPoursALayerAndOnlyTheSecondTakesTheCrateAway()
        {
            var session = Session();
            var crate = session.FrontCrate(0);
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.Waiting.Select(cat => cat.Coat), Is.EqualTo(Enumerable.Repeat(Coat.Red, Crate.CatCount)));
            Assert.That(session.FrontCrate(0), Is.SameAs(crate));
            Assert.That((crate.Coat, crate.Under), Is.EqualTo((Coat.Green, (Coat?)null)));

            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.Waiting.Skip(Crate.CatCount).Select(cat => cat.Coat), Is.EqualTo(Enumerable.Repeat(Coat.Green, Crate.CatCount)));
            Assert.That(session.FrontCrate(0).Coat, Is.EqualTo(Coat.Yellow), "the crate behind moves up");
        }

        [Test]
        public void ItCountsAsOneSpecialCrate()
        {
            var session = Session();
            session.TapCrate(0);
            session.TapCrate(0);
            var opened = session.DrainEvents().Where(e => e.Type == GameEventType.CrateOpened).Select(e => e.Special);
            Assert.That(opened, Is.EqualTo(new[] { false, true }));
        }

        [Test]
        public void EachLayerCountsAPadlockDownAndAPileWaitsForTheSecond()
        {
            var session = Session("Y R=G|B2||");
            session.TapCrate(0);
            Assert.That(session.FrontCrate(1).Lock, Is.EqualTo(1));
            session.TapCrate(0);
            Assert.That(session.FrontCrate(1).Lock, Is.Zero);

            session = Session("Y+ R=G|B||");
            session.TapCrate(0);
            Assert.That(session.PileCount(0), Is.EqualTo(1));
            session.TapCrate(0);
            Assert.That((session.PileCount(0), session.FrontCrate(0).Coat), Is.EqualTo((0, Coat.Yellow)));
        }

        [Test]
        public void ALevelWithOneCanBeWon() =>
            Assert.That(LevelBot.WinRate(LevelText.Parse(20, Crates, Baskets), BeltLayout.Default, 10, 0, 1), Is.GreaterThan(0));

        [Test]
        public void ThePatternPutsTwoInSightAndKeepsTheColumnsEven()
        {
            for (ulong seed = 1; seed <= 60; seed++)
            {
                var p = DifficultyCurve.For(LevelPatterns.FirstLayers);
                var level = LevelGenerator.Generate(p, seed);
                var spots = level.Crates.SelectMany(col => col.Select((s, k) => (s, k, col.Count)).Where(x => x.s.Under != null)).ToList();
                Assert.That(spots.Count, Is.EqualTo(DifficultyCurve.PatternLayers), $"seed {seed}");
                Assert.That(spots.All(x => x.k >= x.Count - 2), Is.True, $"seed {seed}");
                var depths = level.Crates.Select(col => col.Count).ToList();
                Assert.That(depths.Sum(), Is.EqualTo(p.Crates - DifficultyCurve.PatternLayers));
                Assert.That(depths.Max() - depths.Min(), Is.LessThanOrEqualTo(1), $"seed {seed}");
            }
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = new GameSession(LevelText.Parse(20, "B|Y R=G||", Baskets), BeltLayout.Default);
            var hint = Tutorials.Due(session, LevelPatterns.FirstLayers, Tutorials.All.Where(t => t != Tutorial.LayeredCrate).ToHashSet());
            Assert.That((hint?.Tutorial, hint?.Column), Is.EqualTo(((Tutorial?)Tutorial.LayeredCrate, (int?)1)));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.LayeredCrate), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.TwoColorCrate)));
                Assert.That(Texts.TutorialBody(Tutorial.LayeredCrate), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.TwoColorCrate)));
            }
        }
    }
}
