using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class WinterFestTests
    {
        private static readonly DateTime December = new DateTime(2026, 12, 22, 18, 0, 0);

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void TheFestivalRunsFromDecemberToTheTenthOfJanuary()
        {
            Assert.That(WinterFest.Season(new DateTime(2026, 11, 30)), Is.Null);
            Assert.That(WinterFest.Season(new DateTime(2026, 12, 1)), Is.EqualTo("2026"));
            Assert.That(WinterFest.Season(new DateTime(2027, 1, 10, 23, 59, 0)), Is.EqualTo("2026"));
            Assert.That(WinterFest.Season(new DateTime(2027, 1, 11)), Is.Null);
            Assert.That(WinterFest.DaysLeft(new DateTime(2026, 12, 1)), Is.EqualTo(41));
            Assert.That(WinterFest.DaysLeft(new DateTime(2027, 1, 10)), Is.EqualTo(1));
            Assert.That(WinterFest.DaysLeft(new DateTime(2026, 7, 1)), Is.Zero);
        }

        [Test]
        public void ThePrizesGrowAndGiveBothWinterAccessories()
        {
            Assert.That(WinterFest.Steps.Select(s => s.Flakes), Is.Ordered.Ascending);
            Assert.That(WinterFest.Steps.Where(s => s.Gift != Accessory.None).Select(s => s.Gift), Is.EqualTo(Wardrobe.Won));
            Assert.That(WinterFest.Steps.All(s => (s.Coins > 0) != (s.Gift != Accessory.None)), Is.True, "coins or an accessory");
            Assert.That(WinterFest.Flakes(LevelTier.SuperHard), Is.EqualTo(3));
        }

        [Test]
        public void SnowflakesReachThePrizesInTurn()
        {
            var (log, wardrobe) = (new FestLog(), new Wardrobe());
            log.Roll(December);
            Assert.That(log.On, Is.True);
            Assert.That(log.Claim(wardrobe), Is.Null, "nothing yet");
            Assert.That(log.Add(WinterFest.Steps[0].Flakes), Is.True, "the first prize became ready");
            Assert.That(log.Claim(wardrobe)?.Coins, Is.EqualTo(WinterFest.Steps[0].Coins));
            Assert.That(log.Add(WinterFest.MaxFlakes), Is.True);
            Assert.That(log.Flakes, Is.EqualTo(WinterFest.MaxFlakes), "no more than the last prize needs");
            Assert.That(log.Claim(wardrobe)?.Gift, Is.EqualTo(Accessory.Scarf));
            Assert.That(wardrobe.Owns(Accessory.Scarf), Is.True);
            Assert.That(wardrobe.Worn, Is.EqualTo(Accessory.Scarf), "put on at once");
            log.Claim(wardrobe);
            log.Claim(wardrobe);
            Assert.That(log.Finished, Is.True);
            Assert.That(wardrobe.Owned, Is.EqualTo(new[] { Accessory.Scarf, Accessory.WoollyHat }));
            Assert.That(log.Ready, Is.False);
        }

        [Test]
        public void OutsideTheFestivalNothingCountsAndPrizesLeftAreLost()
        {
            var log = new FestLog();
            log.Roll(new DateTime(2026, 6, 1));
            Assert.That(log.On, Is.False);
            Assert.That(log.Add(5), Is.False);
            Assert.That(log.Flakes, Is.Zero);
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
            Assert.That(log.Flakes, Is.EqualTo(30), "the same festival over new year");
            log.Roll(new DateTime(2027, 12, 2));
            Assert.That((log.Season, log.Flakes, log.Taken), Is.EqualTo(("2027", 0, 0)));
            log.Roll(December);
            Assert.That(log.On, Is.False, "last year's festival does not open again");
            Assert.That(log.Season, Is.EqualTo("2027"));
        }

        [Test]
        public void TheFestivalIsSaved()
        {
            var log = new FestLog();
            log.Roll(December);
            log.Add(22);
            log.Claim(new Wardrobe());
            var back = SaveJson.Read(SaveJson.Write(new SaveData { Winter = log })).Winter;
            Assert.That((back.Season, back.Flakes, back.Taken), Is.EqualTo(("2026", 22, 1)));
            Assert.That(back.On, Is.False, "shut until rolled");
            back.Roll(December);
            Assert.That(back.Ready, Is.True);
            var odd = SaveJson.Read("{\"version\": 1, \"winter\": {\"season\": \"2026\", \"flakes\": 9, \"taken\": 4}}").Winter;
            Assert.That(odd.Taken, Is.EqualTo(1), "no prize without its snowflakes");
            Assert.That(SaveJson.Read("{\"version\": 1}").Winter.Season, Is.Null);
        }

        [Test]
        public void WinterAccessoriesAreWonNotBought()
        {
            var (wardrobe, wallet) = (new Wardrobe(), new Wallet(10000));
            Assert.That(wardrobe.Buy(Accessory.Scarf, wallet), Is.False);
            Assert.That(wallet.Coins, Is.EqualTo(10000));
            Assert.That(Wardrobe.ForSale.Intersect(Wardrobe.Won), Is.Empty);
            wardrobe.Give(Accessory.WoollyHat);
            var back = SaveJson.Read(SaveJson.Write(new SaveData { Wardrobe = wardrobe })).Wardrobe;
            Assert.That(back.Worn, Is.EqualTo(Accessory.WoollyHat));
        }

        [Test]
        public void EveryLanguageTellsTheFestival()
        {
            foreach (var language in Texts.All)
            {
                Texts.Language = language;
                StringAssert.Contains("12", Texts.WinterWhat(12), language.ToString());
                Assert.That(new[] { Texts.WinterTitle, Texts.WinterPrizeReady, Texts.WinterPrizeTag, Texts.WinterHow }.All(t => t.Length > 0), Is.True);
                Assert.That(Texts.AccessoryName(Accessory.Scarf), Is.Not.EqualTo(Texts.AccessoryName(Accessory.None)));
            }
        }
    }
}
