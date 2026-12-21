using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>What <see cref="BillingFlow"/> asks of a store's SDK.</summary>
    public interface IStoreCalls
    {
        /// <summary>Connects; the SDK then calls <see cref="BillingFlow.Connected"/> or <see cref="BillingFlow.Fail"/>.</summary>
        void Connect();

        /// <summary>Lists the products by store id, one-time or consumable; the answer is <see cref="BillingFlow.Fetched"/>.</summary>
        void FetchProducts(IReadOnlyList<(string Id, bool OneTime)> products);

        /// <summary>Lists the orders the player has; the answer is <see cref="BillingFlow.Owned"/>.</summary>
        void FetchPurchases();

        void Purchase(string id);

        void Restore(Action<bool, string> done);

        /// <summary>Runs <paramref name="then"/> on the main thread after <paramref name="seconds"/>.</summary>
        void Later(int seconds, Action then);

        void Log(string message);

        void Warn(string message);
    }
}
