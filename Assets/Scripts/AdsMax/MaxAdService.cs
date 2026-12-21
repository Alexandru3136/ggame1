#if APPLOVIN_MAX
using System;
using System.Threading.Tasks;
using CatConveyor.Core;
using CatConveyor.Game;
using UnityEngine;

namespace CatConveyor.AdsMax
{
    /// <summary>
    /// Rewarded ads, interstitials and the bottom banner through AppLovin MAX, compiled only with the
    /// MAX package (the APPLOVIN_MAX define, which CiBuild adds when the package is installed). It
    /// stays out of the assembly definitions so it sees the package's scripts whatever their assembly.
    /// <see cref="AdFlow"/> decides; this passes MAX's callbacks to it and its requests to MAX. It runs
    /// only when the build has ad units (<see cref="MaxAdUnits"/>); MAX asks for consent (Google's
    /// form in the EU, App Tracking Transparency on iOS) before its first ad.
    /// </summary>
    public sealed class MaxAdService : IAdSdk
    {
        private readonly MaxAdUnits units;
        private readonly AdFlow flow;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            var units = MaxAdUnits.Load();
            if (units != null) AdNetwork.Real = doNotSell => new MaxAdService(units, doNotSell).flow;
        }

        private MaxAdService(MaxAdUnits units, bool? doNotSell)
        {
            this.units = units;
            flow = new AdFlow(this);
            if (doNotSell is bool chosen) // Before the SDK starts, so its first ads follow it.
            {
                MaxSdk.SetDoNotSell(chosen);
                Debug.Log($"Ads: do not sell {chosen}.");
            }
            MaxSdkCallbacks.OnSdkInitializedEvent += configuration =>
            {
                Debug.Log($"Ads: MAX started, country {configuration.CountryCode}, geography {configuration.ConsentFlowUserGeography}.");
                flow.Started();
            };
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += (_, __) => flow.RewardedLoaded();
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += (_, error) => flow.RewardedLoadFailed($"{error.Code} {error.Message}");
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += (_, __, ___) => flow.Earned();
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += (_, __) => flow.RewardedClosed(true);
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += (_, error, __) => flow.RewardedClosed(false);
            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += (_, __) => flow.InterstitialLoaded();
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += (_, error) => flow.InterstitialLoadFailed($"{error.Code} {error.Message}");
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += (_, __) => flow.InterstitialClosed();
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += (_, error, __) => flow.InterstitialClosed();
            MaxSdkCallbacks.Banner.OnAdLoadedEvent += (_, __) => flow.BannerLoaded();
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += (_, info) => flow.Revenue(Paid(AdFormat.Rewarded, info));
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += (_, info) => flow.Revenue(Paid(AdFormat.Interstitial, info));
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += (_, info) => flow.Revenue(Paid(AdFormat.Banner, info));
            MaxSdk.InitializeSdk();
        }

        public bool RewardedLoaded => MaxSdk.IsRewardedAdReady(units.rewarded);
        public bool InterstitialLoaded => MaxSdk.IsInterstitialReady(units.interstitial);
        public void LoadRewarded() => MaxSdk.LoadRewardedAd(units.rewarded);
        public void LoadInterstitial() => MaxSdk.LoadInterstitial(units.interstitial);
        public void ShowRewarded(string placement) => MaxSdk.ShowRewardedAd(units.rewarded, placement);
        public void ShowInterstitial(string placement) => MaxSdk.ShowInterstitial(units.interstitial, placement);

        public void CreateBanner()
        {
            MaxSdk.CreateBanner(units.banner, new MaxSdkBase.AdViewConfiguration(MaxSdkBase.AdViewPosition.BottomCenter));
            MaxSdk.SetBannerBackgroundColor(units.banner, Palette.Sky);
        }

        public void ShowBanner() => MaxSdk.ShowBanner(units.banner);
        public void HideBanner() => MaxSdk.HideBanner(units.banner);
        public float BannerPixels => MaxSdkUtils.GetAdaptiveBannerHeight() * MaxSdkUtils.GetScreenDensity();
        public bool HasConsentForm => MaxSdk.CmpService.HasSupportedCmp;
        public bool Gdpr => MaxSdk.GetSdkConfiguration().ConsentFlowUserGeography == MaxSdkBase.ConsentFlowUserGeography.Gdpr;
        public void ShowConsentForm(Action done) => MaxSdk.CmpService.ShowCmpForExistingUser(_ => done());
        public void SetDoNotSell(bool on) => MaxSdk.SetDoNotSell(on);

        public async void Later(int seconds, Action then)
        {
            await Task.Delay(TimeSpan.FromSeconds(seconds));
            then();
        }

        public void Log(string message) => Debug.Log(message);

        // MAX reports -1 when it has no figure; AdFlow leaves those out.
        private static AdRevenue Paid(AdFormat format, MaxSdkBase.AdInfo info) =>
            new AdRevenue(format, info.NetworkName, info.Revenue, info.RevenuePrecision);
    }
}
#endif
