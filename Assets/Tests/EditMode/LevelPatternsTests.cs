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
                    || level >= LevelPatterns.FirstCovered && level % 10 == 1 || level >= LevelPatterns.FirstDoubles && level % 10 == 5;
                Assert.That(pattern != LevelPattern.Plain, Is.EqualTo(shaped), $"level {level}");
            }
            Assert.That(DifficultyCurve.For(32, LevelTier.Hard).Pattern, Is.EqualTo(LevelPattern.Plain), "a fallback tier is plain");
        }

        [Test]
        public void EveryBlockOfTenShowsEachPattern()
        {
            LevelPattern[] Block(int block) => Enumerable.Range(block * 10 + 1, 10).Select(n => DifficultyCurve.For(n).Pattern).ToArray();
            for (var block = 2; block < LevelPatterns.FirstFrozen / 10; block++)
                Assert.That(Block(block).Distinct(), Is.SupersetOf(Shaped), $"levels {block}1-{block + 1}0");
            // With ice in the rotation, a block shows four of the five rotating patterns and two blocks in a row show all five.
            var rotating = Shaped.Append(LevelPattern.Frozen).ToList();
            for (var block = LevelPatterns.FirstFrozen / 10; block < LevelPatterns.FirstFuses / 10; block++)
            {
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
                Assert.That(Block(block).Concat(Block(block + 1)).Distinct(), Is.SupersetOf(rotating), $"levels {block}1-{block + 2}0");
            }
            // With fuses too, a block shows four of the six; their two blocks before chameleons join show five.
            rotating.Add(LevelPattern.Fuses);
            for (var block = LevelPatterns.FirstFuses / 10; block < LevelPatterns.FirstChameleons / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            Assert.That(Enumerable.Range(LevelPatterns.FirstFuses / 10, 2).SelectMany(Block).Where(rotating.Contains).Distinct().Count(), Is.EqualTo(5));
            // With chameleons, a block shows four of the seven.
            rotating.Add(LevelPattern.Chameleons);
            for (var block = LevelPatterns.FirstChameleons / 10; block < LevelPatterns.FirstChains / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With chains, a block shows four of the eight: their two blocks before moving baskets join show six.
            rotating.Add(LevelPattern.Chains);
            for (var block = LevelPatterns.FirstChains / 10; block < LevelPatterns.FirstMovers / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With moving baskets, a block shows four of the nine.
            rotating.Add(LevelPattern.Movers);
            for (var block = LevelPatterns.FirstMovers / 10; block < LevelPatterns.FirstRainbows / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With rainbow baskets, a block shows four of the ten.
            rotating.Add(LevelPattern.Rainbows);
            for (var block = LevelPatterns.FirstRainbows / 10; block < LevelPatterns.FirstKeys / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With key crates, a block shows four of the eleven.
            rotating.Add(LevelPattern.Keys);
            for (var block = LevelPatterns.FirstKeys / 10; block < LevelPatterns.FirstTwins / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With twin crates, a block shows four of the twelve.
            rotating.Add(LevelPattern.Twins);
            for (var block = LevelPatterns.FirstTwins / 10; block < LevelPatterns.FirstBlinkers / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With blinking baskets, a block shows four of the thirteen.
            rotating.Add(LevelPattern.Blinkers);
            for (var block = LevelPatterns.FirstBlinkers / 10; block < LevelPatterns.FirstTurns / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With turn crates, a block shows four of the fourteen.
            rotating.Add(LevelPattern.Turns);
            for (var block = LevelPatterns.FirstTurns / 10; block < LevelPatterns.FirstShifters / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With color baskets, a block shows four of the fifteen.
            rotating.Add(LevelPattern.Shifters);
            for (var block = LevelPatterns.FirstShifters / 10; block < LevelPatterns.FirstGlass / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With glass crates, a block shows four of the sixteen.
            rotating.Add(LevelPattern.Glass);
            for (var block = LevelPatterns.FirstGlass / 10; block < LevelPatterns.FirstPortals / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With portal crates, a block shows four of the seventeen.
            rotating.Add(LevelPattern.Portals);
            for (var block = LevelPatterns.FirstPortals / 10; block < LevelPatterns.FirstTwoColor / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With two-color crates, a block shows four of the eighteen.
            rotating.Add(LevelPattern.TwoColor);
            for (var block = LevelPatterns.FirstTwoColor / 10; block < LevelPatterns.FirstClocks / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With clock crates, a block shows four of the nineteen.
            rotating.Add(LevelPattern.Clocks);
            for (var block = LevelPatterns.FirstClocks / 10; block < LevelPatterns.FirstImpatient / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With impatient baskets, a block shows four of the twenty.
            rotating.Add(LevelPattern.Impatient);
            for (var block = LevelPatterns.FirstImpatient / 10; block < LevelPatterns.FirstMixed / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With mixed baskets, a block shows four of the twenty-one.
            rotating.Add(LevelPattern.Mixed);
            for (var block = LevelPatterns.FirstMixed / 10; block < LevelPatterns.FirstLinked / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With linked baskets, a block shows four of the twenty-two.
            rotating.Add(LevelPattern.Linked);
            for (var block = LevelPatterns.FirstLinked / 10; block < LevelPatterns.FirstLayers / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With two-layer crates, a block shows four of the twenty-three.
            rotating.Add(LevelPattern.Layers);
            for (var block = LevelPatterns.FirstLayers / 10; block < LevelPatterns.FirstPuppy / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With a puppy, a block shows four of the twenty-four.
            rotating.Add(LevelPattern.Puppy);
            for (var block = LevelPatterns.FirstPuppy / 10; block < LevelPatterns.FirstMasks / 10; block++)
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
            // With masked cats, a block shows four of the twenty-five and twenty-two blocks in a row show all twenty-five.
            rotating.Add(LevelPattern.Masks);
            for (var block = LevelPatterns.FirstMasks / 10; block < 100; block++)
            {
                Assert.That(Block(block).Count(rotating.Contains), Is.EqualTo(4), $"levels {block}1-{block + 1}0");
                Assert.That(Enumerable.Range(block, 22).SelectMany(Block).Distinct(), Is.SupersetOf(rotating), $"levels {block}1-{block + 22}0");
            }
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstMasks).Pattern, Is.EqualTo(LevelPattern.Masks));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstPuppy).Pattern, Is.EqualTo(LevelPattern.Puppy));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstLayers).Pattern, Is.EqualTo(LevelPattern.Layers));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstLinked).Pattern, Is.EqualTo(LevelPattern.Linked));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstMixed).Pattern, Is.EqualTo(LevelPattern.Mixed));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstImpatient).Pattern, Is.EqualTo(LevelPattern.Impatient));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstClocks).Pattern, Is.EqualTo(LevelPattern.Clocks));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstTwoColor).Pattern, Is.EqualTo(LevelPattern.TwoColor));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstPortals).Pattern, Is.EqualTo(LevelPattern.Portals));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstGlass).Pattern, Is.EqualTo(LevelPattern.Glass));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstShifters).Pattern, Is.EqualTo(LevelPattern.Shifters));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstTurns).Pattern, Is.EqualTo(LevelPattern.Turns));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstBlinkers).Pattern, Is.EqualTo(LevelPattern.Blinkers));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstTwins).Pattern, Is.EqualTo(LevelPattern.Twins));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstKeys).Pattern, Is.EqualTo(LevelPattern.Keys));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstRainbows).Pattern, Is.EqualTo(LevelPattern.Rainbows));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstMovers).Pattern, Is.EqualTo(LevelPattern.Movers));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstChains).Pattern, Is.EqualTo(LevelPattern.Chains));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstChameleons).Pattern, Is.EqualTo(LevelPattern.Chameleons));
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstFrozen).Pattern, Is.EqualTo(LevelPattern.Frozen));
            Assert.That(Enumerable.Range(1, LevelPatterns.FirstFrozen - 1).Any(n => DifficultyCurve.For(n).Pattern == LevelPattern.Frozen), Is.False);
            Assert.That(DifficultyCurve.For(LevelPatterns.FirstFuses).Pattern, Is.EqualTo(LevelPattern.Fuses));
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
                    case LevelPattern.Frozen:
                        Assert.That(back.Concat(fronts).Count(c => c.Frozen), Is.GreaterThanOrEqualTo(2), $"level {n}");
                        break;
                }
            }
            Assert.That(seen, Is.SupersetOf(Shaped.Append(LevelPattern.Frozen)));
        }
    }
}
