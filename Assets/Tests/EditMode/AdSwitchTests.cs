using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class AdSwitchTests
    {
        private sealed class StubAds : IAdService
        {
            public readonly List<string> Calls = new List<string>();
            public bool Rewarded = true, Interstitial = true, Banner, Privacy, DoNotSellShown;
            public bool? DoNotSell;
            public event Action<AdPlacement> Shown;
            public event Action<AdRevenue> Paid;
            public void Pay(AdRevenue revenue) => Paid?.Invoke(revenue);
            public bool RewardedReady => Rewarded;
            public bool InterstitialReady => Interstitial;
            public bool Showing { get; set; }
            public void ShowRewarded(AdPlacement placement, Action<bool> done) { Calls.Add("rewarded"); Shown?.Invoke(placement); done(true); }
            public void ShowInterstitial(Action done) { Calls.Add("interstitial"); Shown?.Invoke(AdPlacement.Interstitial); done(); }
            public void SetBanner(bool wanted) => Banner = wanted;
            public float BannerHeight => Banner ? 120 : 0;
            public bool HasPrivacyChoices => Privacy;
            public void ShowPrivacyChoices(Action done) { Calls.Add("privacy"); done(); }
            public bool HasDoNotSell => DoNotSellShown;
            public void SetDoNotSell(bool on) => DoNotSell = on;
        }

        [Test]
        public void TheSdkShowsAdsWhileItHasThemLoaded()
        {
            var real = new StubAds();
            var simulated = new StubAds();
            var ads = new AdSwitch(real, simulated);

            ads.ShowRewarded(AdPlacement.Continue, _ => { });
            ads.ShowInterstitial(() => { });

            Assert.That(real.Calls, Is.EqualTo(new[] { "rewarded", "interstitial" }));
            Assert.That(simulated.Calls, Is.Empty);
        }

        [Test]
        public void SimulatedAdsStandInWhenTheSdkHasNone()
        {
            var real = new StubAds { Rewarded = false, Interstitial = false };
            var simulated = new StubAds();
            var ads = new AdSwitch(real, simulated);

            ads.ShowRewarded(AdPlacement.Booster, _ => { });
            ads.ShowInterstitial(() => { });

            Assert.That(simulated.Calls, Is.EqualTo(new[] { "rewarded", "interstitial" }));
        }

        [Test]
        public void WithoutAdsTheOffersAreOffAndCallbacksStillRun()
        {
            foreach (var ads in new[] { new AdSwitch(null, null), new AdSwitch(new StubAds { Rewarded = false, Interstitial = false }, null) })
            {
                bool? watched = null;
                var closed = false;
                ads.ShowRewarded(AdPlacement.FreeCoins, w => watched = w);
                ads.ShowInterstitial(() => closed = true);
                Assert.That(ads.RewardedReady, Is.False);
                Assert.That(watched, Is.False);
                Assert.That(closed, Is.True);
                Assert.That(ads.BannerHeight, Is.Zero);
            }
        }

        [Test]
        public void NoAdStartsOverOneShowing()
        {
            var real = new StubAds { Showing = true };
            var ads = new AdSwitch(real, new StubAds());
            bool? watched = null;
            ads.ShowRewarded(AdPlacement.Continue, w => watched = w);
            Assert.That(watched, Is.False);
            Assert.That(ads.RewardedReady, Is.False);
        }

        [Test]
        public void TheBannerComesFromTheSdkWhenThereIsOne()
        {
            var real = new StubAds();
            var simulated = new StubAds();
            new AdSwitch(real, simulated).SetBanner(true);
            Assert.That(real.Banner && !simulated.Banner, Is.True);

            var onlySimulated = new StubAds();
            var ads = new AdSwitch(null, onlySimulated);
            ads.SetBanner(true);
            Assert.That(ads.BannerHeight, Is.EqualTo(120));
            ads.SetBanner(false);
            Assert.That(ads.BannerHeight, Is.Zero);
        }

        [Test]
        public void ShownAndPrivacyChoicesComeFromTheSdk()
        {
            var real = new StubAds { Privacy = true };
            var ads = new AdSwitch(real, new StubAds());
            var shown = new List<AdPlacement>();
            ads.Shown += shown.Add;
            ads.ShowRewarded(AdPlacement.FreeCapsule, _ => { });
            ads.ShowPrivacyChoices(() => { });
            Assert.That(shown, Is.EqualTo(new[] { AdPlacement.FreeCapsule }));
            Assert.That(real.Calls, Does.Contain("privacy"));
            Assert.That(new AdSwitch(null, new StubAds { Privacy = true }).HasPrivacyChoices, Is.False);
        }

        [Test]
        public void DoNotSellFollowsTheSdkAndReachesEveryAdService()
        {
            var real = new StubAds();
            var simulated = new StubAds { DoNotSellShown = true };
            var ads = new AdSwitch(real, simulated);
            Assert.That(ads.HasDoNotSell, Is.False, "the SDK says where it applies");
            real.DoNotSellShown = true;
            Assert.That(ads.HasDoNotSell);
            ads.SetDoNotSell(true);
            Assert.That((real.DoNotSell, simulated.DoNotSell), Is.EqualTo(((bool?)true, (bool?)true)));
            Assert.That(new AdSwitch(null, simulated).HasDoNotSell, "test builds without the SDK show the row");
            Assert.That(new AdSwitch(null, null).HasDoNotSell, Is.False);
        }

        [Test]
        public void RevenueComesOnlyFromTheSdk()
        {
            var real = new StubAds();
            var simulated = new StubAds();
            var ads = new AdSwitch(real, simulated);
            var paid = new List<AdRevenue>();
            ads.Paid += paid.Add;
            real.Pay(new AdRevenue(AdFormat.Banner, "AppLovin", 0.0012, "exact"));
            simulated.Pay(new AdRevenue(AdFormat.Rewarded, "Simulated", 1, "exact"));
            Assert.That(paid.Select(p => p.Usd), Is.EqualTo(new[] { 0.0012 }));
        }

        [Test]
        public void RevenueWithoutAFigureIsNotReal()
        {
            Assert.That(new AdRevenue(AdFormat.Rewarded, "AppLovin", 0.01, "exact").Valid);
            Assert.That(new AdRevenue(AdFormat.Rewarded, "AppLovin", -1, "exact").Valid, Is.False, "MAX's -1 means no figure");
            Assert.That(new AdRevenue(AdFormat.Rewarded, "AppLovin", 0, "exact").Valid, Is.False);
            Assert.That(new AdRevenue(AdFormat.Rewarded, "AppLovin", double.NaN, "exact").Valid, Is.False);
            var blank = new AdRevenue(AdFormat.Interstitial, null, 0.01, "");
            Assert.That((blank.Network, blank.Precision), Is.EqualTo(("unknown", "unknown")));
        }

        [Test]
        public void TheBannerShowsFromLevelTenWithoutNoAds()
        {
            Assert.That(AdRules.Banner(9, false), Is.False);
            Assert.That(AdRules.Banner(10, false), Is.True);
            Assert.That(AdRules.Banner(40, true), Is.False);
        }
    }
}
