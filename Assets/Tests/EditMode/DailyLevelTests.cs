using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class DailyLevelTests
    {
        private static readonly DateTime Today = new DateTime(2026, 12, 23, 15, 0, 0);

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void ItOpensOnItsLevelAndStaysTheSameAllDay()
        {
            var log = new DailyLevelLog();
            log.Roll(Today, DailyLevel.FirstLevel - 1);
            Assert.That((log.Day, log.Number), Is.EqualTo(((string)null, 0)));
            log.Roll(Today, 200);
            var (number, like) = (log.Number, log.Like);
            Assert.That(DailyLevel.Is(number), Is.True);
            log.Roll(Today.AddHours(8), 260);
            Assert.That((log.Number, log.Like), Is.EqualTo((number, like)), "however far the player got");
            log.Roll(Today.AddDays(1), 260);
            Assert.That(log.Number, Is.EqualTo(number + 1));
        }

        [Test]
        public void ItsBonusIsPaidOnceADay()
        {
            var log = new DailyLevelLog();
            log.Roll(Today, 50);
            var number = log.Number;
            Assert.That(log.Win(number - 1), Is.Zero, "yesterday's, finished after midnight");
            Assert.That(log.Win(number), Is.EqualTo(DailyLevel.Bonus));
            Assert.That(log.Win(number), Is.Zero);
            log.Roll(Today.AddDays(-1), 50);
            Assert.That((log.Number, log.Won), Is.EqualTo((number, true)), "the clock turned back brings none");
            log.Roll(Today.AddDays(1), 50);
            Assert.That(log.Won, Is.False);
        }

        [Test]
        public void ItUsesOnlyWhatThePlayerHasMet()
        {
            for (var reached = DailyLevel.FirstLevel; reached <= 520; reached += 5)
            {
                var met = Enumerable.Range(1, reached - 1).Select(n => DifficultyCurve.For(n).Pattern).ToHashSet();
                for (var day = 0; day < 30; day++)
                {
                    var like = DailyLevel.Like(DailyLevel.Number("2026-12-01") + day, reached);
                    Assert.That(like, Is.InRange(1, reached - 1));
                    var pattern = DifficultyCurve.For(like).Pattern;
                    Assert.That(met, Does.Contain(pattern));
                    Assert.That(pattern, Is.Not.EqualTo(LevelPattern.Plain), $"level {reached}, day {day}");
                }
            }
            var month = Enumerable.Range(0, 30).Select(d => DailyLevel.Like(DailyLevel.Number("2026-12-01") + d, 500));
            Assert.That(month.Distinct().Count(), Is.GreaterThan(10), "a month is varied");
        }

        [Test]
        public void ItIsBuiltTheSameEachTimeAndCanBeWon()
        {
            foreach (var (day, reached) in new[] { (0, 25), (1, 60), (2, 150), (3, 300), (4, 500) })
            {
                var log = new DailyLevelLog();
                log.Roll(Today.AddDays(day), reached);
                var level = log.Build();
                Assert.That(level.Number, Is.EqualTo(log.Number));
                Assert.That(level.Attempt, Is.Not.Negative, "generated, not the last resort");
                Assert.That(level.WinRate, Is.GreaterThan(.1), $"level {reached}, like {log.Like}");
                Assert.That((log.Build().Attempt, log.Build().WinRate), Is.EqualTo((level.Attempt, level.WinRate)));
            }
        }

        [Test]
        public void TheSaveKeepsIt()
        {
            var save = SaveData.Capture(70, new Wallet(0), new Collection(), true, true);
            save.DailyPlay.Roll(Today, 70);
            save.DailyPlay.Win(save.DailyPlay.Number);
            var back = SaveJson.Read(SaveJson.Write(save)).DailyPlay;
            Assert.That((back.Day, back.Like, back.Won), Is.EqualTo((save.DailyPlay.Day, save.DailyPlay.Like, true)));
            foreach (var broken in new[] { "{}", "{\"daily_level\": 3}", "{\"daily_level\": {\"day\": \"soon\", \"won\": true}}" })
                Assert.That((SaveJson.Read(broken).DailyPlay.Day, SaveJson.Read(broken).DailyPlay.Won), Is.EqualTo(((string)null, false)));
            Assert.That(SaveJson.Read("{\"daily_level\": {\"day\": \"2026-12-23\", \"like\": -4}}").DailyPlay.Like, Is.EqualTo(1));
        }

        [Test]
        public void EveryLanguageNamesIt()
        {
            var number = DailyLevel.Number("2026-12-23");
            foreach (var language in Texts.All)
            {
                Texts.Language = language;
                Assert.That(Texts.Level(number), Is.EqualTo(Texts.DailyLevelTitle));
                Assert.That(Texts.LevelComplete(number), Is.EqualTo(Texts.DailyLevelDone));
                Assert.That(Texts.NextLevel(number + 1), Is.EqualTo(Texts.Continue), "back to the player's own level");
                StringAssert.Contains("57", Texts.DailyLevelWhat(false, false, 57));
                StringAssert.Contains("57", Texts.DailyLevelWhat(false, true, 57));
            }
            Assert.That(GaMapping.Map(Analytics.DailyLevel("win", 212)).Id, Is.EqualTo("daily_level:win"));
        }
    }
}
