using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary><see cref="BillingFlow"/>: products, purchases, owned orders and refunds.</summary>
    public class BillingFlowTests : BillingFixture
    {
        [Test]
        public void ConnectingListsEveryProductWithTheOneTimeOnesMarked()
        {
            var flow = ReadyFlow();
            Assert.That(calls.Listed.Select(p => p.Id), Is.EquivalentTo(Enum.GetValues(typeof(Product)).Cast<Product>().Select(Store.Name)));
            Assert.That(calls.Listed.Where(p => p.OneTime).Select(p => p.Id), Is.EquivalentTo(Ids(Product.NoAds, Product.Starter)));
            Assert.That(flow.Ready, Is.True);
            Assert.That(flow.Price(Product.NoAds), Is.EqualTo("NoAds price"));
            Assert.That(calls.Calls.Last(), Is.EqualTo("purchases"));
        }

        [Test]
        public void OnlyProductsForSaleGetAPriceAndNoneMeansNotReady()
        {
            var flow = Flow();
            flow.Fetched("GooglePlay", new[] { (Store.Name(Product.NoAds), false, "4,99 €"), ("someone.else", true, "1 €") });
            Assert.That(flow.Ready, Is.False);
            Assert.That(flow.Price(Product.NoAds), Is.Null);
        }

        [Test]
        public void ATestStoreIsNeverReady()
        {
            var flow = Flow();
            flow.Fetched("FakeStore", new[] { (Store.Name(Product.NoAds), true, "free") });
            Assert.That(flow.Ready, Is.False);
            Assert.That(calls.Warnings, Has.Count.EqualTo(1));
            Assert.That(calls.Calls, Does.Not.Contain("purchases"));
        }

        [Test]
        public void BuyingBeforeTheStoreIsReadyOrWhileItsSheetIsUpFails()
        {
            var outcomes = new List<PurchaseOutcome>();
            Flow().Buy(Product.NoAds, outcomes.Add);
            var flow = ReadyFlow();
            flow.Buy(Product.NoAds, outcomes.Add);
            Assert.That(flow.Showing, Is.True);
            flow.Buy(Product.CoinsSmall, outcomes.Add);
            Assert.That(outcomes, Is.EqualTo(new[] { PurchaseOutcome.Failed, PurchaseOutcome.Failed }));
            Assert.That(calls.Calls.Count(c => c.StartsWith("buy")), Is.EqualTo(1));
        }

        [Test]
        public void APaidOrderIsSoldThenGivenThenConfirmedThenFinished()
        {
            var flow = ReadyFlow();
            flow.Buy(Product.CoinsSmall, outcome => events.Add($"done {outcome}"));
            flow.Pending(Ids(Product.CoinsSmall), true, new[] { new Sale(Product.CoinsSmall, 0.99m, "EUR") }, () => events.Add("confirmed"));
            Assert.That(events, Is.EqualTo(new[] { "sold CoinsSmall", "paid CoinsSmall", "confirmed", "done Paid" }));
            Assert.That(flow.Showing, Is.False);
        }

        [Test]
        public void AnOrderWhoseReceiptFailsIsNeitherGivenNorConfirmed()
        {
            var flow = ReadyFlow();
            flow.Buy(Product.NoAds, outcome => events.Add($"done {outcome}"));
            flow.Pending(Ids(Product.NoAds), false, new[] { new Sale(Product.NoAds, 4.99m, "EUR") }, () => events.Add("confirmed"));
            Assert.That(events, Is.EqualTo(new[] { "done Failed" }));
        }

        [Test]
        public void AnOrderPaidLateIsGivenWithoutEndingTheCurrentPurchase()
        {
            var flow = ReadyFlow();
            flow.Buy(Product.NoAds, outcome => events.Add($"done {outcome}"));
            flow.Pending(Ids(Product.CoinsLarge), true, new Sale[0], () => events.Add("confirmed"));
            Assert.That(events, Is.EqualTo(new[] { "paid CoinsLarge", "confirmed" }));
            Assert.That(flow.Showing, Is.True);
        }

        [Test]
        public void CancelledFailedAndDeferredPurchasesEndAsSuch()
        {
            var flow = ReadyFlow();
            var outcomes = new List<PurchaseOutcome>();
            flow.Buy(Product.NoAds, outcomes.Add);
            flow.PurchaseFailed(true, "UserCancelled");
            flow.Buy(Product.NoAds, outcomes.Add);
            flow.PurchaseFailed(false, "PaymentDeclined");
            flow.Buy(Product.NoAds, outcomes.Add);
            flow.Deferred();
            Assert.That(outcomes, Is.EqualTo(new[] { PurchaseOutcome.Cancelled, PurchaseOutcome.Failed, PurchaseOutcome.Pending }));
        }

        [Test]
        public void OwnedOneTimeProductsAreGivenAgainButCoinPacksAreNot()
        {
            var flow = ReadyFlow(android: false);
            flow.Owned(Ids(Product.NoAds, Product.CoinsMedium), new string[0]);
            Assert.That(events, Is.EqualTo(new[] { "paid NoAds" }));
        }

        [Test]
        public void OnGooglePlayAOneTimeProductMissingFromTheOrdersWasRefunded()
        {
            var flow = ReadyFlow();
            flow.Owned(Ids(Product.NoAds), Ids(Product.CoinsSmall));
            Assert.That(events, Is.EqualTo(new[] { "paid NoAds", "revoked Starter" }));
        }

        [Test]
        public void AStarterPackStillPendingIsNotTakenBack()
        {
            var flow = ReadyFlow();
            flow.Owned(new string[0], Ids(Product.Starter, Product.NoAds));
            Assert.That(events, Is.Empty);
        }

        [Test]
        public void NoRefundsAreReadFromTheAppStoreOrFromAStoreNotReady()
        {
            ReadyFlow(android: false).Owned(new string[0], new string[0]);
            Flow().Owned(new string[0], new string[0]);
            Assert.That(events, Is.Empty);
        }

        [Test]
        public void TheAppStoreRevokesAProductByName()
        {
            var flow = ReadyFlow(android: false);
            flow.Revoke(Product.NoAds);
            Assert.That(events, Is.EqualTo(new[] { "revoked NoAds" }));
            Assert.That(flow.CanRestore, Is.True);
        }
    }
}
