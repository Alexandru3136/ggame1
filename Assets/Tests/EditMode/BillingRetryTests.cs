using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary><see cref="BillingFlow"/>: a store that does not answer, asked again; restores.</summary>
    public class BillingRetryTests : BillingFixture
    {
        [Test]
        public void ALostConnectionEndsThePurchaseAndAsksAgainLater()
        {
            var flow = ReadyFlow();
            var outcomes = new List<PurchaseOutcome>();
            flow.Buy(Product.NoAds, outcomes.Add);
            flow.Fail("store disconnected");
            Assert.That(outcomes, Is.EqualTo(new[] { PurchaseOutcome.Failed }));
            Assert.That(flow.Ready, Is.False);
            Assert.That(calls.Waits.Select(w => w.Seconds), Is.EqualTo(new[] { 2 }));
            calls.Waits[0].Then();
            Assert.That(Connects, Is.EqualTo(2));
        }

        [Test]
        public void RetriesWaitLongerEachTimeUpToAMinuteAndNeverTwiceAtOnce()
        {
            var flow = Flow();
            flow.Connect();
            flow.Fail("connect failed");
            flow.Fail("products not fetched");
            Assert.That(calls.Waits, Has.Count.EqualTo(1));
            for (var i = 0; i < 6; i++)
            {
                calls.Waits.Last().Then();
                flow.Fail("connect failed");
            }
            Assert.That(calls.Waits.Select(w => w.Seconds), Is.EqualTo(new[] { 2, 4, 8, 16, 32, 60, 60 }));
        }

        [Test]
        public void AReconnectAsksAtOnceAndStartsTheWaitsOver()
        {
            var flow = Flow();
            flow.Connect();
            flow.Reconnect();
            Assert.That(Connects, Is.EqualTo(1), "Not while the store is being asked.");
            flow.Fail("connect failed");
            calls.Waits.Last().Then();
            flow.Fail("connect failed");
            flow.Reconnect();
            Assert.That(Connects, Is.EqualTo(3));
            calls.Waits.Last().Then();
            Assert.That(Connects, Is.EqualTo(3), "The wait ends while the store is being asked.");
            flow.Fail("connect failed");
            Assert.That(calls.Waits.Last().Seconds, Is.EqualTo(2));
        }

        [Test]
        public void AReadyStoreIsNotAskedAgain()
        {
            var flow = ReadyFlow();
            flow.Reconnect();
            Assert.That(Connects, Is.EqualTo(1));
        }

        [Test]
        public void AFailedRestoreSaysSo()
        {
            var results = new List<bool>();
            ReadyFlow(android: false).Restore(results.Add);
            Assert.That(results, Is.EqualTo(new[] { false }));
            Assert.That(calls.Warnings.Single(), Does.Contain("no network"));
        }
    }
}
