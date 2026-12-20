using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class PawWeekTests
    {
        // A Friday; its week began on Monday 14 December.
        private static readonly DateTime Friday = new DateTime(2026, 12, 18, 10, 0, 0);

        [Test]
        public void AWeekRunsFromMondayToSunday()
        {
            for (var d = -4; d <= 2; d++) Assert.That(PawWeek.Week(Friday.AddDays(d)), Is.EqualTo("2026-12-14"), Friday.AddDays(d).DayOfWeek.ToString());
            Assert.That(PawWeek.Week(Friday.AddDays(3)), Is.EqualTo("2026-12-21"), "the next Monday");
            Assert.That(PawWeek.DaysLeft(Friday.AddDays(-4)), Is.EqualTo(7), "Monday");
            Assert.That(PawWeek.DaysLeft(Friday), Is.EqualTo(3));
            Assert.That(PawWeek.DaysLeft(Friday.AddDays(2)), Is.EqualTo(1), "Sunday");
        }

        [Test]
        public void PrizesGrowAndHardLevelsGiveMorePaws()
        {
            Assert.That(PawWeek.Steps.Select(s => s.Paws), Is.Ordered.Ascending.And.Unique);
            Assert.That(PawWeek.Steps.Select(s => s.Coins), Is.Ordered.Ascending);
            Assert.That(PawWeek.Steps.Last().Booster, "the last prize is the biggest");
            Assert.That(PawWeek.Steps.Sum(s => s.Coins), Is.LessThanOrEqualTo(4 * 300), "about four levels' coins in a week");
            Assert.That(PawWeek.Paws(LevelTier.Normal), Is.EqualTo(1));
            Assert.That(PawWeek.Paws(LevelTier.Relief), Is.EqualTo(1));
            Assert.That(PawWeek.Paws(LevelTier.Hard), Is.EqualTo(2));
            Assert.That(PawWeek.Paws(LevelTier.SuperHard), Is.EqualTo(3));
            for (var i = 0; i < PawWeek.Steps.Count; i++)
                Assert.That(PawWeek.Prize("2026-12-14", i).HasValue, Is.EqualTo(PawWeek.Steps[i].Booster));
            Assert.That(PawWeek.Prize("2026-12-14", 4), Is.EqualTo(PawWeek.Prize("2026-12-14", 4)), "the same on every phone");
        }

        [Test]
        public void PawsReachThePrizesInTurn()
        {
            var log = new PawLog();
            Assert.That(log.Add(10), Is.False, "no week before the first roll");
            log.Roll(Friday);
            Assert.That(log.Add(4), Is.False);
            Assert.That(log.Claim(), Is.Null);
            Assert.That(log.Add(1), Is.True, "5 paws make the first prize ready");
            Assert.That(log.Add(10), Is.False, "already ready, not told again");
            Assert.That(log.Claim()?.Coins, Is.EqualTo(PawWeek.Steps[0].Coins));
            Assert.That(log.Ready, "15 paws reach the second prize too");
            var second = log.Claim();
            Assert.That(second?.Coins, Is.EqualTo(PawWeek.Steps[1].Coins));
            Assert.That(second?.Booster, Is.EqualTo(PawWeek.Prize(log.Week, 1)));
            Assert.That(log.Ready, Is.False);
            log.Add(1000);
            Assert.That(log.Paws, Is.EqualTo(PawWeek.MaxPaws));
            while (log.Claim() != null) { }
            Assert.That(log.Finished && log.Taken == PawWeek.Steps.Count && !log.Ready);
        }

        [Test]
        public void ANewWeekStartsAgainButTurningTheClockBackDoesNot()
        {
            var log = new PawLog();
            log.Roll(Friday);
            log.Add(7);
            log.Claim();
            log.Roll(Friday.AddDays(2));
            Assert.That((log.Paws, log.Taken), Is.EqualTo((7, 1)), "Sunday is the same week");
            log.Roll(Friday.AddDays(-14));
            Assert.That((log.Week, log.Paws, log.Taken), Is.EqualTo(("2026-12-14", 7, 1)), "the clock turned back keeps the week");
            log.Roll(Friday.AddDays(3));
            Assert.That((log.Week, log.Paws, log.Taken), Is.EqualTo(("2026-12-21", 0, 0)));
        }

        [Test]
        public void TheLogIsSavedAndReadBack()
        {
            var log = new PawLog();
            log.Roll(Friday);
            log.Add(13);
            log.Claim();
            var read = PawLog.Read(MiniJson.Parse(MiniJson.Write(log.Write())));
            Assert.That((read.Week, read.Paws, read.Taken, read.Ready), Is.EqualTo(("2026-12-14", 13, 1, true)));
            Assert.That(PawLog.Read(null).Week, Is.Null, "an old save has no paw week yet");
            var forged = PawLog.Read(MiniJson.Parse("{\"week\":\"2026-12-14\",\"paws\":6,\"taken\":5}"));
            Assert.That((forged.Paws, forged.Taken), Is.EqualTo((6, 1)), "no prize counts as taken without its paws");
            Assert.That(PawLog.Read(MiniJson.Parse("{\"week\":\"2026-12-14\",\"paws\":99999,\"taken\":-3}")).Paws, Is.EqualTo(PawWeek.MaxPaws));
        }
    }
}
