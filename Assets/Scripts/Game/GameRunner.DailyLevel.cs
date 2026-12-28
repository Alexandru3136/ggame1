using System.Threading.Tasks;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        private Task<CatalogLevel> dailyBuild;
        private int dailyBuilt; // The number of the level being built, or built.

        // The level in play is the day's, not one of the player's own.
        private bool OnDaily => DailyLevel.Is(level.Number);

        // The level of the day, played from the missions screen, which builds it in the background as it opens.
        private void SetUpDailyLevel()
        {
            missionsScreen.OnDaily = () => OnDaily;
            missionsScreen.PlayDaily += () => Load(profile.DailyPlay.Number);
            missionsScreen.LeaveDaily += () => Load(profile.Reached);
            hud.OpenMissions += WarmDaily;
        }

        private void WarmDaily()
        {
            var log = profile.DailyPlay;
            log.Roll(profile.Now, profile.Reached);
            if (log.Day == null || log.Won || dailyBuilt == log.Number) return;
            dailyBuilt = log.Number;
            dailyBuild = Task.Run(log.Build);
        }

        // Today's level; a retry after midnight takes the new day's.
        private CatalogLevel TakeDaily()
        {
            WarmDaily();
            return dailyBuild.GetAwaiter().GetResult();
        }

        // Pays the day's bonus with the level's coins; the player's own level and the win streak stay as they were.
        private void DailyWon(int paid)
        {
            var bonus = profile.DailyPlay.Win(level.Number);
            profile.Wallet.Add(bonus);
            hud.Paid(paid + bonus, WithNotes(Texts.YarnWon(profile.Wallet.WinYarn(level.Tier))), Winners());
            analytics.Log(Analytics.DailyLevel("win", profile.DailyPlay.Like));
            Persist();
        }

        private void DailyLost()
        {
            analytics.Log(Analytics.DailyLevel("lose", profile.DailyPlay.Like));
            streakAtLoss = profile.WinStreak; // A Continue gives this back: unchanged.
        }
    }
}
