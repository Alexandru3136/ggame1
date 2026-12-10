#if UNITY_IAP
using System;
using System.Collections.Generic;
using System.Linq;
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
    /// counts as ready: it would sell for nothing.
    /// </summary>
    public sealed class UnityPurchaseService : IPurchaseService
    {
        private readonly StoreController store = UnityIAPServices.StoreController();
        private readonly Dictionary<Product, string> prices = new Dictionary<Product, string>();
        private Product? buying;
        private Action<bool> done;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register() => Game.Billing.Real = () => new UnityPurchaseService();

        private UnityPurchaseService()
        {
            store.OnStoreDisconnected += failure => Fail($"store disconnected: {failure.Message}");
            store.OnProductsFetched += Fetched;
            store.OnProductsFetchFailed += failure => Fail($"products not fetched: {failure.FailureReason}");
            store.OnPurchasesFetched += Owned;
            store.OnPurchasePending += Pending;
            store.OnPurchaseFailed += order => Finish(false, $"purchase failed: {order.FailureReason} {order.Details}");
            store.OnPurchaseDeferred += _ => Finish(false, "purchase waits for approval");
            store.ProcessPendingOrdersOnPurchasesFetched(true);
            Connect();
        }

        public event Action<Product> Paid;

        public bool Ready { get; private set; }

        public bool Showing => done != null;

        public bool CanRestore => Application.platform == RuntimePlatform.IPhonePlayer;

        public string Price(Product product) => prices.TryGetValue(product, out var price) ? price : null;

        public void Buy(Product product, Action<bool> finished)
        {
            if (!Ready || Showing)
            {
                finished(false);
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

        private async void Connect()
        {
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
            Debug.Log($"Billing: {prices.Count} products for sale on {storeName}.");
            store.FetchPurchases();
        }

        // One-time products the player owns, on every launch: given again only if the save lost them.
        private void Owned(Orders orders)
        {
            foreach (var order in orders.ConfirmedOrders)
                foreach (var product in Products(order))
                    if (Store.OneTime(product)) Paid?.Invoke(product);
        }

        private void Pending(PendingOrder order)
        {
            var products = Products(order).ToList();
            foreach (var product in products) Paid?.Invoke(product);
            store.ConfirmPurchase(order);
            if (buying is Product wanted && products.Contains(wanted)) Finish(true, null);
        }

        private static IEnumerable<Product> Products(Order order) =>
            order.CartOrdered.Items()
                .Select(item => Store.FromName(item.Product.definition.id))
                .Where(p => p.HasValue)
                .Select(p => p.Value);

        private void Finish(bool paid, string problem)
        {
            if (problem != null) Debug.Log($"Billing: {problem}");
            var callback = done;
            done = null;
            buying = null;
            callback?.Invoke(paid);
        }

        private void Fail(string problem)
        {
            Ready = false;
            Finish(false, problem);
        }
    }
}
#endif
