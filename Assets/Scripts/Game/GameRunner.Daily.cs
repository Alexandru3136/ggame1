using CatConveyor.Core;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        private DailyCard daily;

        // Today's gift card, when the gift waits and the card is not up or queued already: on start and on coming back to the game.
        private MetaScreen DailyGift()
        {
            profile.Missions.Roll(profile.Now); // A new day brings new missions too, for the top bar's dot.
            daily ??= new DailyCard(profile, gift =>
            {
                feedback.Buzz(Haptic.Success, profile);
                AskForReminders();
                Persist();
            });
            return daily.Waiting && !daily.IsOpen && !waiting.Contains(daily) ? daily : null;
        }
    }
}
