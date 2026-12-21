using System;
using System.Globalization;

namespace CatConveyor.Core
{
    /// <summary>When ads may be shown, per the GDD's monetization rules; the numbers are defaults, tuned remotely (<see cref="Tuning"/>).</summary>
    public static class AdRules
    {
        public static int InterstitialEvery => Tuning.Current.InterstitialEvery;
        public static int NoInterstitialsUpTo => Tuning.Current.NoInterstitialsUpTo;
        public static int BannerFrom => Tuning.Current.BannerFrom;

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

        /// <summary>
        /// One free capsule per calendar day, unlocked by a rewarded ad. A day saved after today means
        /// the clock was turned back, so nothing is free again until today catches up with it.
        /// </summary>
        public static bool FreeCapsuleAvailable(string lastFreeCapsuleDay, DateTime localNow) =>
            lastFreeCapsuleDay != Day(localNow) && !AheadOf(lastFreeCapsuleDay, localNow);

        /// <summary>Whether a saved day comes after today: the phone's clock was turned back since.</summary>
        public static bool AheadOf(string day, DateTime localNow) =>
            DateTime.TryParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var saved)
            && saved > localNow.Date;
    }
}
