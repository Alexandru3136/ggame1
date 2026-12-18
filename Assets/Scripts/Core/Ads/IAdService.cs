using System;

namespace CatConveyor.Core
{
    /// <summary>Where an ad is shown; also its analytics name (see <see cref="Ads.Name"/>).</summary>
    public enum AdPlacement { Continue, Booster, FreeCapsule, Interstitial, FreeCoins }

    /// <summary>
    /// The one seam between the game and an ad mediation SDK (AppLovin MAX). Calls are
    /// asynchronous, as in every SDK: the callback runs when the ad closes. Test builds also have a
    /// simulated service; <see cref="AdSwitch"/> picks between them.
    /// </summary>
    public interface IAdService
    {
        /// <summary>Raised when an ad starts, for analytics.</summary>
        event Action<AdPlacement> Shown;

        /// <summary>Raised for each impression the SDK reports revenue for (<see cref="AdRevenue"/>); never by simulated ads.</summary>
        event Action<AdRevenue> Paid;

        /// <summary>False while no rewarded ad is loaded (no fill, offline): hide or grey out the offer.</summary>
        bool RewardedReady { get; }

        /// <summary>False while no interstitial is loaded; <see cref="ShowInterstitial"/> then just calls back.</summary>
        bool InterstitialReady { get; }

        /// <summary>True while an ad covers the screen; the game pauses.</summary>
        bool Showing { get; }

        /// <summary>Shows a rewarded ad; <paramref name="done"/> gets true only if the player watched it to the end.</summary>
        void ShowRewarded(AdPlacement placement, Action<bool> done);

        /// <summary>Shows an interstitial; <paramref name="done"/> runs when it closes, or at once if none is loaded.</summary>
        void ShowInterstitial(Action done);

        /// <summary>Asks for the bottom banner to be shown or hidden; it shows once one is loaded.</summary>
        void SetBanner(bool wanted);

        /// <summary>The banner's height in screen pixels while one is on screen, else 0; the game is drawn above it.</summary>
        float BannerHeight { get; }

        /// <summary>True where the player can change their ad privacy choices (the GDPR form in the EU).</summary>
        bool HasPrivacyChoices { get; }

        /// <summary>Shows the privacy choices form again; <paramref name="done"/> runs when it closes.</summary>
        void ShowPrivacyChoices(Action done);

        /// <summary>True where Settings offers "do not sell or share my data" (US-state privacy laws): outside the GDPR regions.</summary>
        bool HasDoNotSell { get; }

        /// <summary>Tells the ad networks not to sell or share the player's data for ads (or that they may again).</summary>
        void SetDoNotSell(bool on);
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
