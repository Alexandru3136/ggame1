using System;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// A simulated ad network for test builds, shown by <see cref="AdCard"/> with a countdown. A rewarded ad
    /// can be watched to the end (reward) or closed early (no reward), so both paths can be tried
    /// in the Editor. Set <see cref="Fill"/> to false to try the no-fill case. Its banner is a grey
    /// strip as tall as a phone banner (50 dp), drawn by <see cref="ScreenHost"/>.
    /// </summary>
    public sealed class FakeAdService : IAdService
    {
        public const float Seconds = 3f, BannerDp = 50f;

        private Action<bool> rewardedDone;
        private Action interstitialDone;
        private float left;

        /// <summary>Raised when an ad starts, for analytics.</summary>
        public event Action<AdPlacement> Shown;

        /// <summary>Simulated ads earn nothing.</summary>
        public event Action<AdRevenue> Paid { add { } remove { } }

        /// <summary>Whether the network has an ad to show.</summary>
        public bool Fill { get; set; } = true;

        public bool RewardedReady => Fill && !Showing;
        public bool InterstitialReady => Fill && !Showing;
        public bool HasPrivacyChoices => false;

        /// <summary>Whether the simulated banner is asked for.</summary>
        public bool Banner { get; private set; }

        public float BannerHeight => Banner ? BannerDp * (Screen.dpi > 0 ? Screen.dpi : 420) / 160 : 0;

        public void SetBanner(bool wanted) => Banner = wanted;

        public void ShowPrivacyChoices(Action done) => done();

        /// <summary>Shown in test builds so the Settings row can be checked; nothing to tell.</summary>
        public bool HasDoNotSell => true;

        public void SetDoNotSell(bool on) => Debug.Log($"Ads (simulated): do not sell {on}.");
        public bool Showing => rewardedDone != null || interstitialDone != null;

        public void ShowRewarded(AdPlacement where, Action<bool> done)
        {
            if (!RewardedReady)
            {
                done(false);
                return;
            }
            Start(where);
            rewardedDone = done;
        }

        public void ShowInterstitial(Action done)
        {
            if (!Fill || Showing)
            {
                done();
                return;
            }
            Start(AdPlacement.Interstitial);
            interstitialDone = done;
        }

        /// <summary>Counts down in real time; call from Update.</summary>
        public void Tick(float unscaledSeconds) => left = Mathf.Max(0, left - unscaledSeconds);

        /// <summary>Whether the ad playing pays a reward when watched to the end.</summary>
        public bool Rewarded => rewardedDone != null;

        /// <summary>Seconds until the ad playing can be closed with its reward.</summary>
        public float SecondsLeft => left;

        /// <summary>Closes the ad playing: with the reward once it ran out, without it before.</summary>
        public void Close()
        {
            if (Showing && (left <= 0 || Rewarded)) Finish(left <= 0);
        }

        private void Start(AdPlacement where)
        {
            left = Seconds;
            Shown?.Invoke(where);
        }

        private void Finish(bool rewarded)
        {
            var rewardedCallback = rewardedDone;
            var interstitialCallback = interstitialDone;
            rewardedDone = null;
            interstitialDone = null;
            rewardedCallback?.Invoke(rewarded);
            interstitialCallback?.Invoke();
        }
    }
}
