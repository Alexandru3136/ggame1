using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class StoreTests
    {
        [Test]
        public void CoinPacksGrowAndPayIntoTheWallet()
        {
            var coins = Store.CoinPacks.Select(Store.Coins).ToList();
            Assert.That(coins, Is.Ordered.Ascending);
            Assert.That(coins.Distinct().Count(), Is.EqualTo(3));

            var wallet = new Wallet(10);
            var result = Store.Grant(Product.CoinsMedium, wallet, new Collection(), new BoosterInventory());
            Assert.That(result.Coins, Is.EqualTo(Store.Coins(Product.CoinsMedium)));
            Assert.That(result.Breed, Is.Null);
            Assert.That(wallet.Coins, Is.EqualTo(10 + result.Coins));
        }

        [Test]
        public void NoAdsGivesNoCoins()
        {
            var wallet = new Wallet(10);
            Assert.That(Store.Grant(Product.NoAds, wallet, new Collection(), new BoosterInventory()).Coins, Is.Zero);
            Assert.That(wallet.Coins, Is.EqualTo(10));
            Assert.That(Store.OneTime(Product.NoAds) && Store.OneTime(Product.Starter), Is.True);
            Assert.That(Store.CoinPacks.Any(Store.OneTime), Is.False);
        }

        [Test]
        public void StarterPackGivesCoinsAndARareBreedNotOwned()
        {
            var collection = new Collection();
            var rares = Breeds.OfRarity(Rarity.Rare).Select(b => b.Id).ToList();
            foreach (var id in rares.Skip(1)) collection.Add(id);
            var wallet = new Wallet(0);
            var boosters = new BoosterInventory();
            boosters.Add(Booster.Magnet);

            var result = Store.Grant(Product.Starter, wallet, collection, boosters);

            Assert.That(result.Breed.Id, Is.EqualTo(rares[0]), "the only rare one missing");
            Assert.That(result.Boosters, Is.EqualTo(Store.StarterBoosters));
            Assert.That(BoosterInventory.All.Select(boosters.Count), Is.EqualTo(new[] { 2, 3, 2 }));
            Assert.That(collection.Owns(rares[0]), Is.True);
            Assert.That(wallet.Coins, Is.EqualTo(Store.StarterCoins));
        }

        [Test]
        public void StarterPackPaysTheDuplicateWhenEveryRareIsOwned()
        {
            var collection = new Collection();
            foreach (var breed in Breeds.OfRarity(Rarity.Rare)) collection.Add(breed.Id);
            var wallet = new Wallet(0);

            var result = Store.Grant(Product.Starter, wallet, collection, new BoosterInventory());

            Assert.That(result.Breed, Is.Null);
            Assert.That(wallet.Coins, Is.EqualTo(Store.StarterCoins + Breeds.DuplicateCoins(Rarity.Rare)));
        }

        [Test]
        public void TheStarterPacksCatIsTheOneTheStoreNames()
        {
            var collection = new Collection();
            while (Store.StarterBreed(collection) is Breed named)
            {
                StringAssert.Contains(Texts.BreedName(named.Id), Texts.StarterContents(1500, 2, named.Id));
                Assert.That(Store.Grant(Product.Starter, new Wallet(0), collection, new BoosterInventory()).Breed, Is.EqualTo(named));
            }
            Assert.That(Breeds.OfRarity(Rarity.Rare).All(b => collection.Owns(b.Id)), Is.True);
        }

        [Test]
        public void NothingSoldGivesYarn()
        {
            foreach (Product product in Enum.GetValues(typeof(Product)))
            {
                var wallet = new Wallet(0, 0);
                Store.Grant(product, wallet, new Collection(), new BoosterInventory());
                Assert.That(wallet.Yarn, Is.Zero, product.ToString());
                Assert.That(Capsule.Buy(wallet, new Collection(), new Rng(1)), Is.Null, $"{product}: bought coins open no capsule");
            }
        }

        [Test]
        public void StarterPackShowsAfterLevelFiveUntilBought()
        {
            Assert.That(Store.StarterOffered(5, bought: false), Is.False);
            Assert.That(Store.StarterOffered(6, bought: false), Is.True);
            Assert.That(Store.StarterOffered(60, bought: true), Is.False);
        }

        [Test]
        public void ThreeFreeCoinAdsPerCalendarDay()
        {
            var morning = new DateTime(2026, 12, 10, 9, 0, 0);
            string day = null;
            var taken = 0;
            for (var i = 0; i < Store.FreeCoinsPerDay; i++)
            {
                Assert.That(Store.FreeCoinsLeft(day, taken, morning), Is.EqualTo(Store.FreeCoinsPerDay - i));
                (day, taken) = Store.TakeFreeCoins(day, taken, morning);
            }
            Assert.That(Store.FreeCoinsLeft(day, taken, morning.AddHours(14)), Is.Zero, "still the same day");
            var tomorrow = morning.AddDays(1);
            Assert.That(Store.FreeCoinsLeft(day, taken, tomorrow), Is.EqualTo(Store.FreeCoinsPerDay));
            Assert.That(Store.TakeFreeCoins(day, taken, tomorrow), Is.EqualTo((AdRules.Day(tomorrow), 1)));
            Assert.That(Store.FreeCoinsLeft(AdRules.Day(tomorrow), 1, morning), Is.Zero, "the clock was turned back");
        }

        [Test]
        public void OneTimeProductsMissingFromTheStoresListAreLost()
        {
            Assert.That(Store.Lost(new[] { Product.NoAds, Product.Starter }), Is.Empty);
            Assert.That(Store.Lost(new[] { Product.Starter, Product.CoinsSmall }), Is.EqualTo(new[] { Product.NoAds }));
            Assert.That(Store.Lost(new Product[0]), Is.EqualTo(new[] { Product.NoAds, Product.Starter }), "coin packs are never lost");
        }

        [Test]
        public void AStoreIdNamesAProductExactlyOrWithinIt()
        {
            Assert.That(Store.Within("no_ads"), Is.EqualTo(Product.NoAds));
            Assert.That(Store.Within("com.ghemgames.purrloop.no_ads"), Is.EqualTo(Product.NoAds));
            Assert.That(Store.Within("gems"), Is.Null);
            Assert.That(Store.Within(null), Is.Null);
        }

        [Test]
        public void ProductsHaveStoreAndAnalyticsNames()
        {
            var names = Enum.GetValues(typeof(Product)).Cast<Product>().Select(Store.Name).ToList();
            Assert.That(names, Is.EqualTo(new[] { "coins_small", "coins_medium", "coins_large", "no_ads", "starter" }));
            var e = Analytics.Purchased(new PurchaseResult(Product.Starter, 1500, Breeds.Get("siamese")));
            Assert.That(e.ToString(), Is.EqualTo("purchase product=starter coins=1500 breed=siamese"));
            Assert.That(GaMapping.Map(e).Id, Is.EqualTo("purchase:starter"));
        }
    }
}
