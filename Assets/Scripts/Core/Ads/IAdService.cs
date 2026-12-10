using System;

namespace CatConveyor.Core
{
    /// <summary>Where an ad is shown; also its analytics name (see <see cref="Ads.Name"/>).</summary>
    public enum AdPlacement { Continue, Booster, FreeCapsule, Interstitial, FreeCoins }

    /// <summary>
    /// The one seam between the game and an ad mediation SDK. Calls are asynchronous, as in every
    /// SDK: the callback runs when the ad closes. The prototype uses a simulated service; the
    /// chosen SDK (AppLovin MAX or LevelPlay) gets its own implementation later.
    /// </summary>
    public interface IAdService
    {
        /// <summary>False while no rewarded ad is loaded (no fill, offline): hide or grey out the offer.</summary>
        bool RewardedReady { get; }

        /// <summary>True while an ad covers the screen; the game pauses.</summary>
        bool Showing { get; }

        /// <summary>Shows a rewarded ad; <paramref name="done"/> gets true only if the player watched it to the end.</summary>
        void ShowRewarded(AdPlacement placement, Action<bool> done);

        /// <summary>Shows an interstitial; <paramref name="done"/> runs when it closes, or at once if none is loaded.</summary>
        void ShowInterstitial(Action done);
    }

    public static class Ads
    {
        public static string Name(AdPlacement placement)
        {
            switch (placement)
            {
                case AdPlacement.Continue: return "continue";
                case AdPlacement.Booster: return "booster";
                case AdPlacement.FreeCapsule: return "free_capsule";
                case AdPlacement.Interstitial: return "interstitial";
                case AdPlacement.FreeCoins: return "free_coins";
                default: throw new ArgumentOutOfRangeException(nameof(placement));
            }
        }
    }
}
