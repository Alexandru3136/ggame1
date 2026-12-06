using System;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class LevelDataTests
    {
        [Test]
        public void Parse_ReadsModifiers()
        {
            var level = TestLevels.Level12();

            Assert.That(level.Crates.Count, Is.EqualTo(5));
            Assert.That(level.Crates[1][0].Hidden, Is.True);
            Assert.That(level.Crates[2][2].Sleepy, Is.True);
            Assert.That(level.Crates[2][2].Coat, Is.EqualTo(Coat.Purple));
            Assert.That(level.Baskets[3].Count, Is.EqualTo(3 * Basket.PerCrate));
        }

        [Test]
        public void Constructor_RejectsCrateBasketMismatch()
        {
            Assert.Throws<ArgumentException>(() => LevelData.Parse(12,
                new[] { new[] { "R" } },
                new[] { new[] { "R" } }));
        }

        [TestCase("X")]
        [TestCase("G!")]
        [TestCase("")]
        public void Parse_RejectsInvalidCrateTokens(string token)
        {
            Assert.Throws<FormatException>(() => CrateSpec.Parse(token));
        }

        [Test]
        public void CoatCodes_RoundTrip()
        {
            foreach (Coat coat in Enum.GetValues(typeof(Coat)))
                Assert.That(CoatCodes.Parse(CoatCodes.ToCode(coat)), Is.EqualTo(coat));
        }
    }
}
