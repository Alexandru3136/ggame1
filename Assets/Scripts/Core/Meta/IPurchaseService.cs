using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// The one seam between the game and a store's billing (Google Play Billing, StoreKit). Calls
    /// are asynchronous: <paramref name="done"/> runs when the store's sheet closes. The prototype
    /// uses a simulated store; the real one gets its own implementation later, along with receipt
    /// checks and restoring No Ads on a new device.
    /// </summary>
    public interface IPurchaseService
    {
        /// <summary>The price as the store shows it, in the player's currency.</summary>
        string Price(Product product);

        /// <summary>True while the store's sheet covers the screen.</summary>
        bool Showing { get; }

        /// <summary>Asks the store to buy <paramref name="product"/>; <paramref name="done"/> gets true only if it was paid.</summary>
        void Buy(Product product, Action<bool> done);
    }
}
