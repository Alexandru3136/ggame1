using System;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>
    /// Gives what each paid product holds, whenever the store says it was paid: coins, the starter
    /// pack's breed and boosters, the No Ads flag. A one-time product already owned gives nothing
    /// again, so the store may report it on every launch.
    /// </summary>
    public sealed class Purchases
    {
        private readonly Rng rng = new Rng((ulong)DateTime.Now.Ticks);
        private readonly Profile profile;

        public Purchases(Profile profile, IPurchaseService store)
        {
            this.profile = profile;
            store.Paid += Deliver;
        }

        /// <summary>
        /// Raised after a purchase was given, before the store hears it was delivered: handlers save
        /// the profile.
        /// </summary>
        public event Action<PurchaseResult> Delivered;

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

        /// <summary>The thank-you line for a purchase.</summary>
        public static string Received(PurchaseResult result)
        {
            if (result.Product == Product.NoAds) return "Gata: nu mai vezi reclame între niveluri.";
            var coins = $"{StoreScreen.Coins(result.Coins)} monede";
            var boosters = result.Boosters > 0 ? $", {result.Boosters} din fiecare booster" : "";
            return result.Breed == null ? $"Ai primit {coins}{boosters}." : $"Ai primit {coins}{boosters} și pe {BreedText.Name(result.Breed.Id)}!";
        }
    }
}
