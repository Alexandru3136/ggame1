using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class PurchaseSwitchTests
    {
        private sealed class StubStore : IPurchaseService
        {
            public readonly string Name;
            public readonly List<Product> Bought = new List<Product>();
            public StubStore(string name, bool ready) { Name = name; Ready = ready; }
            public bool Ready { get; set; }
            public bool Showing { get; set; }
            public bool CanRestore { get; set; }
            public event Action<Product> Paid;
            public event Action<Product> Revoked;
            public event Action<Sale> Sold;
            public void Revoke(Product product) => Revoked?.Invoke(product);
            public void Sell(Sale sale) => Sold?.Invoke(sale);
            public string Price(Product product) => Name;
            public int Reconnects;
            public void Buy(Product product, Action<PurchaseOutcome> done) { Bought.Add(product); Paid?.Invoke(product); done(PurchaseOutcome.Paid); }
            public void Reconnect() => Reconnects++;
            public void Restore(Action<bool> done) => done(true);
        }

        [Test]
        public void OnlyTheRealStoreTakesProductsBack()
        {
            var real = new StubStore("real", true);
            var simulated = new StubStore("simulated", true);
            var store = new PurchaseSwitch(real, simulated);
            var revoked = new List<Product>();
            store.Revoked += revoked.Add;
            real.Revoke(Product.NoAds);
            simulated.Revoke(Product.Starter);
            Assert.That(revoked, Is.EqualTo(new[] { Product.NoAds }));
        }

        [Test]
        public void OnlyTheRealStoresSalesArePassedOn()
        {
            var real = new StubStore("real", true);
            var simulated = new StubStore("simulated", true);
            var store = new PurchaseSwitch(real, simulated);
            var sold = new List<Sale>();
            store.Sold += sold.Add;
            real.Sell(new Sale(Product.NoAds, 4.99m, "EUR"));
            simulated.Sell(new Sale(Product.Starter, 9.99m, "EUR"));
            Assert.That(sold.Select(s => s.Product), Is.EqualTo(new[] { Product.NoAds }));
        }

        [Test]
        public void TheRealStoreSellsWhileItIsReady()
        {
            var real = new StubStore("real", true);
            var simulated = new StubStore("simulated", true);
            var store = new PurchaseSwitch(real, simulated);

            Assert.That(store.Price(Product.NoAds), Is.EqualTo("real"));
            store.Buy(Product.NoAds, _ => { });
            Assert.That(real.Bought, Is.EqualTo(new[] { Product.NoAds }));
            Assert.That(simulated.Bought, Is.Empty);
        }

        [Test]
        public void TheSimulatedStoreStandsInUntilTheRealOneIsReady()
        {
            var real = new StubStore("real", false);
            var store = new PurchaseSwitch(real, new StubStore("simulated", true));
            Assert.That(store.Price(Product.CoinsSmall), Is.EqualTo("simulated"));

            real.Ready = true;
            Assert.That(store.Price(Product.CoinsSmall), Is.EqualTo("real"));
        }

        [Test]
        public void WithoutAReadyStoreNothingIsForSale()
        {
            foreach (var store in new[] { new PurchaseSwitch(null, null), new PurchaseSwitch(new StubStore("real", false), null) })
            {
                var outcome = (PurchaseOutcome?)null;
                store.Buy(Product.CoinsLarge, ended => outcome = ended);
                Assert.That(store.Ready, Is.False);
                Assert.That(store.Price(Product.CoinsLarge), Is.Null);
                Assert.That(outcome, Is.EqualTo(PurchaseOutcome.Failed));
                var restored = (bool?)null;
                store.Restore(done => restored = done);
                Assert.That(restored, Is.False);
            }
        }

        [Test]
        public void PaymentsFromEitherStoreArePassedOn()
        {
            var real = new StubStore("real", false);
            var simulated = new StubStore("simulated", true);
            var store = new PurchaseSwitch(real, simulated);
            var paid = new List<Product>();
            store.Paid += paid.Add;

            store.Buy(Product.Starter, _ => { });
            real.Ready = true;
            store.Buy(Product.CoinsMedium, _ => { });

            Assert.That(paid, Is.EqualTo(new[] { Product.Starter, Product.CoinsMedium }));
        }

        [Test]
        public void OnlyTheRealStoreRestores()
        {
            var real = new StubStore("real", true) { CanRestore = true };
            Assert.That(new PurchaseSwitch(real, null).CanRestore, Is.True);
            Assert.That(new PurchaseSwitch(null, new StubStore("simulated", true) { CanRestore = true }).CanRestore, Is.False);
        }

        [Test]
        public void ReconnectingAsksTheRealStoreOnly()
        {
            var real = new StubStore("real", false);
            new PurchaseSwitch(real, new StubStore("simulated", true)).Reconnect();
            new PurchaseSwitch(null, new StubStore("simulated", true)).Reconnect(); // No real store: nothing to ask.
            Assert.That(real.Reconnects, Is.EqualTo(1));
        }

        [Test]
        public void EveryOutcomeButPaidIsToldToThePlayer()
        {
            Assert.That(PurchaseText.Of(PurchaseOutcome.Paid), Is.Null);
            foreach (var outcome in new[] { PurchaseOutcome.Cancelled, PurchaseOutcome.Failed, PurchaseOutcome.Pending })
                Assert.That(PurchaseText.Of(outcome), Is.Not.Empty);
        }

        [Test]
        public void AStoreThatDoesNotAnswerIsAskedLessAndLessOften()
        {
            var delays = new List<int>();
            for (var tries = 0; tries < 8; tries++) delays.Add(PurchaseText.RetrySeconds(tries));
            Assert.That(delays, Is.EqualTo(new[] { 2, 4, 8, 16, 32, 60, 60, 60 }));
        }

        [Test]
        public void StoreIdsNameEveryProductBothWays()
        {
            foreach (Product product in Enum.GetValues(typeof(Product)))
                Assert.That(Store.FromName(Store.Name(product)), Is.EqualTo(product));
            Assert.That(Store.FromName("gems_huge"), Is.Null);
        }
    }
}
