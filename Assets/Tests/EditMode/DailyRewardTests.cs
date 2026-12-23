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
        public void TheWeekGoesOnFromTheLastGiftAndStartsAgainOnlyWhenFinished()
        {
            Assert.That(DailyReward.Next(0), Is.EqualTo(1), "the first gift");
            for (var day = 1; day < DailyReward.Days; day++)
                Assert.That(DailyReward.Next(day), Is.EqualTo(day + 1));
            Assert.That(DailyReward.Next(DailyReward.Days), Is.EqualTo(1), "a finished week");
        }

        [Test]
        public void AMissedDayLosesNothingButGivesNoSecondGift()
        {
            Assert.That(DailyReward.Waiting(20, "2026-12-10", Now), Is.True, "a week away");
            var back = SaveJson.Read("{\"version\": 1, \"level\": 20, \"daily_day\": \"2026-12-10\", \"daily_week_day\": 4}");
            Assert.That(DailyReward.Next(back.DailyWeekDay), Is.EqualTo(5), "an older save goes on too");
            Assert.That(DailyReward.Waiting(20, AdRules.Day(Now), Now), Is.False, "one a day, also after days away");
        }
    }
}
