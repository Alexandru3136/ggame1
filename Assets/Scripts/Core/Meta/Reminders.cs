using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>A phone notification to show at a local time, by <see cref="IReminderService"/>.</summary>
    public readonly struct Reminder
    {
        public Reminder(int id, DateTime when, string title, string text)
        {
            Id = id;
            When = when;
            Title = title;
            Text = text;
        }

        public int Id { get; }
        public DateTime When { get; }
        public string Title { get; }
        public string Text { get; }
    }

    /// <summary>Shows reminders on the phone; the game has none without the notifications package.</summary>
    public interface IReminderService
    {
        /// <summary>Asks the player to allow notifications (Android 13 and later, iOS); once is enough.</summary>
        void Ask();

        /// <summary>Takes every reminder off the phone, scheduled or shown, and schedules <paramref name="reminders"/>.</summary>
        void Replace(IReadOnlyList<Reminder> reminders);
    }

    /// <summary>
    /// The reminders the game leaves on the phone when the player puts it away, all at
    /// <see cref="Hour"/> local time: the daily gift (from <see cref="DailyReward.FirstLevel"/>), today
    /// if it still waits and the hour has not come, else tomorrow, with that day's coins; and a nudge
    /// after <see cref="ComebackDays"/> days away. When today's missions are not all done and the hour
    /// has not come, they get the evening instead, unless the gift already has it: one note at a time.
    /// Coming back takes them all off again.
    /// </summary>
    public static class Reminders
    {
        public const int Hour = 18, ComebackDays = 3, GiftId = 1, ComebackId = 2, MissionsId = 3;

        /// <param name="missionsLeft">Today's missions not done yet; 0 before they open.</param>
        public static IReadOnlyList<Reminder> Plan(int reached, string dailyDay, int dailyWeekDay, DateTime localNow, int missionsLeft = 0)
        {
            var plan = new List<Reminder>();
            var today = localNow.Date.AddHours(Hour);
            if (reached >= DailyReward.FirstLevel)
            {
                var when = DailyReward.Waiting(reached, dailyDay, localNow) && localNow < today ? today : today.AddDays(1);
                var day = DailyReward.Today(dailyDay, dailyWeekDay, when);
                plan.Add(new Reminder(GiftId, when, Texts.GiftReminderTitle, Texts.GiftReminderText(day, DailyReward.Gift(day).Coins)));
            }
            if (missionsLeft > 0 && localNow < today && plan.TrueForAll(r => r.When != today))
                plan.Add(new Reminder(MissionsId, today, Texts.MissionsReminderTitle, Texts.MissionsReminderText(missionsLeft)));
            if (reached > 1)
                plan.Add(new Reminder(ComebackId, today.AddDays(ComebackDays), Texts.ComebackTitle, Texts.ComebackText(reached)));
            return plan;
        }
    }
}
