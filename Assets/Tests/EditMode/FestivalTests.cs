using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class FestivalTests
    {
        private static readonly DateTime December = new DateTime(2026, 12, 22, 18, 0, 0);

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void EachFestivalRunsFromItsMonthToTheTenthOfTheNext()
        {
            Assert.That(Festivals.Season(new DateTime(2027, 3, 31)), Is.Null);
            Assert.That(Festivals.Season(new DateTime(2027, 4, 1)), Is.EqualTo("2027-04"));
            Assert.That(Festivals.Season(new DateTime(2027, 5, 10, 23, 59, 0)), Is.EqualTo("2027-04"));
            Assert.That(Festivals.Season(new DateTime(2027, 5, 11)), Is.Null);
            Assert.That(Festivals.Season(new DateTime(2027, 7, 15)), Is.EqualTo("2027-07"));
            Assert.That(Festivals.Season(new DateTime(2027, 8, 10)), Is.EqualTo("2027-07"));
            Assert.That(Festivals.Season(new DateTime(2027, 9, 1)), Is.Null);
            Assert.That(Festivals.Season(new DateTime(2026, 9, 30)), Is.Null);
            Assert.That(Festivals.Season(new DateTime(2026, 10, 1)), Is.EqualTo("2026-10"));
            Assert.That(Festivals.Season(new DateTime(2026, 11, 10)), Is.EqualTo("2026-10"));
            Assert.That(Festivals.Season(new DateTime(2026, 11, 11)), Is.Null);
            Assert.That(Festivals.Season(new DateTime(2026, 11, 30)), Is.Null);
            Assert.That(Festivals.Season(new DateTime(2026, 12, 1)), Is.EqualTo("2026-12"));
            Assert.That(Festivals.Season(new DateTime(2027, 1, 10)), Is.EqualTo("2026-12"));
            Assert.That(Festivals.Season(new DateTime(2027, 1, 11)), Is.Null);
            Assert.That(Festivals.Of("2027-04"), Is.EqualTo(Fest.Spring));
            Assert.That(Festivals.Of("2027-07"), Is.EqualTo(Fest.Summer));
            Assert.That(Festivals.Of("2026-10"), Is.EqualTo(Fest.Autumn));
            Assert.That(Festivals.Of("2026-12"), Is.EqualTo(Fest.Winter));
            Assert.That(new[] { "2026", "2026-05", "abcd-12", null }.Select(Festivals.Of), Is.All.Null);
        }

        [Test]
        public void EachFestivalLastsFortyOneDays()
        {
            Assert.That(Festivals.DaysLeft(new DateTime(2027, 4, 1)), Is.EqualTo(40), "April has 30 days");
            Assert.That(Festivals.DaysLeft(new DateTime(2027, 7, 1)), Is.EqualTo(41));
            Assert.That(Festivals.DaysLeft(new DateTime(2026, 10, 1)), Is.EqualTo(41));
            Assert.That(Festivals.DaysLeft(new DateTime(2026, 12, 1)), Is.EqualTo(41));
            Assert.That(Festivals.DaysLeft(new DateTime(2027, 1, 10)), Is.EqualTo(1));
            Assert.That(Festivals.DaysLeft(new DateTime(2027, 6, 1)), Is.Zero);
        }

        [Test]
        public void EachFestivalGivesItsOwnTwoAccessories()
        {
            foreach (var fest in Festivals.All)
            {
                var steps = Festivals.Steps(fest);
                Assert.That(steps.Count, Is.EqualTo(Festivals.StepCount));
                Assert.That(steps.Select(s => s.Points), Is.Ordered.Ascending);
                Assert.That(steps.Last().Points, Is.EqualTo(Festivals.MaxPoints));
                Assert.That(steps.Where(s => s.Gift != Accessory.None).Select(s => s.Gift), Is.EqualTo(Festivals.GiftsOf(fest)));
                Assert.That(steps.All(s => (s.Coins > 0) != (s.Gift != Accessory.None)), Is.True, "coins or an accessory");
                foreach (var gift in Festivals.GiftsOf(fest)) Assert.That(Festivals.Of(gift), Is.EqualTo(fest));
            }
            Assert.That(Wardrobe.Won, Is.Unique);
            Assert.That(Wardrobe.Won.Count(a => Festivals.Of(a) != null), Is.EqualTo(8));
            Assert.That(Wardrobe.Won.Count, Is.EqualTo(8 + CollectionSets.All.Count), "the rest are the collection's");
            Assert.That(Festivals.Of(Accessory.Crown), Is.Null);
            Assert.That(Festivals.Points(LevelTier.SuperHard), Is.EqualTo(3));
        }

        [Test]
        public void PointsReachThePrizesInTurn()
        {
            var (log, wardrobe) = (new FestLog(), new Wardrobe());
            log.Roll(new DateTime(2027, 7, 3));
            Assert.That((log.On, log.Fest), Is.EqualTo((true, Fest.Summer)));
            Assert.That(log.Claim(wardrobe), Is.Null, "nothing yet");
            Assert.That(log.Add(8), Is.True, "the first prize became ready");
            Assert.That(log.Claim(wardrobe)?.Coins, Is.EqualTo(250));
            Assert.That(log.Add(Festivals.MaxPoints), Is.True);
            Assert.That(log.Points, Is.EqualTo(Festivals.MaxPoints), "no more than the last prize needs");
            Assert.That(log.Claim(wardrobe)?.Gift, Is.EqualTo(Accessory.Sunglasses));
            Assert.That(wardrobe.Worn, Is.EqualTo(Accessory.Sunglasses), "put on at once");
            log.Claim(wardrobe);
            log.Claim(wardrobe);
            Assert.That(log.Finished, Is.True);
            Assert.That(wardrobe.Owned, Is.EqualTo(new[] { Accessory.Sunglasses, Accessory.StrawHat }));
            Assert.That(log.Ready, Is.False);
        }

        [Test]
        public void BetweenFestivalsNothingCountsAndPrizesLeftAreLost()
        {
            var log = new FestLog();
            log.Roll(new DateTime(2026, 6, 1));
            Assert.That(log.On, Is.False);
            Assert.That(log.Add(5), Is.False);
            Assert.That(log.Points, Is.Zero);
            log.Roll(December);
            log.Add(10);
            Assert.That(log.Ready, Is.True);
            log.Roll(new DateTime(2027, 1, 11));
            Assert.That(log.Ready, Is.False, "the festival is over");
            Assert.That(log.Claim(new Wardrobe()), Is.Null);
        }

        [Test]
        public void ANewFestivalStartsOverAndTurningTheClockBackKeepsItShut()
        {
            var log = new FestLog();
            log.Roll(December);
            log.Add(30);
            log.Roll(new DateTime(2027, 1, 3));
            Assert.That(log.Points, Is.EqualTo(30), "the same festival over new year");
            log.Roll(new DateTime(2027, 4, 2));
            Assert.That((log.Season, log.Fest, log.Points, log.Taken), Is.EqualTo(("2027-04", Fest.Spring, 0, 0)));
            log.Roll(December);
            Assert.That(log.On, Is.False, "last winter's festival does not open again");
            Assert.That(log.Season, Is.EqualTo("2027-04"));
        }

        [Test]
        public void TheFestivalIsSaved()
        {
            var log = new FestLog();
            log.Roll(December);
            log.Add(22);
            log.Claim(new Wardrobe());
            var back = SaveJson.Read(SaveJson.Write(new SaveData { Festival = log })).Festival;
            Assert.That((back.Season, back.Points, back.Taken), Is.EqualTo(("2026-12", 22, 1)));
            Assert.That(back.On, Is.False, "shut until rolled");
            back.Roll(December);
            Assert.That(back.Ready, Is.True);
            var odd = SaveJson.Read("{\"version\": 1, \"festival\": {\"season\": \"2027-04\", \"points\": 9, \"taken\": 4}}").Festival;
            Assert.That(odd.Taken, Is.EqualTo(1), "no prize without its points");
            Assert.That(SaveJson.Read("{\"version\": 1, \"festival\": {\"season\": \"2026\"}}").Festival.Season, Is.Null, "not a festival");
            Assert.That(SaveJson.Read("{\"version\": 1}").Festival.Season, Is.Null);
        }

        [Test]
        public void FestivalAccessoriesAreWonNotBought()
        {
            var (wardrobe, wallet) = (new Wardrobe(), new Wallet(10000));
            foreach (var accessory in Wardrobe.Won) Assert.That(wardrobe.Buy(accessory, wallet), Is.False);
            Assert.That(wallet.Coins, Is.EqualTo(10000));
            Assert.That(Wardrobe.ForSale.Intersect(Wardrobe.Won), Is.Empty);
            wardrobe.Give(Accessory.FlowerCrown);
            var back = SaveJson.Read(SaveJson.Write(new SaveData { Wardrobe = wardrobe })).Wardrobe;
            Assert.That(back.Worn, Is.EqualTo(Accessory.FlowerCrown));
            Assert.That(GaMapping.Map(Analytics.FestPrize(Fest.Spring, 1, 20)).Id, Is.EqualTo("festival:spring"));
        }

        [Test]
        public void EveryLanguageTellsEachFestival()
        {
            foreach (var language in Texts.All)
            {
                Texts.Language = language;
                Assert.That(Festivals.All.Select(Texts.FestTitle), Is.Unique, language.ToString());
                Assert.That(Festivals.All.Select(Texts.FestPrizeTag), Is.Unique, language.ToString());
                foreach (var fest in Festivals.All)
                {
                    StringAssert.Contains("12", Texts.FestWhat(fest, 12), $"{language} {fest}");
                    StringAssert.Contains(Texts.FestPrizeTag(fest), Texts.FestPrizeReady(fest));
                    Assert.That(Texts.FestHow(fest), Is.Not.Empty);
                }
            }
        }
    }
}
