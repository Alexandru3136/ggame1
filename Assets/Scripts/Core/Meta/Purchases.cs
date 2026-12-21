using System;

namespace CatConveyor.Core
{
    /// <summary>What the player owns that purchases change: the profile.</summary>
    public interface IBuyer
    {
        Wallet Wallet { get; }
        Collection Collection { get; }
        BoosterInventory Boosters { get; }
        bool NoAds { get; set; }
        bool StarterBought { get; set; }
    }

    /// <summary>
    /// Gives what each paid product holds, whenever the store says it was paid: coins, the starter
    /// pack's breed and boosters, the No Ads flag. A one-time product already owned gives nothing
    /// again, so the store may report it on every launch. A refunded No Ads is taken back; a refunded
    /// starter pack keeps what it gave, which was likely spent already.
    /// </summary>
    public sealed class Purchases
    {
        private readonly Rng rng;
        private readonly IBuyer profile;

        /// <param name="rng">Picks the starter pack's breed; by default seeded from the clock.</param>
        public Purchases(IBuyer profile, IPurchaseService store, Rng rng = null)
        {
            this.profile = profile;
            this.rng = rng ?? new Rng((ulong)DateTime.Now.Ticks);
            store.Paid += Deliver;
            store.Revoked += TakeBack;
        }

        /// <summary>
        /// Raised after a purchase was given, before the store hears it was delivered: handlers save
        /// the profile.
        /// </summary>
        public event Action<PurchaseResult> Delivered;

        /// <summary>Raised after a refunded No Ads was taken back: handlers save the profile.</summary>
        public event Action TookBack;

        /// <summary>A one-time product already bought.</summary>
        public bool Owned(Product product) =>
            product == Product.NoAds ? profile.NoAds : product == Product.Starter && profile.StarterBought;

        private void Deliver(Product product)
        {
            if (Owned(product)) return;
            if (product == Product.NoAds) profile.NoAds = true;
            if (product == Product.Starter) profile.StarterBought = true;
            Delivered?.Invoke(Store.Grant(product, profile.Wallet, profile.Collection, profile.Boosters, rng));
        }

        private void TakeBack(Product product)
        {
            if (product != Product.NoAds || !profile.NoAds) return;
            profile.NoAds = false;
            TookBack?.Invoke();
        }

        /// <summary>The thank-you line for a purchase.</summary>
        public static string Received(PurchaseResult result) =>
            result.Product == Product.NoAds ? Texts.NoAdsBought : Texts.GotPack(result.Coins, result.Boosters, result.Breed?.Id);
    }
}
