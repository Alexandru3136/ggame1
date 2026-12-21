using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// What an ad SDK's rewarded ads, interstitials and bottom banner do, without the SDK
    /// (<see cref="IAdSdk"/> is the SDK): nothing shows before the SDK started; a rewarded ad pays only
    /// when the SDK said the reward was earned; each closed ad loads the next; a failed load is tried
    /// again after 2, 4, 8 … up to 64 seconds; the banner is made once and then shown or hidden.
    /// Each impression's revenue goes to <see cref="Paid"/>, when the SDK has a figure.
    /// </summary>
    public sealed class AdFlow : IAdService
    {
        private readonly IAdSdk sdk;
        private bool started, bannerWanted, bannerCreated, bannerLoaded, earned;
        private int rewardedTries, interstitialTries;
        private Action<bool> rewardedDone;
        private Action interstitialDone;

        public AdFlow(IAdSdk sdk) => this.sdk = sdk;

        public event Action<AdPlacement> Shown;
        public event Action<AdRevenue> Paid;

        public bool RewardedReady => started && !Showing && sdk.RewardedLoaded;
        public bool InterstitialReady => started && !Showing && sdk.InterstitialLoaded;
        public bool Showing => rewardedDone != null || interstitialDone != null;

        public float BannerHeight => bannerWanted && bannerLoaded ? sdk.BannerPixels : 0;

        public bool HasPrivacyChoices => started && sdk.HasConsentForm && sdk.Gdpr;

        // The SDK tells only GDPR or not; the US states are among the rest.
        public bool HasDoNotSell => started && !sdk.Gdpr;

        /// <summary>Seconds before the <paramref name="tries"/>th try again of a failed load (from 1).</summary>
        public static int RetrySeconds(int tries) => Math.Min(64, 1 << Math.Min(Math.Max(1, tries), 6));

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
            sdk.ShowRewarded(Ads.Name(placement));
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
            sdk.ShowInterstitial(Ads.Name(AdPlacement.Interstitial));
        }

        public void SetBanner(bool wanted)
        {
            if (wanted == bannerWanted) return;
            bannerWanted = wanted;
            if (started) Banner();
        }

        public void ShowPrivacyChoices(Action done) => sdk.ShowConsentForm(done);

        public void SetDoNotSell(bool on) => sdk.SetDoNotSell(on);

        /// <summary>The SDK started: the first ads load, and the banner shows if it is wanted.</summary>
        public void Started()
        {
            started = true;
            sdk.LoadRewarded();
            sdk.LoadInterstitial();
            Banner();
        }

        public void RewardedLoaded() => rewardedTries = 0;

        public void RewardedLoadFailed(string error) => Retry(sdk.LoadRewarded, ++rewardedTries, error);

        /// <summary>The player watched long enough for the reward.</summary>
        public void Earned() => earned = true;

        /// <summary>The rewarded ad closed, or did not show: it pays if the reward was earned.</summary>
        public void RewardedClosed(bool shown)
        {
            var done = rewardedDone;
            rewardedDone = null;
            sdk.LoadRewarded();
            done?.Invoke(shown && earned);
        }

        public void InterstitialLoaded() => interstitialTries = 0;

        public void InterstitialLoadFailed(string error) => Retry(sdk.LoadInterstitial, ++interstitialTries, error);

        /// <summary>The interstitial closed, or did not show.</summary>
        public void InterstitialClosed()
        {
            var done = interstitialDone;
            interstitialDone = null;
            sdk.LoadInterstitial();
            done?.Invoke();
        }

        public void BannerLoaded() => bannerLoaded = true;

        /// <summary>An impression's revenue; one without a figure is left out.</summary>
        public void Revenue(AdRevenue paid)
        {
            if (paid.Valid) Paid?.Invoke(paid);
        }

        private void Banner()
        {
            if (!bannerWanted)
            {
                if (bannerCreated) sdk.HideBanner();
                return;
            }
            if (!bannerCreated)
            {
                bannerCreated = true;
                sdk.CreateBanner();
            }
            sdk.ShowBanner();
        }

        private void Retry(Action load, int tries, string error)
        {
            var seconds = RetrySeconds(tries);
            sdk.Log($"Ads: load failed ({error}), again in {seconds} s.");
            sdk.Later(seconds, load);
        }
    }

    /// <summary>What <see cref="AdFlow"/> asks of an ad SDK.</summary>
    public interface IAdSdk
    {
        bool RewardedLoaded { get; }
        bool InterstitialLoaded { get; }
        void LoadRewarded();
        void LoadInterstitial();
        void ShowRewarded(string placement);
        void ShowInterstitial(string placement);
        void CreateBanner();
        void ShowBanner();
        void HideBanner();

        /// <summary>The banner's height in pixels.</summary>
        float BannerPixels { get; }

        /// <summary>The SDK has a consent form for the player's region.</summary>
        bool HasConsentForm { get; }

        /// <summary>The player is where GDPR applies.</summary>
        bool Gdpr { get; }

        void ShowConsentForm(Action done);
        void SetDoNotSell(bool on);

        /// <summary>Runs <paramref name="then"/> on the main thread after <paramref name="seconds"/>.</summary>
        void Later(int seconds, Action then);

        void Log(string message);
    }
}
