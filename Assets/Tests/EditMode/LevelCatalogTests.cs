using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class LevelCatalogTests
    {
        [Test]
        public void HandcraftedLevelsLoadAndAreSolvable()
        {
            Assert.That(HandcraftedLevels.Count, Is.EqualTo(20));
            for (var n = 1; n <= HandcraftedLevels.Count; n++)
            {
                var level = LevelCatalog.Get(n);
                Assert.That(level.Attempt, Is.EqualTo(-1));
                Assert.That(level.Tier, Is.EqualTo(DifficultyCurve.TierOf(n)));
                var rate = LevelBot.WinRate(level.Data, BeltLayout.Default, 30, LevelCatalog.CasualNoise, 3);
                Assert.That(rate, Is.GreaterThan(0), $"level {n} never won");
            }
        }

        [Test]
        public void GeneratedLevelsAreDeterministic()
        {
            var a = LevelCatalog.Get(137);
            var b = LevelCatalog.Get(137);
            Assert.That(a.Attempt, Is.EqualTo(b.Attempt));
            Assert.That(LevelText.FormatBaskets(a.Data), Is.EqualTo(LevelText.FormatBaskets(b.Data)));
        }

        [Test]
        public void GeneratedLevelsLandInTheirBands()
        {
            var levels = Enumerable.Range(21, 40).Select(LevelCatalog.Get).ToList();
            foreach (var level in levels)
            {
                var p = DifficultyCurve.For(level.Number);
                Assert.That(level.WinRate, Is.GreaterThan(0), $"level {level.Number}");
                // A level with no in-band attempt keeps the closest one, so allow a small miss.
                Assert.That(level.WinRate, Is.InRange(p.MinWin - 0.1, p.MaxWin + 0.1), $"level {level.Number} ({level.Tier})");
            }
            var inBand = levels.Count(l => l.WinRate >= DifficultyCurve.For(l.Number).MinWin && l.WinRate <= DifficultyCurve.For(l.Number).MaxWin);
            Assert.That(inBand, Is.GreaterThanOrEqualTo(levels.Count * 9 / 10));
            var hard = levels.Where(l => l.Tier == LevelTier.SuperHard).Average(l => l.WinRate);
            var normal = levels.Where(l => l.Tier == LevelTier.Normal).Average(l => l.WinRate);
            Assert.That(hard, Is.LessThan(normal - 0.4));
        }

        [Test]
        public void SelectionBandSitsInsideTheTierBand()
        {
            Assert.That(LevelCatalog.SelectionBand(DifficultyCurve.For(25)), Is.EqualTo((0.45, 0.55)).Using<(double, double)>(Near));
            Assert.That(LevelCatalog.SelectionBand(DifficultyCurve.For(30)), Is.EqualTo((0.1875, 0.2625)).Using<(double, double)>(Near));
            Assert.That(LevelCatalog.SelectionBand(DifficultyCurve.For(31)), Is.EqualTo((0.7625, 0.8875)).Using<(double, double)>(Near));
        }

        [Test]
        public void TryGenerateReturnsNullWhenNoSeedIsEverWon()
        {
            // Two belt slots cannot hold even one crate's worth of mixed cats: every game jams.
            var hopeless = new LevelParams(LevelTier.Normal, 5, 15, 2, 0, 0, 1, 0.8, 1);
            Assert.That(LevelCatalog.TryGenerate(21, hopeless, 0), Is.Null);
        }

        [Test]
        public void SpikesKeepTheirTier()
        {
            // None of levels 30-9000 steps down a tier (measured once); a sample stays checked.
            foreach (var number in new[] { 25, 30, 75, 100, 235, 360, 1360 })
            {
                var level = LevelCatalog.Get(number);
                Assert.That(level.Tier, Is.EqualTo(DifficultyCurve.TierOf(number)), $"level {number}");
                Assert.That(level.Attempt, Is.LessThan(LevelCatalog.Attempts));
            }
        }

        private static bool Near((double, double) a, (double, double) b) =>
            System.Math.Abs(a.Item1 - b.Item1) < 1e-9 && System.Math.Abs(a.Item2 - b.Item2) < 1e-9;
    }
}
