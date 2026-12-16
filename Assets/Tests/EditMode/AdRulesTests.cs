using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class AdRulesTests
    {
        [Test]
        public void InterstitialsComeAfterEveryThirdWinPastLevelFive()
        {
            var shown = Enumerable.Range(1, 20).Where(n => AdRules.InterstitialAfterWin(n, noAds: false));
            Assert.That(shown, Is.EqualTo(new[] { 6, 9, 12, 15, 18 }));
        }

        [Test]
        public void NoAdsRemovesInterstitials()
        {
            Assert.That(Enumerable.Range(1, 100).Any(n => AdRules.InterstitialAfterWin(n, noAds: true)), Is.False);
        }

        [Test]
        public void OneFreeCapsulePerCalendarDay()
        {
            var evening = new DateTime(2026, 12, 6, 23, 59, 0);
            Assert.That(AdRules.FreeCapsuleAvailable(null, evening), Is.True, "never taken");
            var taken = AdRules.Day(evening);
            Assert.That(taken, Is.EqualTo("2026-12-06"));
            Assert.That(AdRules.FreeCapsuleAvailable(taken, evening), Is.False, "already taken today");
            Assert.That(AdRules.FreeCapsuleAvailable(taken, evening.AddMinutes(2)), Is.True, "a new day after midnight");
        }

        [Test]
        public void TurningTheClockBackGivesNoFreeCapsule()
        {
            var today = new DateTime(2026, 12, 6, 12, 0, 0);
            var takenTomorrow = AdRules.Day(today.AddDays(1)); // The clock was set ahead, then back.
            Assert.That(AdRules.FreeCapsuleAvailable(takenTomorrow, today), Is.False);
            Assert.That(AdRules.FreeCapsuleAvailable(takenTomorrow, today.AddDays(1)), Is.False, "that day itself");
            Assert.That(AdRules.FreeCapsuleAvailable(takenTomorrow, today.AddDays(2)), Is.True, "the day after it");
            Assert.That(AdRules.FreeCapsuleAvailable("not a day", today), Is.True, "a broken save never locks it");
        }

        [Test]
        public void PlacementsHaveAnalyticsNames()
        {
            var names = Enum.GetValues(typeof(AdPlacement)).Cast<AdPlacement>().Select(Ads.Name).ToList();
            Assert.That(names, Is.EqualTo(new[] { "continue", "booster", "free_capsule", "interstitial", "free_coins" }));
            Assert.That(Analytics.AdShown(Ads.Name(AdPlacement.Continue)).ToString(), Does.Contain("continue"));
        }
    }
}
