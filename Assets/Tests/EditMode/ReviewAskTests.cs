using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class ReviewAskTests
    {
        [Test]
        public void AsksAfterAStreakPastTheFirstLevels()
        {
            Assert.That(ReviewAsk.Due(ReviewAsk.FirstLevel, ReviewAsk.Streak, false, "1.0", null), Is.True);
            Assert.That(ReviewAsk.Due(40, 7, false, "1.1", "1.0"), Is.True, "a new version may ask again");
        }

        [Test]
        public void WaitsForTheStreakAndTheLevel()
        {
            Assert.That(ReviewAsk.Due(40, ReviewAsk.Streak - 1, false, "1.0", null), Is.False);
            Assert.That(ReviewAsk.Due(ReviewAsk.FirstLevel - 1, 9, false, "1.0", null), Is.False);
        }

        [Test]
        public void NeverAfterAnAdOrTwiceInAVersion()
        {
            Assert.That(ReviewAsk.Due(40, 5, true, "1.0", null), Is.False, "the rating card would land on top of an ad");
            Assert.That(ReviewAsk.Due(40, 5, false, "1.0", "1.0"), Is.False);
        }
    }
}
