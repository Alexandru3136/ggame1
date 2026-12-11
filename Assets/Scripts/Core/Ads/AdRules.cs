using System;
using System.Globalization;

namespace CatConveyor.Core
{
    /// <summary>When ads may be shown, per the GDD's monetization rules.</summary>
    public static class AdRules
    {
        public const int InterstitialEvery = 3, NoInterstitialsUpTo = 5, BannerFrom = 10;

        /// <summary>
        /// An interstitial after every 3rd level won, never in the first 5 levels, and never for a
        /// player who bought No Ads. Counted by level number, so retrying a level never adds one.
        /// </summary>
        public static bool InterstitialAfterWin(int level, bool noAds) =>
            !noAds && level > NoInterstitialsUpTo && level % InterstitialEvery == 0;

        /// <summary>The bottom banner shows from level 10, while playing, never for a player who bought No Ads.</summary>
        public static bool Banner(int level, bool noAds) => !noAds && level >= BannerFrom;

        /// <summary>The calendar day a free capsule was taken on, as saved (yyyy-MM-dd, local time).</summary>
        public static string Day(DateTime localNow) => localNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        /// <summary>One free capsule per calendar day, unlocked by a rewarded ad.</summary>
        public static bool FreeCapsuleAvailable(string lastFreeCapsuleDay, DateTime localNow) =>
            lastFreeCapsuleDay != Day(localNow);
    }
}
