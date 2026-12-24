using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class DifficultyCurveTests
    {
        [TestCase(1, LevelTier.Normal)]
        [TestCase(5, LevelTier.Hard)]
        [TestCase(6, LevelTier.Relief)]
        [TestCase(10, LevelTier.SuperHard)]
        [TestCase(125, LevelTier.Hard)]
        [TestCase(1000, LevelTier.SuperHard)]
        public void TierFollowsSawtooth(int level, LevelTier tier)
        {
            Assert.That(DifficultyCurve.TierOf(level), Is.EqualTo(tier));
        }

        [TestCase(LevelTier.SuperHard, LevelTier.Hard)]
        [TestCase(LevelTier.Hard, LevelTier.Normal)]
        [TestCase(LevelTier.Normal, LevelTier.Relief)]
        [TestCase(LevelTier.Relief, LevelTier.Relief)]
        public void FallbackStepsDownOneTierAtATime(LevelTier tier, LevelTier easier)
        {
            Assert.That(DifficultyCurve.Easier(tier), Is.EqualTo(easier));
        }

        [Test]
        public void SpikesAreFullerThanTheirNeighbors()
        {
            for (var decade = 20; decade < 300; decade += 10)
            {
                var normal = DifficultyCurve.For(decade + 4);
                var hard = DifficultyCurve.For(decade + 5);
                var relief = DifficultyCurve.For(decade + 6);
                var super = DifficultyCurve.For(decade + 10);
                Assert.That(hard.Crates, Is.GreaterThan(normal.Crates), $"level {decade + 5}");
                Assert.That(relief.Crates, Is.LessThan(normal.Crates), $"level {decade + 6}");
                Assert.That(super.Crates, Is.GreaterThan(hard.Crates), $"level {decade + 10}");
                Assert.That(super.MaxWin, Is.LessThan(hard.MinWin));
            }
        }

        [Test]
        public void ParamsStayWithinBoardLimits()
        {
            foreach (var p in Enumerable.Range(1, 2000).Select(DifficultyCurve.For))
            {
                Assert.That(p.Colors, Is.InRange(2, DifficultyCurve.MaxColors));
                Assert.That(p.Crates, Is.InRange(p.Colors, DifficultyCurve.MaxCrates + p.Piles * (LevelGenerator.MaxPile - 1)));
                Assert.That(p.Capacity, Is.EqualTo(BeltLayout.Default.SlotCount), "every belt place is open");
                Assert.That(p.MinWin, Is.GreaterThan(0).And.LessThanOrEqualTo(p.MaxWin));
            }
        }

        [Test]
        public void NormalLevelsRampUp()
        {
            var early = DifficultyCurve.For(21);
            var late = DifficultyCurve.For(101);
            Assert.That(late.HiddenRatio, Is.GreaterThan(early.HiddenRatio));
            Assert.That(late.Crates, Is.GreaterThan(early.Crates));
            Assert.That(late.SleepyRatio, Is.GreaterThan(early.SleepyRatio));
        }
    }
}
