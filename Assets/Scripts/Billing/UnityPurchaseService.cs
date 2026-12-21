#if UNITY_IAP
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CatConveyor.Core;
using CatConveyor.Game;
using UnityEngine;
using UnityEngine.Purchasing;
using IPurchaseService = CatConveyor.Core.IPurchaseService;
using Product = CatConveyor.Core.Product;
using Store = CatConveyor.Core.Store;
using StoreProduct = UnityEngine.Purchasing.Product;

namespace CatConveyor.Billing
{
    /// <summary>
    /// Google Play Billing and StoreKit through Unity IAP 5, compiled only when the package is
    /// installed (the UNITY_IAP define). The products are the ones in <see cref="Store"/>, with
    /// <see cref="Store.Name"/> as their id in both stores; coin packs are consumable, No Ads and
    /// the starter pack are not. A paid order is given (<see cref="Paid"/>) and only then confirmed,
    /// so one cut short by a crash comes back at the next launch. Unity IAP's own FakeStore never
    /// counts as ready: it would sell for nothing. A store that does not answer, or drops the
    /// connection, is asked again after 2, 4, 8 … seconds, up to a minute (<see cref="PurchaseText.RetrySeconds"/>),
    /// and at once when the store screen opens. On Android a new order is given only if its receipt
    /// passes <see cref="ReceiptCheck"/>; one that fails is never confirmed, so Google Play refunds it.
    /// Confirmed orders carry no receipt; they passed the check before they were confirmed. Refunds:
    /// Google Play drops a refunded product from the purchases listed at launch, and StoreKit reports
    /// a revoked one; either way it comes out of <see cref="Revoked"/>.
    /// </summary>
    public sealed class UnityPurchaseService : IPurchaseService
    {
        private readonly StoreController store = UnityIAPServices.StoreController();
        private readonly Dictionary<Product, string> prices = new Dictionary<Product, string>();
        private readonly ReceiptCheck receipts = new ReceiptCheck();
        private Product? buying;
        private Action<PurchaseOutcome> done;
        private bool connecting, retryDue;
        private int failedTries;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register() => Game.Billing.Real = () => new UnityPurchaseService();

        private UnityPurchaseService()
        {
            store.OnStoreDisconnected += failure => Fail($"store disconnected: {failure.Message}");
            store.OnProductsFetched += Fetched;
            store.OnProductsFetchFailed += failure => Fail($"products not fetched: {failure.FailureReason}");
            store.OnPurchasesFetched += Owned;
            store.OnPurchasePending += Pending;
            store.OnPurchaseFailed += order => Finish(order.FailureReason == PurchaseFailureReason.UserCancelled ? PurchaseOutcome.Cancelled : PurchaseOutcome.Failed,
                $"purchase failed: {order.FailureReason} {order.Details}");
            store.OnPurchaseDeferred += _ => Finish(PurchaseOutcome.Pending, "purchase waits for approval");
            store.ProcessPendingOrdersOnPurchasesFetched(true);
            if (Application.platform == RuntimePlatform.IPhonePlayer && store.AppleStoreExtendedPurchaseService is { } apple)
                apple.OnEntitlementRevoked += id => { if (Store.Within(id) is Product p) Revoked?.Invoke(p); };
            Connect();
        }

        public event Action<Product> Paid;

        public event Action<Product> Revoked;
        public event Action<Sale> Sold;

        public bool Ready { get; private set; }

        public bool Showing => done != null;

        public bool CanRestore => Application.platform == RuntimePlatform.IPhonePlayer;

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
            store.PurchaseProduct(Store.Name(product));
        }

        public void Restore(Action<bool> finished) =>
            store.RestoreTransactions((success, error) =>
            {
                if (!success) Debug.LogWarning($"Billing: restore failed: {error}");
                finished(success);
            });

        public void Reconnect()
        {
            if (Ready || connecting) return;
            failedTries = 0;
            Connect();
        }

        private async void Connect()
        {
            connecting = true;
            try
            {
                await store.Connect();
                var products = Enum.GetValues(typeof(Product)).Cast<Product>()
                    .Select(p => new ProductDefinition(Store.Name(p), Store.OneTime(p) ? ProductType.NonConsumable : ProductType.Consumable))
                    .ToList();
                store.FetchProductsWithNoRetries(products);
            }
            catch (Exception e)
            {
                Fail($"connect failed: {e.Message}");
            }
        }

        private void Fetched(List<StoreProduct> products)
        {
            connecting = false;
            var storeName = UnityIAPServices.GetDefaultStore();
            if (storeName != null && storeName.IndexOf("fake", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Debug.LogWarning($"Billing: Unity IAP's {storeName} is not a real store; nothing is for sale through it.");
                return;
            }
            foreach (var product in products)
                if (product.availableToPurchase && Store.FromName(product.definition.id) is Product ours)
                    prices[ours] = product.metadata.localizedPriceString;
            Ready = prices.Count > 0;
            if (Ready) failedTries = 0;
            Debug.Log($"Billing: {prices.Count} products for sale on {storeName}.");
            store.FetchPurchases();
        }

        // One-time products the player owns, on every launch: given again only if the save lost them.
        private void Owned(Orders orders)
        {
            foreach (var order in orders.ConfirmedOrders)
                foreach (var product in Products(order))
                    if (Store.OneTime(product)) Paid?.Invoke(product);
            // Google Play lists every product the player still owns; one missing was refunded.
            if (Ready && Application.platform == RuntimePlatform.Android)
                foreach (var product in Store.Lost(orders.ConfirmedOrders.Concat<Order>(orders.PendingOrders).SelectMany(Products).ToList()))
                    Revoked?.Invoke(product);
        }

        private void Pending(PendingOrder order)
        {
            var products = Products(order).ToList();
            var wanted = buying is Product p && products.Contains(p);
            if (!receipts.Genuine(order))
            {
                if (wanted) Finish(PurchaseOutcome.Failed, "the order's receipt failed the check");
                return;
            }
            foreach (var item in order.CartOrdered.Items()) // Only new orders are sold; owned ones listed at launch are not.
                if (Store.FromName(item.Product.definition.id) is Product sold)
                    Sold?.Invoke(new Sale(sold, item.Product.metadata.localizedPrice, item.Product.metadata.isoCurrencyCode));
            foreach (var product in products) Paid?.Invoke(product);
            store.ConfirmPurchase(order);
            if (wanted) Finish(PurchaseOutcome.Paid, null);
        }

        private static IEnumerable<Product> Products(Order order) =>
            order.CartOrdered.Items()
                .Select(item => Store.FromName(item.Product.definition.id))
                .Where(p => p.HasValue)
                .Select(p => p.Value);

        private void Finish(PurchaseOutcome outcome, string problem)
        {
            if (problem != null) Debug.Log($"Billing: {problem}");
            var callback = done;
            done = null;
            buying = null;
            callback?.Invoke(outcome);
        }

        private void Fail(string problem)
        {
            Ready = false;
            connecting = false;
            Finish(PurchaseOutcome.Failed, problem);
            RetryLater();
        }

        // Unity's synchronization context brings the await back to the main thread.
        private async void RetryLater()
        {
            if (retryDue) return;
            retryDue = true;
            var seconds = PurchaseText.RetrySeconds(failedTries++);
            Debug.Log($"Billing: asking the store again in {seconds} s.");
            await Task.Delay(seconds * 1000);
            retryDue = false;
            if (!Ready && !connecting) Connect();
        }
    }
}
#endif
