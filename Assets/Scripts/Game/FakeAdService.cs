using System;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// A simulated ad network for the prototype: a full-screen panel with a countdown. A rewarded ad
    /// can be watched to the end (reward) or closed early (no reward), so both paths can be tried
    /// in the Editor. Set <see cref="Fill"/> to false to try the no-fill case.
    /// </summary>
    public sealed class FakeAdService : IAdService
    {
        public const float Seconds = 3f;

        private Action<bool> rewardedDone;
        private Action interstitialDone;
        private AdPlacement placement;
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

        /// <summary>Draws the ad over everything; call last in OnGUI.</summary>
        public void Draw()
        {
            if (!Showing) return;
            var u = Mathf.Max(1f, Screen.height / 800f);
            GUI.skin.label.fontSize = GUI.skin.button.fontSize = Mathf.RoundToInt(18 * u); // The HUD no longer sets it.
            var screen = new Rect(0, 0, Screen.width, Screen.height);
            GUI.Box(screen, "");
            GUI.Box(screen, "");
            var text = new Rect(16 * u, Screen.height / 2f - 80 * u, Screen.width - 32 * u, 30 * u);
            GUI.Label(text, $"Reclamă simulată ({Ads.Name(placement)})");
            var button = new Rect(Screen.width / 2f - 140 * u, Screen.height / 2f - 20 * u, 280 * u, 44 * u);
            if (left > 0)
            {
                GUI.Label(new Rect(text.x, text.y + 30 * u, text.width, text.height), $"Se termină în {Mathf.CeilToInt(left)} s");
                if (rewardedDone != null && GUI.Button(new Rect(button.x, button.y + 60 * u, button.width, button.height), "Închide (fără recompensă)"))
                    Finish(false);
                return;
            }
            if (GUI.Button(button, rewardedDone != null ? "Închide (primești recompensa)" : "Închide")) Finish(true);
        }

        private void Start(AdPlacement where)
        {
            placement = where;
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
