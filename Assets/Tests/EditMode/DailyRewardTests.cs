using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class DailyRewardTests
    {
        private static readonly DateTime Now = new DateTime(2026, 12, 17, 9, 30, 0);

        [Test]
        public void TheWeekGrowsAndEndsWithABooster()
        {
            var week = Enumerable.Range(1, DailyReward.Days).Select(DailyReward.Gift).ToList();
            Assert.That(week.Select(g => g.Coins), Is.Ordered.Ascending);
            Assert.That(week.Take(DailyReward.Days - 1).All(g => g.Booster == null), Is.True);
            Assert.That(week.Last().Booster, Is.EqualTo(DailyReward.LastDayBooster));
            Assert.Throws<ArgumentOutOfRangeException>(() => DailyReward.Gift(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => DailyReward.Gift(DailyReward.Days + 1));
        }

        [Test]
        public void WaitsOncePerDayAfterTheFirstLessons()
        {
            Assert.That(DailyReward.Waiting(DailyReward.FirstLevel, null, Now), Is.True);
            Assert.That(DailyReward.Waiting(DailyReward.FirstLevel - 1, null, Now), Is.False, "not on top of the first tutorials");
            Assert.That(DailyReward.Waiting(20, "2026-12-17", Now), Is.False, "taken today");
            Assert.That(DailyReward.Waiting(20, "2026-12-16", Now), Is.True);
            Assert.That(DailyReward.Waiting(20, "2026-12-20", Now), Is.False, "the clock was turned back");
        }

        [Test]
        public void ADayInARowCountsOnAndAMissedDayStartsAgain()
        {
            Assert.That(DailyReward.Today(null, 0, Now), Is.EqualTo(1));
            Assert.That(DailyReward.Today("2026-12-16", 3, Now), Is.EqualTo(4));
            Assert.That(DailyReward.Today("2026-12-15", 3, Now), Is.EqualTo(1), "a missed day");
            Assert.That(DailyReward.Today("2026-12-16", DailyReward.Days, Now), Is.EqualTo(1), "a finished week");
            Assert.That(DailyReward.Today("2026-12-31", 2, new DateTime(2027, 1, 1, 0, 5, 0)), Is.EqualTo(3), "across the new year");
        }
    }
}
