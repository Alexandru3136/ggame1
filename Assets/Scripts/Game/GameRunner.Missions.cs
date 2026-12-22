using CatConveyor.Core;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        private MissionsScreen missionsScreen;

        // The daily missions, the paw week and the winter festival: their screen, opened from the top bar,
        // and what counts towards them.
        private void SetUpMissions()
        {
            profile.Winter.Roll(profile.Now);
            missionsScreen = new MissionsScreen(profile, screens.Toast);
            hud.OpenMissions += () => Open(missionsScreen);
            missionsScreen.Claimed += booster =>
            {
                if (booster is Booster b) analytics.Log(Analytics.MissionsChest(b));
                feedback.Buzz(Haptic.Success, profile);
                Persist();
            };
            missionsScreen.PrizeTaken += step =>
            {
                analytics.Log(Analytics.PawPrize(step, profile.PawWeek.Paws));
                feedback.Buzz(Haptic.Success, profile);
                Persist();
            };
            missionsScreen.FestPrizeTaken += (step, prize) =>
            {
                analytics.Log(Analytics.WinterPrize(step, profile.Winter.Flakes));
                feedback.Buzz(Haptic.Success, profile);
                if (prize.Gift != Accessory.None) Dress();
                Persist();
            };
            hud.BoosterUsed += name => { if (!name.StartsWith("continue")) Count(MissionKind.UseBoosters); };
            capsuleScreen.Opened += _ => Count(MissionKind.OpenCapsules);
        }

        // A game event's share: a filled basket and its combo, a won level (a hard one twice over).
        private void CountMissions(GameEvent e)
        {
            if (e.Type == GameEventType.BasketCleared)
            {
                Count(MissionKind.FillBaskets);
                if (e.Combo > 1) Count(MissionKind.Combo, e.Combo);
            }
            else if (e.Type == GameEventType.Won)
            {
                Count(MissionKind.WinLevels);
                if (level.Tier == LevelTier.Hard || level.Tier == LevelTier.SuperHard) Count(MissionKind.WinHard);
                CountPaws(level.Tier);
            }
        }

        // Paws for a won level, and snowflakes in the winter festival, once missions are open; a prize
        // that became ready is told.
        private void CountPaws(LevelTier tier)
        {
            if (!Missions.Open(profile.Reached)) return;
            profile.PawWeek.Roll(profile.Now);
            if (profile.PawWeek.Add(PawWeek.Paws(tier))) screens.Toast(Texts.PawPrizeReady);
            profile.Winter.Roll(profile.Now);
            if (profile.Winter.Add(WinterFest.Flakes(tier))) screens.Toast(Texts.WinterPrizeReady);
        }

        // Counts towards today's missions, once they are open; a finished one is told and logged.
        // Saved with the next save (a won level, a booster, a capsule or leaving the game).
        private void Count(MissionKind kind, int amount = 1)
        {
            if (!Missions.Open(profile.Reached)) return;
            profile.Missions.Roll(profile.Now);
            foreach (var mission in profile.Missions.Count(kind, amount))
            {
                screens.Toast(Texts.MissionDone(Texts.Mission(mission.Kind, mission.Target)));
                analytics.Log(Analytics.MissionDone(mission));
            }
        }
    }
}
