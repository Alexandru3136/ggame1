using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class LevelPatternsTests
    {
        private static readonly LevelPattern[] Shaped = { LevelPattern.Fog, LevelPattern.Sleepers, LevelPattern.Crowd, LevelPattern.Locks };

        [Test]
        public void OnlyGeneratedNormalLevelsTakeAPattern()
        {
            for (var level = 1; level <= 1000; level++)
            {
                var pattern = DifficultyCurve.For(level).Pattern;
                var shaped = level > HandcraftedLevels.Count && new[] { 2, 3, 8, 9 }.Contains(level % 10)
                    || level >= LevelPatterns.FirstPiles && level % 10 == 7 || level >= LevelPatterns.FirstTies && level % 10 == 4
                    || level >= LevelPatterns.FirstCovered && level % 10 == 1 || level >= LevelPatterns.FirstDoubles && level % 10 == 5;
                Assert.That(pattern != LevelPattern.Plain, Is.EqualTo(shaped), $"level {level}");
            }
            Assert.That(DifficultyCurve.For(32, LevelTier.Hard).Pattern, Is.EqualTo(LevelPattern.Plain), "a fallback tier is plain");
        }

        // The rotating patterns that join later, with their first levels.
        private static readonly (LevelPattern Pattern, int From)[] Joining =
        {
            (LevelPattern.Arrows, LevelPatterns.FirstArrows), (LevelPattern.Boxes, LevelPatterns.FirstBoxes), (LevelPattern.Sacks, LevelPatterns.FirstSacks),
            (LevelPattern.Gates, LevelPatterns.FirstGates), (LevelPattern.Frozen, LevelPatterns.FirstFrozen), (LevelPattern.Fuses, LevelPatterns.FirstFuses), (LevelPattern.Chameleons, LevelPatterns.FirstChameleons),
            (LevelPattern.Chains, LevelPatterns.FirstChains), (LevelPattern.Movers, LevelPatterns.FirstMovers), (LevelPattern.Rainbows, LevelPatterns.FirstRainbows),
            (LevelPattern.Keys, LevelPatterns.FirstKeys), (LevelPattern.Twins, LevelPatterns.FirstTwins), (LevelPattern.Blinkers, LevelPatterns.FirstBlinkers),
            (LevelPattern.Turns, LevelPatterns.FirstTurns), (LevelPattern.Shifters, LevelPatterns.FirstShifters), (LevelPattern.Glass, LevelPatterns.FirstGlass),
            (LevelPattern.Portals, LevelPatterns.FirstPortals), (LevelPattern.TwoColor, LevelPatterns.FirstTwoColor), (LevelPattern.Clocks, LevelPatterns.FirstClocks),
            (LevelPattern.Impatient, LevelPatterns.FirstImpatient), (LevelPattern.Mixed, LevelPatterns.FirstMixed), (LevelPattern.Linked, LevelPatterns.FirstLinked),
            (LevelPattern.Layers, LevelPatterns.FirstLayers), (LevelPattern.Puppy, LevelPatterns.FirstPuppy), (LevelPattern.Masks, LevelPatterns.FirstMasks)
        };

        private static LevelPattern[] Rotating(int block) => new[] { 2, 3, 8, 9 }.Select(n => DifficultyCurve.For(block * 10 + n).Pattern).ToArray();

        [Test]
        public void EveryBlockOfTenShowsFourDifferentPatterns()
        {
            for (var block = 2; block < 100; block++) Assert.That(Rotating(block), Is.Unique, $"levels {block}1-{block + 1}0");
            for (var block = 2; block < LevelPatterns.FirstArrows / 10; block++) Assert.That(Rotating(block), Is.EquivalentTo(Shaped));
        }

        [Test]
        public void ANewPatternOpensItsFirstTwoBlocksAndNeverShowsBefore()
        {
            foreach (var (pattern, from) in Joining)
            {
                Assert.That(DifficultyCurve.For(from).Pattern, Is.EqualTo(pattern));
                Assert.That(Rotating(from / 10 + 1).Take(2), Does.Contain(pattern), "again in the next block, now that it is known: at x2, or at x3 when another joins there");
                Assert.That(Enumerable.Range(1, from - 1).Any(n => DifficultyCurve.For(n).Pattern == pattern), Is.False, $"{pattern} before {from}");
            }
        }

        [Test]
        public void EveryPatternKeepsComingBack()
        {
            foreach (var (pattern, from) in Joining.Where(j => j.From <= 400))
                Assert.That(Enumerable.Range(from, 201).Count(n => DifficultyCurve.For(n).Pattern == pattern), Is.GreaterThanOrEqualTo(3), $"{pattern} in the 200 levels after it joins");
            var all = Joining.Select(j => j.Pattern).Concat(Shaped).ToList();
            for (var block = 50; block < 92; block++)
                Assert.That(Enumerable.Range(block, 8).SelectMany(Rotating).Distinct(), Is.EquivalentTo(all), $"levels {block}1-{block + 8}0");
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
                var cols = level.Data.Crates.Select(TestLevels.Shown).ToList();
                var back = cols.SelectMany(col => col.Take(col.Count - 1)).ToList();
                var fronts = cols.Where(col => col.Count > 0).Select(col => col[col.Count - 1]).ToList();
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
                    case LevelPattern.Crowd:
                        Assert.That(back.Count + fronts.Count, Is.EqualTo(plain.Crates + DifficultyCurve.CrowdCrates), $"level {n}");
                        Assert.That(back.Concat(fronts).Any(c => c.Hidden || c.Sleepy), Is.False, $"level {n}: nothing hidden or sleepy");
                        break;
                    case LevelPattern.Locks:
                        Assert.That(fronts.Count(c => c.Lock > 0), Is.InRange(1, DifficultyCurve.PatternLocks), $"level {n}");
                        break;
                    case LevelPattern.Frozen:
                        Assert.That(back.Concat(fronts).Count(c => c.Frozen), Is.GreaterThanOrEqualTo(2), $"level {n}");
                        break;
                }
            }
            Assert.That(seen, Is.SupersetOf(Shaped.Append(LevelPattern.Frozen)));
        }
    }
}
