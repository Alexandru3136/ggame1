using System;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        // Leaving the game puts today's reminders on the phone (if Settings allow them); coming back takes them off.
        private void Remind(bool leaving)
        {
            var phone = Notifications.Real;
            if (phone == null || profile == null) return;
            profile.Missions.Roll(profile.Now);
            var missionsLeft = Missions.Open(profile.Reached) ? profile.Missions.Left : 0;
            phone.Replace(leaving && profile.Reminders
                ? Reminders.Plan(profile.Reached, profile.DailyDay, profile.DailyWeekDay, profile.Now, missionsLeft)
                : Array.Empty<Reminder>());
        }

        // The first daily gift is a good moment to ask the phone to allow reminders; the game asks once.
        private void AskForReminders()
        {
            if (Notifications.Real == null || profile.RemindersAsked || !profile.Reminders) return;
            profile.RemindersAsked = true;
            Notifications.Real.Ask();
        }
    }
}
