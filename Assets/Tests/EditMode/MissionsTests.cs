using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class MissionsTests
    {
        private static readonly DateTime Today = new DateTime(2026, 12, 18, 10, 0, 0);

        [Test]
        public void EachDayHasThreeDifferentMissionsThatStayTheSame()
        {
            for (var d = 0; d < 60; d++)
            {
                var day = AdRules.Day(Today.AddDays(d));
                var missions = Missions.Of(day);
                Assert.That(missions.Length, Is.EqualTo(Missions.PerDay));
                Assert.That(missions.Select(m => m.Kind).Distinct().Count(), Is.EqualTo(Missions.PerDay), day);
                Assert.That(missions.All(m => m.Target >= 1 && m.Coins > 0 && m.Coins <= 100), day);
                Assert.That(Missions.Of(day).Select(m => (m.Kind, m.Target)), Is.EqualTo(missions.Select(m => (m.Kind, m.Target))));
            }
            var kinds = Enumerable.Range(0, 60).SelectMany(d => Missions.Of(AdRules.Day(Today.AddDays(d)), MissionGates.Special | MissionGates.Dressed)).Select(m => m.Kind).Distinct();
            Assert.That(kinds, Is.EquivalentTo(Enum.GetValues(typeof(MissionKind))), "every kind comes up");
        }

        [Test]
        public void MissionsCountClaimOnceAndOpenTheChest()
        {
            var log = new MissionLog();
            Assert.That(log.Left, Is.Zero, "no missions before the first roll");
            log.Roll(Today);
            Assert.That(log.Today.Count, Is.EqualTo(Missions.PerDay));
            Assert.That(log.Left, Is.EqualTo(Missions.PerDay));
            Assert.That(log.AnythingToClaim, Is.False);
            var coins = 0;
            for (var i = 0; i < Missions.PerDay; i++)
            {
                var mission = log.Today[i];
                Assert.That(log.Claim(i), Is.Zero, "not finished yet");
                var finished = Finish(log, mission);
                Assert.That(finished, Has.Count.EqualTo(1));
                Assert.That(log.Left, Is.EqualTo(Missions.PerDay - i - 1));
                Assert.That(log.Progress(i), Is.EqualTo(mission.Target));
                Assert.That(log.AnythingToClaim);
                coins += log.Claim(i);
                Assert.That(log.Claim(i), Is.Zero, "claimed once");
                Assert.That(log.Count(mission.Kind, 5), Is.Empty, "a claimed mission counts no more");
            }
            Assert.That(coins, Is.EqualTo(log.Today.Sum(m => m.Coins)));
            Assert.That(log.BonusReady);
            var chest = log.ClaimBonus();
            Assert.That(chest?.Coins, Is.EqualTo(Missions.BonusCoins));
            Assert.That(chest?.Booster, Is.EqualTo(Missions.Bonus(log.Day)));
            Assert.That(log.ClaimBonus(), Is.Null);
            Assert.That(log.AnythingToClaim, Is.False);
        }

        [Test]
        public void ACombosLengthCountsNotTheirNumber()
        {
            var log = Rolled(MissionKind.Combo, out var i);
            var target = log.Today[i].Target;
            log.Count(MissionKind.Combo, target - 1);
            log.Count(MissionKind.Combo, 3);
            Assert.That(log.Progress(i), Is.EqualTo(target - 1));
            Assert.That(log.Count(MissionKind.Combo, target + 4), Has.Count.EqualTo(1));
            Assert.That(log.Progress(i), Is.EqualTo(target));
        }

        [Test]
        public void ANewDayStartsAgainButTurningTheClockBackDoesNot()
        {
            var log = new MissionLog();
            log.Roll(Today);
            Finish(log, log.Today[0]);
            log.Claim(0);
            log.Roll(Today.AddHours(8));
            Assert.That(log.Claimed(0), "the same day keeps its progress");

            log.Roll(Today.AddDays(-1));
            Assert.That(log.Day, Is.EqualTo("2026-12-18"), "a day back keeps today's missions");
            Assert.That(log.Claimed(0));

            log.Roll(Today.AddDays(1));
            Assert.That(log.Day, Is.EqualTo("2026-12-19"));
            Assert.That(Enumerable.Range(0, Missions.PerDay).All(i => log.Progress(i) == 0 && !log.Claimed(i)));
            Assert.That(log.BonusClaimed, Is.False);
        }

        [Test]
        public void TheLogIsSavedAndReadBack()
        {
            var log = new MissionLog();
            log.Roll(Today);
            Finish(log, log.Today[1]);
            log.Claim(1);
            log.Count(log.Today[2].Kind);
            var read = MissionLog.Read(MiniJson.Parse(MiniJson.Write(log.Write())));
            Assert.That(read.Day, Is.EqualTo(log.Day));
            for (var i = 0; i < Missions.PerDay; i++)
            {
                Assert.That(read.Progress(i), Is.EqualTo(log.Progress(i)));
                Assert.That(read.Claimed(i), Is.EqualTo(log.Claimed(i)));
            }

            Assert.That(MissionLog.Read(null).Day, Is.Null, "an old save has no missions yet");
            var forged = MissionLog.Read(MiniJson.Parse("{\"day\":\"2026-12-18\",\"progress\":[999,-4],\"claimed\":[true,true,true],\"bonus\":false}"));
            Assert.That(forged.Progress(0), Is.EqualTo(forged.Today[0].Target));
            Assert.That(forged.Progress(1), Is.Zero);
            Assert.That(forged.Claimed(1), Is.False, "nothing unfinished reads as claimed");
        }

        [Test]
        public void MissionsOpenAtLevelFive()
        {
            Assert.That(Missions.Open(Missions.FirstLevel - 1), Is.False);
            Assert.That(Missions.Open(Missions.FirstLevel));
            Assert.That(Missions.Name(MissionKind.WinLevels), Is.EqualTo("win_levels"));
            Assert.That(Missions.Name(MissionKind.UseBoosters), Is.EqualTo("use_boosters"));
        }

        private static IReadOnlyList<Mission> Finish(MissionLog log, Mission mission) => log.Count(mission.Kind, mission.Target, mission.Color);

        // A log on the first day from today whose missions hold one of the kind.
        private static MissionLog Rolled(MissionKind kind, out int index)
        {
            for (var d = 0; ; d++)
            {
                var log = new MissionLog();
                log.Roll(Today.AddDays(d));
                index = log.Today.ToList().FindIndex(m => m.Kind == kind);
                if (index >= 0) return log;
            }
        }
    }
}
