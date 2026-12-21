using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary>A <see cref="BillingFlow"/> on a fake store, and what it reported.</summary>
    public abstract class BillingFixture
    {
        protected sealed class FakeStore : IStoreCalls
        {
            public readonly List<string> Calls = new List<string>();
            public readonly List<(int Seconds, Action Then)> Waits = new List<(int, Action)>();
            public readonly List<string> Warnings = new List<string>();
            public IReadOnlyList<(string Id, bool OneTime)> Listed;
            public void Connect() => Calls.Add("connect");
            public void FetchProducts(IReadOnlyList<(string Id, bool OneTime)> products) { Listed = products; Calls.Add("products"); }
            public void FetchPurchases() => Calls.Add("purchases");
            public void Purchase(string id) => Calls.Add($"buy {id}");
            public void Restore(Action<bool, string> done) => done(false, "no network");
            public void Later(int seconds, Action then) => Waits.Add((seconds, then));
            public void Log(string message) { }
            public void Warn(string message) => Warnings.Add(message);
        }

        // NUnit keeps one instance for all the tests.
        protected readonly List<string> events = new List<string>();
        protected FakeStore calls;

        [SetUp]
        public void Clear() => events.Clear();

        protected int Connects => calls.Calls.Count(c => c == "connect");

        protected BillingFlow Flow(bool android = true)
        {
            calls = new FakeStore();
            var flow = new BillingFlow(calls, restoreByHand: !android, refundsByAbsence: android);
            flow.Paid += p => events.Add($"paid {p}");
            flow.Revoked += p => events.Add($"revoked {p}");
            flow.Sold += s => events.Add($"sold {s.Product}");
            return flow;
        }

        protected BillingFlow ReadyFlow(bool android = true)
        {
            var flow = Flow(android);
            flow.Connect();
            flow.Connected();
            flow.Fetched("GooglePlay", Enum.GetValues(typeof(Product)).Cast<Product>().Select(p => (Store.Name(p), true, $"{p} price")));
            return flow;
        }

        protected static string[] Ids(params Product[] products) => products.Select(Store.Name).ToArray();
    }
}
