using System;
using System.Collections.Generic;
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
            public string Price(Product product) => Name;
            public void Buy(Product product, Action<bool> done) { Bought.Add(product); done(true); Paid?.Invoke(product); }
            public void Restore(Action<bool> done) => done(true);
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
                var answer = (bool?)null;
                store.Buy(Product.CoinsLarge, paid => answer = paid);
                Assert.That(store.Ready, Is.False);
                Assert.That(store.Price(Product.CoinsLarge), Is.Null);
                Assert.That(answer, Is.False);
                store.Restore(done => answer = done);
                Assert.That(answer, Is.False);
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
        public void StoreIdsNameEveryProductBothWays()
        {
            foreach (Product product in Enum.GetValues(typeof(Product)))
                Assert.That(Store.FromName(Store.Name(product)), Is.EqualTo(product));
            Assert.That(Store.FromName("gems_huge"), Is.Null);
        }
    }
}
