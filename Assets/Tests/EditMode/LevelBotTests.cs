using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class LevelBotTests
    {
        [Test]
        public void WinsATrivialLevel()
        {
            var level = LevelData.Parse(8, new[] { new[] { "R" } }, new[] { TestLevels.Fill("R") });
            var result = LevelBot.Play(level, TestLevels.SmallLayout(), 1, 0);
            Assert.That(result.Won, Is.True);
        }

        [Test]
        public void LosesAJam()
        {
            // Capacity 3 with Red on top of the wanted Blue: the belt fills with Red and never drains.
            var result = LevelBot.Play(TestLevels.JamLevel(3), TestLevels.SmallLayout(), 1, 0);
            Assert.That(result.Status, Is.EqualTo(GameStatus.Lost));
            Assert.That(result.MinFreeSlots, Is.Zero);
        }

        [Test]
        public void StallEndsAsLoss()
        {
            // The only crate is asleep and has no neighbor to wake it.
            var level = LevelData.Parse(18, new[] { new[] { "R*" } }, new[] { TestLevels.Fill("R") });
            var result = LevelBot.Play(level, TestLevels.SmallLayout(), 1, 0);
            Assert.That(result.Status, Is.EqualTo(GameStatus.Lost));
            Assert.That(result.Ticks, Is.EqualTo(LevelBot.MaxTicks));
        }

        [Test]
        public void SameSeedSameGame()
        {
            var a = LevelBot.Play(TestLevels.Level12(), BeltLayout.Default, 9, 0.35);
            var b = LevelBot.Play(TestLevels.Level12(), BeltLayout.Default, 9, 0.35);
            Assert.That(a.Ticks, Is.EqualTo(b.Ticks));
            Assert.That(a.Status, Is.EqualTo(b.Status));
        }
    }
}
