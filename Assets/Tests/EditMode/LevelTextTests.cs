using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class LevelTextTests
    {
        [Test]
        public void RoundTripsEveryHandcraftedLevel()
        {
            for (var n = 1; n <= HandcraftedLevels.Count; n++)
            {
                var level = HandcraftedLevels.Get(n);
                var again = LevelText.Parse(level.Capacity, LevelText.FormatCrates(level), LevelText.FormatBaskets(level));
                Assert.That(LevelText.FormatCrates(again), Is.EqualTo(LevelText.FormatCrates(level)));
                Assert.That(LevelText.FormatBaskets(again), Is.EqualTo(LevelText.FormatBaskets(level)));
            }
        }

        [Test]
        public void KeepsEmptyColumnsAndModifiers()
        {
            var level = LevelText.Parse(18, "R? B*||G", "R R R|B B B|G G G|");
            Assert.That(level.Crates.Count, Is.EqualTo(3));
            Assert.That(level.Crates[1], Is.Empty);
            Assert.That(level.Crates[0][0].Hidden, Is.True);
            Assert.That(level.Crates[0][1].Sleepy, Is.True);
            Assert.That(level.Baskets.Count, Is.EqualTo(4));
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo("R? B*||G"));
        }
    }
}
