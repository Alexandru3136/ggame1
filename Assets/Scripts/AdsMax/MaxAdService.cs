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
    /// It runs only when the build has ad units (<see cref="MaxAdUnits"/>); MAX asks for consent
    /// (Google's form in the EU, App Tracking Transparency on iOS) before its first ad. A failed
    /// load is retried after 2, 4, 8 … up to 64 seconds. Each impression's revenue goes to
    /// <see cref="Paid"/> (ILRD), for analytics.
    /// </summary>
    public sealed class MaxAdService : IAdService
    {
        private readonly MaxAdUnits units;
        private bool started, bannerWanted, bannerCreated, bannerLoaded, earned;
        private int rewardedTries, interstitialTries;
        private Action<bool> rewardedDone;
        private Action interstitialDone;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            var units = MaxAdUnits.Load();
            if (units != null) AdNetwork.Real = doNotSell => new MaxAdService(units, doNotSell);
        }

        private MaxAdService(MaxAdUnits units, bool? doNotSell)
        {
            this.units = units;
            if (doNotSell is bool chosen) // Before the SDK starts, so its first ads follow it.
            {
                MaxSdk.SetDoNotSell(chosen);
                Debug.Log($"Ads: do not sell {chosen}.");
            }
            MaxSdkCallbacks.OnSdkInitializedEvent += Started;
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += (_, __) => rewardedTries = 0;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += (_, error) => Retry(() => MaxSdk.LoadRewardedAd(units.rewarded), ++rewardedTries, error);
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += (_, __, ___) => earned = true;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += (_, __) => RewardedClosed(earned);
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += (_, error, __) => RewardedClosed(false);
            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += (_, __) => interstitialTries = 0;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += (_, error) => Retry(() => MaxSdk.LoadInterstitial(units.interstitial), ++interstitialTries, error);
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += (_, __) => InterstitialClosed();
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += (_, error, __) => InterstitialClosed();
            MaxSdkCallbacks.Banner.OnAdLoadedEvent += (_, __) => bannerLoaded = true;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += (_, info) => Revenue(AdFormat.Rewarded, info);
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += (_, info) => Revenue(AdFormat.Interstitial, info);
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += (_, info) => Revenue(AdFormat.Banner, info);
            MaxSdk.InitializeSdk();
        }

        public event Action<AdPlacement> Shown;

        public event Action<AdRevenue> Paid;

        public bool RewardedReady => started && !Showing && MaxSdk.IsRewardedAdReady(units.rewarded);

        public bool InterstitialReady => started && !Showing && MaxSdk.IsInterstitialReady(units.interstitial);

        public bool Showing => rewardedDone != null || interstitialDone != null;

        public void ShowRewarded(AdPlacement placement, Action<bool> done)
        {
            if (!RewardedReady)
            {
                done(false);
                return;
            }
            earned = false;
            rewardedDone = done;
            Shown?.Invoke(placement);
            MaxSdk.ShowRewardedAd(units.rewarded, Ads.Name(placement));
        }

        public void ShowInterstitial(Action done)
        {
            if (!InterstitialReady)
            {
                done();
                return;
            }
            interstitialDone = done;
            Shown?.Invoke(AdPlacement.Interstitial);
            MaxSdk.ShowInterstitial(units.interstitial, Ads.Name(AdPlacement.Interstitial));
        }

        public void SetBanner(bool wanted)
        {
            if (wanted == bannerWanted) return;
            bannerWanted = wanted;
            if (started) ShowBanner();
        }

        public float BannerHeight =>
            bannerWanted && bannerLoaded ? MaxSdkUtils.GetAdaptiveBannerHeight() * MaxSdkUtils.GetScreenDensity() : 0;

        public bool HasPrivacyChoices =>
            started && MaxSdk.CmpService.HasSupportedCmp
            && MaxSdk.GetSdkConfiguration().ConsentFlowUserGeography == MaxSdkBase.ConsentFlowUserGeography.Gdpr;

        public void ShowPrivacyChoices(Action done) => MaxSdk.CmpService.ShowCmpForExistingUser(_ => done());

        // MAX tells only GDPR or not; the US states are among the rest.
        public bool HasDoNotSell =>
            started && MaxSdk.GetSdkConfiguration().ConsentFlowUserGeography != MaxSdkBase.ConsentFlowUserGeography.Gdpr;

        public void SetDoNotSell(bool on) => MaxSdk.SetDoNotSell(on);

        private void Started(MaxSdkBase.SdkConfiguration configuration)
        {
            started = true;
            Debug.Log($"Ads: MAX started, country {configuration.CountryCode}, geography {configuration.ConsentFlowUserGeography}.");
            MaxSdk.LoadRewardedAd(units.rewarded);
            MaxSdk.LoadInterstitial(units.interstitial);
            ShowBanner();
        }

        private void ShowBanner()
        {
            if (!bannerWanted)
            {
                if (bannerCreated) MaxSdk.HideBanner(units.banner);
                return;
            }
            if (!bannerCreated)
            {
                bannerCreated = true;
                MaxSdk.CreateBanner(units.banner, new MaxSdkBase.AdViewConfiguration(MaxSdkBase.AdViewPosition.BottomCenter));
                MaxSdk.SetBannerBackgroundColor(units.banner, Palette.Sky);
            }
            MaxSdk.ShowBanner(units.banner);
        }

        private void RewardedClosed(bool watched)
        {
            var done = rewardedDone;
            rewardedDone = null;
            MaxSdk.LoadRewardedAd(units.rewarded);
            done?.Invoke(watched);
        }

        private void InterstitialClosed()
        {
            var done = interstitialDone;
            interstitialDone = null;
            MaxSdk.LoadInterstitial(units.interstitial);
            done?.Invoke();
        }

        // MAX reports -1 when it has no figure; those are left out.
        private void Revenue(AdFormat format, MaxSdkBase.AdInfo info)
        {
            var paid = new AdRevenue(format, info.NetworkName, info.Revenue, info.RevenuePrecision);
            if (paid.Valid) Paid?.Invoke(paid);
        }

        private static async void Retry(Action load, int tries, MaxSdkBase.ErrorInfo error)
        {
            var seconds = Math.Min(64, 1 << Math.Min(tries, 6));
            Debug.Log($"Ads: load failed ({error.Code} {error.Message}), again in {seconds} s.");
            await Task.Delay(TimeSpan.FromSeconds(seconds));
            load();
        }
    }
}
#endif
