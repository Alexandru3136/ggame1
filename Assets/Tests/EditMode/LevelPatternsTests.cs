using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class LevelPatternsTests
    {
        private static readonly LevelPattern[] Shaped = { LevelPattern.Fog, LevelPattern.Sleepers, LevelPattern.TightBelt, LevelPattern.Locks };

        [Test]
        public void OnlyGeneratedNormalLevelsTakeAPattern()
        {
            for (var level = 1; level <= 1000; level++)
            {
                var pattern = DifficultyCurve.For(level).Pattern;
                var shaped = level > HandcraftedLevels.Count && new[] { 2, 3, 8, 9 }.Contains(level % 10)
                    || level >= LevelPatterns.FirstPiles && level % 10 == 7 || level >= LevelPatterns.FirstTies && level % 10 == 4
                    || level >= LevelPatterns.FirstCovered && level % 10 == 1;
                Assert.That(pattern != LevelPattern.Plain, Is.EqualTo(shaped), $"level {level}");
            }
            Assert.That(DifficultyCurve.For(32, LevelTier.Hard).Pattern, Is.EqualTo(LevelPattern.Plain), "a fallback tier is plain");
        }

        [Test]
        public void EveryBlockOfTenShowsEachPattern()
        {
            for (var block = 2; block < 100; block++)
            {
                var patterns = Enumerable.Range(block * 10 + 1, 10).Select(n => DifficultyCurve.For(n).Pattern);
                Assert.That(patterns.Distinct(), Is.SupersetOf(Shaped), $"levels {block}1-{block + 1}0");
            }
        }

        // Real catalog levels, as players get them.
        [Test]
        public void CatalogLevelsHaveTheShapeOfTheirPattern()
        {
            var seen = new HashSet<LevelPattern>();
            for (var n = 21; n <= 60; n++)
            {
                var level = LevelCatalog.Get(n);
                var p = DifficultyCurve.For(n, level.Tier);
                var back = level.Data.Crates.SelectMany(col => col.Take(col.Count - 1)).ToList();
                var fronts = level.Data.Crates.Where(col => col.Count > 0).Select(col => col[col.Count - 1]).ToList();
                var plain = DifficultyCurve.For(n - n % 10 + 1);
                seen.Add(p.Pattern);
                switch (p.Pattern)
                {
                    case LevelPattern.Fog:
                        Assert.That(back.All(c => c.Hidden), Is.True, $"level {n}: every crate behind the front hidden");
                        break;
                    case LevelPattern.Sleepers:
                        Assert.That(fronts.Count(c => c.Sleepy), Is.GreaterThanOrEqualTo(2), $"level {n}");
                        break;
                    case LevelPattern.TightBelt:
                        Assert.That(level.Data.Capacity, Is.EqualTo(plain.Capacity - DifficultyCurve.TightBeltSlots), $"level {n}");
                        Assert.That(back.Concat(fronts).Any(c => c.Hidden || c.Sleepy), Is.False, $"level {n}: nothing hidden or sleepy");
                        break;
                    case LevelPattern.Locks:
                        Assert.That(fronts.Count(c => c.Lock > 0), Is.InRange(1, DifficultyCurve.PatternLocks), $"level {n}");
                        break;
                }
            }
            Assert.That(seen, Is.SupersetOf(Shaped));
        }
    }
}
