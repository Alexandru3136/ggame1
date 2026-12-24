using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TuningTests
    {
        [TearDown]
        public void PlayWithTheDefaults() => Tuning.Use(null);

        private static Dictionary<string, string> Remote(params (string Key, string Value)[] values) =>
            values.ToDictionary(v => v.Key, v => v.Value);

        [Test]
        public void TheDefaultsAreTheShippedValues()
        {
            Assert.That(Tuning.Current, Is.SameAs(Tuning.Defaults));
            Assert.That((Economy.BasketCoins, Economy.MaxBasketCoins, Economy.WinCoins, Economy.ContinueCoins), Is.EqualTo((2, 3, 100, 250)));
            Assert.That((Economy.AddSlotsCost, Economy.MagnetCost, Economy.ShuffleCost), Is.EqualTo((150, 200, 100)));
            Assert.That((AdRules.InterstitialEvery, AdRules.NoInterstitialsUpTo, AdRules.BannerFrom), Is.EqualTo((3, 5, 10)));
            Assert.That((Store.FreeCoins, Store.FreeCoinsPerDay), Is.EqualTo((100, 3)));
            Assert.That((Store.StarterAfterLevel, Store.StarterCoins, Store.StarterBoosters), Is.EqualTo((5, 1500, 2)));
        }

        [Test]
        public void EveryKeyHasAValue()
        {
            Assert.That(Tuning.Keys, Is.Unique);
            foreach (var key in Tuning.Keys)
                Assert.That(Tuning.Defaults.Get(key), Is.GreaterThanOrEqualTo(0), key);
        }

        [Test]
        public void RemoteValuesChangeTheGameOnceUsed()
        {
            var tuning = Tuning.Parse(Remote(("win_coins", "150"), ("magnet_cost", " 180 "), ("interstitial_every", "4"), ("starter_coins", "2000")));
            Assert.That(Economy.WinCoins, Is.EqualTo(100), "not before it is used");
            Tuning.Use(tuning);
            Assert.That((Economy.WinCoins, Economy.Cost(Booster.Magnet), Store.StarterCoins), Is.EqualTo((150, 180, 2000)));
            Assert.That(Economy.WinReward(LevelTier.Hard), Is.EqualTo(300));
            Assert.That(AdRules.InterstitialAfterWin(8, noAds: false), Is.True);
            Assert.That(AdRules.InterstitialAfterWin(9, noAds: false), Is.False);
            Assert.That(Economy.ShuffleCost, Is.EqualTo(100), "a key not sent keeps its default");
        }

        [Test]
        public void BadRemoteValuesAreIgnored()
        {
            var tuning = Tuning.Parse(Remote(("win_coins", "lots"), ("magnet_cost", "0"), ("interstitial_every", "0"), ("free_coins", "1.5"),
                ("banner_from", "-3"), ("starter_coins", "99999999999"), ("unknown_key", "7"), ("shuffle_cost", null)));
            Assert.That(tuning.Changed, Is.Empty);
            Assert.That(Tuning.Parse(null).Changed, Is.Empty);
        }

        [Test]
        public void OnlyValuesThatDifferFromTheDefaultsAreKept()
        {
            var tuning = Tuning.Parse(Remote(("win_coins", "100"), ("free_coins", "50")));
            Assert.That(tuning.Changed, Is.EquivalentTo(new Dictionary<string, int> { ["free_coins"] = 50 }));
        }

        [Test]
        public void TheSaveKeepsTheTuningForTheNextLaunch()
        {
            var save = new SaveData { Tuning = Tuning.Parse(Remote(("free_coins", "50"), ("banner_from", "15"))) };
            var read = SaveJson.Read(SaveJson.Write(save));
            Assert.That(read.Tuning.Changed, Is.EquivalentTo(save.Tuning.Changed));
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData())).Tuning.Changed, Is.Empty);
        }

        [Test]
        public void ASaveWithBadTuningPlaysWithTheDefaults()
        {
            var read = SaveJson.Read("{\"tuning\":{\"free_coins\":\"50\",\"banner_from\":0,\"win_coins\":120,\"other\":3}}");
            Assert.That(read.Tuning.Changed, Is.EquivalentTo(new Dictionary<string, int> { ["win_coins"] = 120 }));
            Assert.That(SaveJson.Read("{\"tuning\":[1,2]}").Tuning.Changed, Is.Empty);
        }

        [Test]
        public void AnUnknownKeyCannotBeRead()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => Tuning.Defaults.Get("nope"));
        }
    }
}
