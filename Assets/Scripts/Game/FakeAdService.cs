using System;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// A simulated ad network for the prototype, shown by <see cref="AdCard"/> with a countdown. A rewarded ad
    /// can be watched to the end (reward) or closed early (no reward), so both paths can be tried
    /// in the Editor. Set <see cref="Fill"/> to false to try the no-fill case.
    /// </summary>
    public sealed class FakeAdService : IAdService
    {
        public const float Seconds = 3f;

        private Action<bool> rewardedDone;
        private Action interstitialDone;
        private float left;

        /// <summary>Raised when an ad starts, for analytics.</summary>
        public event Action<AdPlacement> Shown;

        /// <summary>Whether the network has an ad to show.</summary>
        public bool Fill { get; set; } = true;

        public bool RewardedReady => Fill && !Showing;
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
