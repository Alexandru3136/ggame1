using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// A moment the game last saw, saved with the progress: the time it went by (UTC) and the phone's
    /// time since it was switched on, which the player cannot change. Default: none yet.
    /// </summary>
    public readonly struct ClockMark
    {
        public ClockMark(long utcTicks, long bootMs)
        {
            UtcTicks = utcTicks;
            BootMs = bootMs;
        }

        public long UtcTicks { get; }
        public long BootMs { get; }
        public bool IsSet => UtcTicks > 0;
    }

    /// <summary>
    /// The time the daily rewards go by. The phone's clock can be set to any day, which would hand out
    /// tomorrow's gift today, so on phones that tell how long they have been on (Android) the time is
    /// checked against the last <see cref="ClockMark"/>: if the clock moved more than
    /// <see cref="Slack"/> away from the time that really passed, the real time wins. A restart of the
    /// phone resets that count, so after one the phone's clock is believed again.
    /// </summary>
    public static class TrustedClock
    {
        /// <summary>How far the clock may drift from the real time before it is not believed: room for network time corrections.</summary>
        public static readonly TimeSpan Slack = TimeSpan.FromHours(2);

        /// <summary>The UTC time to go by. <paramref name="bootMs"/> is the phone's time since it was switched on, null where unknown.</summary>
        public static DateTime Utc(ClockMark mark, DateTime utcNow, long? bootMs)
        {
            if (!mark.IsSet || bootMs is not long boot || boot < mark.BootMs) return utcNow;
            var real = new DateTime(mark.UtcTicks, DateTimeKind.Utc).AddMilliseconds(boot - mark.BootMs);
            return (utcNow - real).Duration() > Slack ? real : utcNow;
        }

        /// <summary>The local time to go by: the phone's local time, moved as far as <see cref="Utc"/> moved it.</summary>
        public static DateTime Local(ClockMark mark, DateTime localNow, DateTime utcNow, long? bootMs) =>
            localNow + (Utc(mark, utcNow, bootMs) - utcNow);

        /// <summary>The mark to save now; none where the phone does not tell how long it has been on.</summary>
        public static ClockMark Mark(ClockMark mark, DateTime utcNow, long? bootMs) =>
            bootMs is long boot ? new ClockMark(Utc(mark, utcNow, bootMs).Ticks, boot) : default;
    }
}
