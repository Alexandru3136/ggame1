using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class PurchasesTests
    {
        private sealed class Buyer : IBuyer
        {
            public Wallet Wallet { get; } = new Wallet(0);
            public Collection Collection { get; } = new Collection();
            public BoosterInventory Boosters { get; } = new BoosterInventory();
            public bool NoAds { get; set; }
            public bool StarterBought { get; set; }
        }

        private sealed class StoreEvents : IPurchaseService
        {
            public bool Ready => true;
            public bool Showing => false;
            public bool CanRestore => false;
            public event Action<Product> Paid;
            public event Action<Product> Revoked;
            public event Action<Sale> Sold { add { } remove { } }
            public string Price(Product product) => null;
            public void Buy(Product product, Action<PurchaseOutcome> done) { }
            public void Reconnect() { }
            public void Restore(Action<bool> done) { }
            public void Pay(Product product) => Paid?.Invoke(product);
            public void Revoke(Product product) => Revoked?.Invoke(product);
        }

        private Buyer buyer;
        private StoreEvents store;
        private Purchases purchases;
        private List<PurchaseResult> delivered;
        private int tookBack;

        [SetUp]
        public void Set()
        {
            buyer = new Buyer();
            store = new StoreEvents();
            purchases = new Purchases(buyer, store, new Rng(7));
            delivered = new List<PurchaseResult>();
            tookBack = 0;
            purchases.Delivered += delivered.Add;
            purchases.TookBack += () => tookBack++;
        }

        [Test]
        public void ACoinPackGivesItsCoinsEachTimeItIsPaid()
        {
            store.Pay(Product.CoinsSmall);
            store.Pay(Product.CoinsSmall);
            Assert.That(buyer.Wallet.Coins, Is.EqualTo(2 * Store.Coins(Product.CoinsSmall)));
            Assert.That(delivered, Has.Count.EqualTo(2));
        }

        [Test]
        public void NoAdsIsGivenOnceHoweverOftenTheStoreReportsIt()
        {
            store.Pay(Product.NoAds);
            store.Pay(Product.NoAds);
            Assert.That(buyer.NoAds, Is.True);
            Assert.That(purchases.Owned(Product.NoAds), Is.True);
            Assert.That(delivered, Has.Count.EqualTo(1));
            Assert.That(buyer.Wallet.Coins, Is.Zero);
        }

        [Test]
        public void TheStarterPackGivesABreedBoostersAndCoinsOnce()
        {
            store.Pay(Product.Starter);
            store.Pay(Product.Starter);
            Assert.That(buyer.StarterBought, Is.True);
            Assert.That(delivered, Has.Count.EqualTo(1));
            var result = delivered[0];
            Assert.That(result.Breed, Is.Not.Null);
            Assert.That(buyer.Collection.Owns(result.Breed.Id), Is.True);
            Assert.That(buyer.Wallet.Coins, Is.EqualTo(result.Coins).And.GreaterThan(0));
            foreach (var booster in BoosterInventory.All)
                Assert.That(buyer.Boosters.Count(booster), Is.EqualTo(Store.StarterBoosters));
        }

        [Test]
        public void ARefundedNoAdsBringsTheAdsBackOnce()
        {
            store.Pay(Product.NoAds);
            store.Revoke(Product.NoAds);
            store.Revoke(Product.NoAds);
            Assert.That(buyer.NoAds, Is.False);
            Assert.That(tookBack, Is.EqualTo(1));
            store.Pay(Product.NoAds);
            Assert.That(buyer.NoAds, Is.True, "Bought again after the refund.");
        }

        [Test]
        public void ARefundedStarterPackKeepsWhatItGave()
        {
            store.Pay(Product.Starter);
            var coins = buyer.Wallet.Coins;
            store.Revoke(Product.Starter);
            Assert.That(buyer.StarterBought, Is.True);
            Assert.That(buyer.Wallet.Coins, Is.EqualTo(coins));
            Assert.That(tookBack, Is.Zero);
        }

        [Test]
        public void ARefundOfSomethingNotOwnedChangesNothing()
        {
            store.Revoke(Product.NoAds);
            Assert.That(tookBack, Is.Zero);
        }

        [Test]
        public void TheThankYouLineNamesWhatWasBought()
        {
            store.Pay(Product.NoAds);
            store.Pay(Product.CoinsLarge);
            Assert.That(Purchases.Received(delivered[0]), Is.EqualTo(Texts.NoAdsBought));
            Assert.That(Purchases.Received(delivered[1]), Is.EqualTo(Texts.GotPack(Store.Coins(Product.CoinsLarge), 0, null)));
        }
    }
}
