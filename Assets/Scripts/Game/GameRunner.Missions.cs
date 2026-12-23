using CatConveyor.Core;
using CatConveyor.Machine;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        private MissionsScreen missionsScreen;
        private MachineDriver helpedIn; // The level a booster or a Continue was used in: winning it is not unaided.

        // The daily missions, the paw week and the season festivals: their screen, opened from the top bar,
        // and what counts towards them.
        private void SetUpMissions()
        {
            profile.Festival.Roll(profile.Now);
            missionsScreen = new MissionsScreen(profile, faces, screens.Toast);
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
                analytics.Log(Analytics.FestPrize(profile.Festival.Fest, step, profile.Festival.Points));
                feedback.Buzz(Haptic.Success, profile);
                if (prize.Gift != Accessory.None) Dress();
                Persist();
            };
            hud.BoosterUsed += name =>
            {
                helpedIn = driver;
                if (!name.StartsWith("continue")) Count(MissionKind.UseBoosters);
            };
            SetUpDailyLevel();
            capsuleScreen.Opened += _ => Count(MissionKind.OpenCapsules);
        }

        // A game event's share: a filled basket, its color, its dressed cats and its combo; a special crate opened;
        // a won level (a hard one, or one won without help, twice over).
        private void CountMissions(GameEvent e)
        {
            if (e.Type == GameEventType.CrateOpened && e.Special) Count(MissionKind.SpecialCrates);
            else if (e.Type == GameEventType.BasketCleared)
            {
                Count(MissionKind.FillBaskets);
                if (e.Color is Coat color)
                {
                    Count(MissionKind.FillColor, 1, color);
                    if (profile.Wardrobe.WornOn(color) != Accessory.None) Count(MissionKind.DressedCats, e.Holes);
                }
                if (e.Combo > 1) Count(MissionKind.Combo, e.Combo);
            }
            else if (e.Type == GameEventType.Won)
            {
                Count(MissionKind.WinLevels);
                if (level.Tier == LevelTier.Hard || level.Tier == LevelTier.SuperHard) Count(MissionKind.WinHard);
                if (helpedIn != driver) Count(MissionKind.WinUnaided);
                CountPaws(level.Tier);
            }
        }

        // Paws for a won level, and points in a season festival, once missions are open; a prize
        // that became ready is told.
        private void CountPaws(LevelTier tier)
        {
            if (!Missions.Open(profile.Reached)) return;
            profile.PawWeek.Roll(profile.Now);
            if (profile.PawWeek.Add(PawWeek.Paws(tier))) screens.Toast(Texts.PawPrizeReady);
            profile.Festival.Roll(profile.Now);
            if (profile.Festival.Add(Festivals.Points(tier))) screens.Toast(Texts.FestPrizeReady(profile.Festival.Fest));
        }

        // Counts towards today's missions, once they are open; a finished one is told and logged.
        // Saved with the next save (a won level, a booster, a capsule or leaving the game).
        private void Count(MissionKind kind, int amount = 1, Coat? color = null)
        {
            if (!Missions.Open(profile.Reached)) return;
            profile.RollMissions();
            foreach (var mission in profile.Missions.Count(kind, amount, color))
            {
                screens.Toast(Texts.MissionDone(Texts.Mission(mission)));
                analytics.Log(Analytics.MissionDone(mission));
            }
        }
    }
}
