using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        // Next on the won card: the interstitial when one is due, else the store's rating card now and then.
        private void NextLevel()
        {
            if (OnDaily)
            {
                Load(profile.Reached); // Back to the player's own level, with no ad.
                return;
            }
            var next = level.Number + 1;
            var ad = AdRules.InterstitialAfterWin(level.Number, profile.NoAds);
            if (ReviewAsk.Due(level.Number, profile.WinStreak, ad, Application.version, profile.ReviewAskedIn))
            {
                profile.ReviewAskedIn = Application.version;
                Persist();
                StoreReview.Request();
            }
            if (ad) ads.ShowInterstitial(() => Load(next));
            else Load(next);
        }
    }
}
