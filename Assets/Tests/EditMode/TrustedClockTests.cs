using System;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TrustedClockTests
    {
        private static readonly DateTime Noon = new DateTime(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc);
        private const long Boot = 5_000_000;
        private static readonly ClockMark Seen = new ClockMark(Noon.Ticks, Boot);

        private static long After(TimeSpan time) => Boot + (long)time.TotalMilliseconds;

        [Test]
        public void ThePhonesClockCountsWithNothingToCheckItAgainst()
        {
            var later = Noon.AddDays(3);
            Assert.That(TrustedClock.Utc(default, later, After(TimeSpan.FromMinutes(1))), Is.EqualTo(later), "no mark yet");
            Assert.That(TrustedClock.Utc(Seen, later, null), Is.EqualTo(later), "a phone that does not tell its time since boot");
            Assert.That(TrustedClock.Utc(Seen, later, 1000), Is.EqualTo(later), "the phone restarted since the mark");
        }

        [Test]
        public void AClockSetADayAheadGivesTheRealTime()
        {
            var passed = TimeSpan.FromMinutes(5);
            Assert.That(TrustedClock.Utc(Seen, Noon.AddDays(1).Add(passed), After(passed)), Is.EqualTo(Noon.Add(passed)));
        }

        [Test]
        public void AClockSetBackGivesTheRealTime()
        {
            var passed = TimeSpan.FromHours(30);
            Assert.That(TrustedClock.Utc(Seen, Noon.AddHours(1), After(passed)), Is.EqualTo(Noon.Add(passed)));
        }

        [Test]
        public void ARealDayAndSmallCorrectionsAreBelieved()
        {
            var day = TimeSpan.FromDays(1);
            Assert.That(TrustedClock.Utc(Seen, Noon.Add(day), After(day)), Is.EqualTo(Noon.Add(day)));
            var corrected = Noon.Add(day).AddMinutes(90);
            Assert.That(TrustedClock.Utc(Seen, corrected, After(day)), Is.EqualTo(corrected), "within the slack");
        }

        [Test]
        public void LocalTimeMovesByTheSameAmount()
        {
            var passed = TimeSpan.FromMinutes(5);
            var utc = Noon.AddDays(1).Add(passed);
            var local = DateTime.SpecifyKind(utc.AddHours(2), DateTimeKind.Local);
            Assert.That(TrustedClock.Local(Seen, local, utc, After(passed)), Is.EqualTo(local.AddDays(-1)));
        }

        [Test]
        public void TheSavedMarkKeepsTheRealTime()
        {
            var passed = TimeSpan.FromMinutes(5);
            var mark = TrustedClock.Mark(Seen, Noon.AddDays(1).Add(passed), After(passed));
            Assert.That(mark.UtcTicks, Is.EqualTo(Noon.Add(passed).Ticks), "a later check still starts from the real time");
            Assert.That(mark.BootMs, Is.EqualTo(After(passed)));
            Assert.That(TrustedClock.Mark(Seen, Noon, null).IsSet, Is.False);
        }

        [Test]
        public void TheMarkIsSavedAndRead()
        {
            var save = new SaveData { Clock = Seen };
            var read = SaveJson.Read(SaveJson.Write(save)).Clock;
            Assert.That((read.UtcTicks, read.BootMs), Is.EqualTo((Seen.UtcTicks, Seen.BootMs)));
            Assert.That(SaveJson.Read("{\"level\":3}").Clock.IsSet, Is.False, "an older save has none");
        }
    }
}
