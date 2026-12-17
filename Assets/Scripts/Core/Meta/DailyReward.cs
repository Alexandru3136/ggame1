using System;

namespace CatConveyor.Core
{
    /// <summary>One day's gift: coins, and on the last day of the week a booster too.</summary>
    public readonly struct DailyGift
    {
        public DailyGift(int coins, Booster? booster)
        {
            Coins = coins;
            Booster = booster;
        }

        public int Coins { get; }
        public Booster? Booster { get; }
    }

    /// <summary>
    /// The daily gift, once per calendar day from level <see cref="FirstLevel"/>: a week of growing
    /// coins, the seventh day with a booster, then the week starts again. A missed day starts it again
    /// too. A level pays about 250-300 coins (<see cref="Economy"/>), so the week adds about three levels.
    /// </summary>
    public static class DailyReward
    {
        public const int Days = 7;
        /// <summary>The level the gift starts on: after the first lessons, not on top of them.</summary>
        public const int FirstLevel = 3;
        public const Booster LastDayBooster = Core.Booster.Magnet;

        private static readonly int[] Coins = { 50, 75, 100, 125, 150, 200, 300 };

        /// <summary>The gift of a day of the week, 1 to <see cref="Days"/>.</summary>
        public static DailyGift Gift(int day)
        {
            if (day < 1 || day > Days) throw new ArgumentOutOfRangeException(nameof(day));
            return new DailyGift(Coins[day - 1], day == Days ? LastDayBooster : (Booster?)null);
        }

        /// <summary>
        /// Whether today's gift waits: the player is past the first lessons and has not taken one today.
        /// A day saved after today means the clock was turned back, so nothing waits until today catches up.
        /// </summary>
        public static bool Waiting(int level, string lastDay, DateTime localNow) =>
            level >= FirstLevel && lastDay != AdRules.Day(localNow) && !AdRules.AheadOf(lastDay, localNow);

        /// <summary>
        /// The day of the week today's gift is: the next one when the last was taken yesterday, else
        /// day 1 (the first gift, a missed day, or a finished week).
        /// </summary>
        public static int Today(string lastDay, int lastWeekDay, DateTime localNow)
        {
            var yesterday = AdRules.Day(localNow.Date.AddDays(-1));
            return lastDay == yesterday && lastWeekDay >= 1 && lastWeekDay < Days ? lastWeekDay + 1 : 1;
        }
    }
}
