using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class AdFlowTests
    {
        private sealed class FakeSdk : IAdSdk
        {
            public readonly List<string> Calls = new List<string>();
            public readonly List<(int Seconds, Action Then)> Waits = new List<(int, Action)>();
            public bool RewardedLoaded { get; set; } = true;
            public bool InterstitialLoaded { get; set; } = true;
            public float BannerPixels => 150;
            public bool HasConsentForm { get; set; } = true;
            public bool Gdpr { get; set; }
            public void LoadRewarded() => Calls.Add("load rewarded");
            public void LoadInterstitial() => Calls.Add("load interstitial");
            public void ShowRewarded(string placement) => Calls.Add($"show rewarded {placement}");
            public void ShowInterstitial(string placement) => Calls.Add($"show interstitial {placement}");
            public void CreateBanner() => Calls.Add("create banner");
            public void ShowBanner() => Calls.Add("show banner");
            public void HideBanner() => Calls.Add("hide banner");
            public void ShowConsentForm(Action done) => done();
            public void SetDoNotSell(bool on) => Calls.Add($"do not sell {on}");
            public void Later(int seconds, Action then) => Waits.Add((seconds, then));
            public void Log(string message) { }
        }

        private FakeSdk sdk;

        private AdFlow Flow(bool started = true)
        {
            sdk = new FakeSdk();
            var flow = new AdFlow(sdk);
            if (started) flow.Started();
            sdk.Calls.Clear();
            return flow;
        }

        [Test]
        public void NothingShowsBeforeTheSdkStarted()
        {
            var flow = Flow(started: false);
            var results = new List<bool>();
            var closed = 0;
            flow.ShowRewarded(AdPlacement.Continue, results.Add);
            flow.ShowInterstitial(() => closed++);
            flow.SetBanner(true);
            Assert.That(results, Is.EqualTo(new[] { false }));
            Assert.That(closed, Is.EqualTo(1), "The game goes on at once.");
            Assert.That(sdk.Calls, Is.Empty);
            Assert.That(flow.HasPrivacyChoices || flow.HasDoNotSell, Is.False);
        }

        [Test]
        public void StartingLoadsBothAdsAndShowsAWantedBanner()
        {
            var flow = Flow(started: false);
            flow.SetBanner(true);
            flow.Started();
            Assert.That(sdk.Calls, Is.EqualTo(new[] { "load rewarded", "load interstitial", "create banner", "show banner" }));
        }

        [Test]
        public void ARewardedAdPaysOnlyWhenTheRewardWasEarned()
        {
            var flow = Flow();
            var results = new List<bool>();
            var shown = new List<AdPlacement>();
            flow.Shown += shown.Add;
            flow.ShowRewarded(AdPlacement.Booster, results.Add);
            Assert.That(flow.Showing, Is.True);
            flow.Earned();
            flow.RewardedClosed(true);
            flow.ShowRewarded(AdPlacement.Continue, results.Add);
            flow.RewardedClosed(true);
            Assert.That(results, Is.EqualTo(new[] { true, false }), "Closed early, the second pays nothing.");
            Assert.That(shown, Is.EqualTo(new[] { AdPlacement.Booster, AdPlacement.Continue }));
            Assert.That(sdk.Calls.Where(c => c.StartsWith("show")), Is.EqualTo(new[] { "show rewarded booster", "show rewarded continue" }));
        }

        [Test]
        public void ARewardedAdThatFailedToShowPaysNothingAndTheNextLoads()
        {
            var flow = Flow();
            var results = new List<bool>();
            flow.ShowRewarded(AdPlacement.FreeCoins, results.Add);
            flow.Earned();
            flow.RewardedClosed(false);
            Assert.That(results, Is.EqualTo(new[] { false }));
            Assert.That(sdk.Calls.Last(), Is.EqualTo("load rewarded"));
            Assert.That(flow.Showing, Is.False);
        }

        [Test]
        public void NoSecondAdWhileOneIsShowingOrNoneIsLoaded()
        {
            var flow = Flow();
            var results = new List<bool>();
            flow.ShowInterstitial(() => { });
            Assert.That(flow.RewardedReady, Is.False);
            flow.ShowRewarded(AdPlacement.Continue, results.Add);
            flow.InterstitialClosed();
            sdk.RewardedLoaded = false;
            flow.ShowRewarded(AdPlacement.Continue, results.Add);
            Assert.That(results, Is.EqualTo(new[] { false, false }));
            Assert.That(sdk.Calls.Count(c => c.StartsWith("show")), Is.EqualTo(1));
        }

        [Test]
        public void AClosedInterstitialLetsTheGameGoOnAndLoadsTheNext()
        {
            var flow = Flow();
            var closed = 0;
            flow.ShowInterstitial(() => closed++);
            Assert.That(closed, Is.Zero);
            flow.InterstitialClosed();
            flow.InterstitialClosed();
            Assert.That(closed, Is.EqualTo(1));
            Assert.That(sdk.Calls, Is.EqualTo(new[] { "show interstitial interstitial", "load interstitial", "load interstitial" }));
        }

        [Test]
        public void TheBannerIsMadeOnceThenShownOrHidden()
        {
            var flow = Flow();
            flow.SetBanner(false);
            flow.SetBanner(true);
            flow.SetBanner(true);
            flow.SetBanner(false);
            flow.SetBanner(true);
            Assert.That(sdk.Calls, Is.EqualTo(new[] { "create banner", "show banner", "hide banner", "show banner" }));
        }

        [Test]
        public void TheBannerTakesRoomOnlyOnceLoadedAndWanted()
        {
            var flow = Flow();
            flow.SetBanner(true);
            Assert.That(flow.BannerHeight, Is.Zero);
            flow.BannerLoaded();
            Assert.That(flow.BannerHeight, Is.EqualTo(150));
            flow.SetBanner(false);
            Assert.That(flow.BannerHeight, Is.Zero);
        }

        [Test]
        public void AFailedLoadIsTriedAgainLaterEachTimeLongerUntilOneLoads()
        {
            var flow = Flow();
            for (var i = 0; i < 7; i++) flow.RewardedLoadFailed("no fill");
            flow.RewardedLoaded();
            flow.RewardedLoadFailed("no fill");
            flow.InterstitialLoadFailed("timeout");
            Assert.That(sdk.Waits.Select(w => w.Seconds), Is.EqualTo(new[] { 2, 4, 8, 16, 32, 64, 64, 2, 2 }));
            sdk.Waits[0].Then();
            sdk.Waits.Last().Then();
            Assert.That(sdk.Calls, Is.EqualTo(new[] { "load rewarded", "load interstitial" }));
        }

        [Test]
        public void RevenueWithoutAFigureIsLeftOut()
        {
            var flow = Flow();
            var paid = new List<AdRevenue>();
            flow.Paid += paid.Add;
            flow.Revenue(new AdRevenue(AdFormat.Banner, "AppLovin", -1, "undefined"));
            flow.Revenue(new AdRevenue(AdFormat.Rewarded, "AppLovin", 0.012, "exact"));
            Assert.That(paid.Select(p => p.Format), Is.EqualTo(new[] { AdFormat.Rewarded }));
        }

        [Test]
        public void PrivacyChoicesInTheEuAndDoNotSellElsewhere()
        {
            var flow = Flow();
            sdk.Gdpr = true;
            Assert.That((flow.HasPrivacyChoices, flow.HasDoNotSell), Is.EqualTo((true, false)));
            sdk.HasConsentForm = false;
            Assert.That(flow.HasPrivacyChoices, Is.False);
            sdk.Gdpr = false;
            Assert.That((flow.HasPrivacyChoices, flow.HasDoNotSell), Is.EqualTo((false, true)));
            flow.SetDoNotSell(true);
            Assert.That(sdk.Calls, Is.EqualTo(new[] { "do not sell True" }));
        }
    }
}
