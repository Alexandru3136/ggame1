#if UNITY_IAP
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.Purchasing;
using Product = CatConveyor.Core.Product;
using Store = CatConveyor.Core.Store;

namespace CatConveyor.Billing
{
    /// <summary>
    /// Google Play Billing and StoreKit through Unity IAP 5, compiled only when the package is
    /// installed (the UNITY_IAP define). <see cref="BillingFlow"/> decides; this passes the SDK's
    /// answers to it and its requests to the SDK. The products are the ones in <see cref="Store"/>, with
    /// <see cref="Store.Name"/> as their id in both stores. On Android a new order is given only if
    /// its receipt passes <see cref="ReceiptCheck"/>. Refunds: Google Play drops a refunded product
    /// from the purchases listed at launch, and StoreKit reports a revoked one.
    /// </summary>
    public sealed class UnityPurchaseService : IStoreCalls
    {
        private readonly StoreController store = UnityIAPServices.StoreController();
        private readonly ReceiptCheck receipts = new ReceiptCheck();
        private readonly BillingFlow flow;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register() => Game.Billing.Real = () => new UnityPurchaseService().flow;

        private UnityPurchaseService()
        {
            var iPhone = Application.platform == RuntimePlatform.IPhonePlayer;
            flow = new BillingFlow(this, restoreByHand: iPhone, refundsByAbsence: Application.platform == RuntimePlatform.Android);
            store.OnStoreDisconnected += failure => flow.Fail($"store disconnected: {failure.Message}");
            store.OnProductsFetched += products => flow.Fetched(UnityIAPServices.GetDefaultStore(),
                products.Select(p => (p.definition.id, p.availableToPurchase, p.metadata.localizedPriceString)));
            store.OnProductsFetchFailed += failure => flow.Fail($"products not fetched: {failure.FailureReason}");
            store.OnPurchasesFetched += orders => flow.Owned(Ids(orders.ConfirmedOrders), Ids(orders.PendingOrders));
            store.OnPurchasePending += order => flow.Pending(Ids(new[] { order }), receipts.Genuine(order), Sales(order), () => store.ConfirmPurchase(order));
            store.OnPurchaseFailed += order => flow.PurchaseFailed(order.FailureReason == PurchaseFailureReason.UserCancelled, $"{order.FailureReason} {order.Details}");
            store.OnPurchaseDeferred += _ => flow.Deferred();
            store.ProcessPendingOrdersOnPurchasesFetched(true);
            if (iPhone && store.AppleStoreExtendedPurchaseService is { } apple)
                apple.OnEntitlementRevoked += id => { if (Store.Within(id) is Product p) flow.Revoke(p); };
            flow.Connect();
        }

        public async void Connect()
        {
            try
            {
                await store.Connect();
                flow.Connected();
            }
            catch (Exception e)
            {
                flow.Fail($"connect failed: {e.Message}");
            }
        }

        public void FetchProducts(IReadOnlyList<(string Id, bool OneTime)> products) =>
            store.FetchProductsWithNoRetries(products.Select(p => new ProductDefinition(p.Id, p.OneTime ? ProductType.NonConsumable : ProductType.Consumable)).ToList());

        public void FetchPurchases() => store.FetchPurchases();

        public void Purchase(string id) => store.PurchaseProduct(id);

        public void Restore(Action<bool, string> done) => store.RestoreTransactions((success, error) => done(success, error));

        // Unity's synchronization context brings the await back to the main thread.
        public async void Later(int seconds, Action then)
        {
            await Task.Delay(seconds * 1000);
            then();
        }

        public void Log(string message) => Debug.Log(message);

        public void Warn(string message) => Debug.LogWarning(message);

        private static List<string> Ids(IEnumerable<Order> orders) =>
            orders.SelectMany(order => order.CartOrdered.Items()).Select(item => item.Product.definition.id).ToList();

        // Only new orders are sold; owned ones listed at launch are not.
        private static IEnumerable<Sale> Sales(Order order) =>
            order.CartOrdered.Items()
                .Where(item => Store.FromName(item.Product.definition.id).HasValue)
                .Select(item => new Sale(Store.FromName(item.Product.definition.id).Value, item.Product.metadata.localizedPrice, item.Product.metadata.isoCurrencyCode))
                .ToList();
    }
}
#endif
