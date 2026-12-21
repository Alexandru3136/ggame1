using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// The one seam between the game and a store's billing (Google Play Billing, StoreKit). What a
    /// purchase gives is handed out only on <see cref="Paid"/>, which can come at any time: right
    /// after <see cref="Buy"/>, at the next launch for a payment that finished late, or for a
    /// one-time product the store says the player already owns (a new install, a restore).
    /// </summary>
    public interface IPurchaseService
    {
        /// <summary>True once the store answered with its products and prices.</summary>
        bool Ready { get; }

        /// <summary>The price as the store shows it, in the player's currency; null until <see cref="Ready"/>.</summary>
        string Price(Product product);

        /// <summary>True while the store's sheet covers the screen.</summary>
        bool Showing { get; }

        /// <summary>
        /// Asks the store to buy <paramref name="product"/>; <paramref name="done"/> gets how it ended.
        /// </summary>
        void Buy(Product product, Action<PurchaseOutcome> done);

        /// <summary>Asks the store again now if it is not <see cref="Ready"/>; it also retries by itself.</summary>
        void Reconnect();

        /// <summary>
        /// A product was paid for. Handlers give it and save before they return: the store is told
        /// the purchase was delivered only after, and repeats it at the next launch otherwise.
        /// </summary>
        event Action<Product> Paid;

        /// <summary>
        /// A new order was paid with real money, at the store's price: once per order, never for a
        /// product the store only lists as owned. Comes before <see cref="Paid"/>.
        /// </summary>
        event Action<Sale> Sold;

        /// <summary>The store took back a one-time product (refunded or revoked); handlers remove it and save.</summary>
        event Action<Product> Revoked;

        /// <summary>True where the player restores purchases by hand (the App Store asks for a button).</summary>
        bool CanRestore { get; }

        /// <summary>Asks the store for the one-time products already bought; they come as <see cref="Paid"/>.</summary>
        void Restore(Action<bool> done);
    }
}
