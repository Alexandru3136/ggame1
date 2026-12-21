using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// What a real store's billing does, without its SDK (<see cref="IStoreCalls"/> is the SDK): the
    /// products and prices it answers with, a purchase and how it ends, orders paid late or listed as
    /// owned, refunds, and asking again after 2, 4, 8 … seconds, up to a minute, when the store does not
    /// answer. A paid order is given (<see cref="Paid"/>) and only then confirmed, so one cut short by a
    /// crash comes back at the next launch; an order whose receipt fails the check is never confirmed,
    /// so the store refunds it. A test store (Unity IAP's FakeStore) never counts as ready: it would
    /// sell for nothing.
    /// </summary>
    public sealed class BillingFlow : IPurchaseService
    {
        private readonly IStoreCalls calls;
        private readonly bool refundsByAbsence;
        private readonly Dictionary<Product, string> prices = new Dictionary<Product, string>();
        private Product? buying;
        private Action<PurchaseOutcome> done;
        private bool connecting, retryDue;
        private int failedTries;

        /// <param name="restoreByHand">The App Store: the player restores purchases with a button.</param>
        /// <param name="refundsByAbsence">Google Play: a refunded product is missing from the owned list.</param>
        public BillingFlow(IStoreCalls calls, bool restoreByHand, bool refundsByAbsence)
        {
            this.calls = calls;
            CanRestore = restoreByHand;
            this.refundsByAbsence = refundsByAbsence;
        }

        public event Action<Product> Paid;
        public event Action<Product> Revoked;
        public event Action<Sale> Sold;

        public bool Ready { get; private set; }
        public bool Showing => done != null;
        public bool CanRestore { get; }

        public string Price(Product product) => prices.TryGetValue(product, out var price) ? price : null;

        public void Buy(Product product, Action<PurchaseOutcome> finished)
        {
            if (!Ready || Showing)
            {
                finished(PurchaseOutcome.Failed);
                return;
            }
            buying = product;
            done = finished;
            calls.Purchase(Store.Name(product));
        }

        public void Restore(Action<bool> finished) =>
            calls.Restore((success, error) =>
            {
                if (!success) calls.Warn($"Billing: restore failed: {error}");
                finished(success);
            });

        public void Reconnect()
        {
            if (Ready || connecting) return;
            failedTries = 0;
            Connect();
        }

        /// <summary>Asks the store for its products; it answers with <see cref="Fetched"/> or <see cref="Fail"/>.</summary>
        public void Connect()
        {
            connecting = true;
            calls.Connect();
        }

        /// <summary>The SDK connected: every product, coin packs as consumables.</summary>
        public void Connected() =>
            calls.FetchProducts(Enum.GetValues(typeof(Product)).Cast<Product>().Select(p => (Store.Name(p), Store.OneTime(p))).ToList());

        /// <summary>The store's products: an id, whether it is for sale, and its price as shown.</summary>
        public void Fetched(string storeName, IEnumerable<(string Id, bool ForSale, string Price)> products)
        {
            connecting = false;
            if (storeName != null && storeName.IndexOf("fake", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                calls.Warn($"Billing: Unity IAP's {storeName} is not a real store; nothing is for sale through it.");
                return;
            }
            foreach (var (id, forSale, price) in products)
                if (forSale && Store.FromName(id) is Product ours)
                    prices[ours] = price;
            Ready = prices.Count > 0;
            if (Ready) failedTries = 0;
            calls.Log($"Billing: {prices.Count} products for sale on {storeName}.");
            calls.FetchPurchases();
        }

        /// <summary>
        /// The orders the player has, on every launch: confirmed one-time products are given again
        /// (only if the save lost them), and on Google Play a one-time product missing from them all
        /// was refunded.
        /// </summary>
        public void Owned(IReadOnlyList<string> confirmed, IReadOnlyList<string> pending)
        {
            foreach (var product in Ours(confirmed))
                if (Store.OneTime(product)) Paid?.Invoke(product);
            if (Ready && refundsByAbsence)
                foreach (var product in Store.Lost(Ours(confirmed.Concat(pending))).ToList())
                    Revoked?.Invoke(product);
        }

        /// <summary>
        /// A new order the store says is paid: given if its receipt passed the check, then confirmed
        /// (<paramref name="confirm"/>). Its sales are the products at the store's price.
        /// </summary>
        public void Pending(IReadOnlyList<string> ids, bool genuine, IEnumerable<Sale> sales, Action confirm)
        {
            var products = Ours(ids).ToList();
            var wanted = buying is Product p && products.Contains(p);
            if (!genuine)
            {
                if (wanted) Finish(PurchaseOutcome.Failed, "the order's receipt failed the check");
                return;
            }
            foreach (var sale in sales) Sold?.Invoke(sale);
            foreach (var product in products) Paid?.Invoke(product);
            confirm();
            if (wanted) Finish(PurchaseOutcome.Paid, null);
        }

        /// <summary>The store took a one-time product back (StoreKit's revoked entitlement).</summary>
        public void Revoke(Product product) => Revoked?.Invoke(product);

        /// <summary>The purchase did not go through: the player cancelled it, or it failed.</summary>
        public void PurchaseFailed(bool cancelled, string reason) =>
            Finish(cancelled ? PurchaseOutcome.Cancelled : PurchaseOutcome.Failed, $"purchase failed: {reason}");

        /// <summary>The purchase waits for someone's approval (Ask to Buy, a slow payment).</summary>
        public void Deferred() => Finish(PurchaseOutcome.Pending, "purchase waits for approval");

        /// <summary>The store did not connect, lost the connection or did not list its products.</summary>
        public void Fail(string problem)
        {
            Ready = false;
            connecting = false;
            Finish(PurchaseOutcome.Failed, problem);
            if (retryDue) return;
            retryDue = true;
            var seconds = PurchaseText.RetrySeconds(failedTries++);
            calls.Log($"Billing: asking the store again in {seconds} s.");
            calls.Later(seconds, () =>
            {
                retryDue = false;
                if (!Ready && !connecting) Connect();
            });
        }

        private static IEnumerable<Product> Ours(IEnumerable<string> ids) =>
            ids.Select(Store.FromName).Where(p => p.HasValue).Select(p => p.Value);

        private void Finish(PurchaseOutcome outcome, string problem)
        {
            if (problem != null) calls.Log($"Billing: {problem}");
            var callback = done;
            done = null;
            buying = null;
            callback?.Invoke(outcome);
        }
    }
}
