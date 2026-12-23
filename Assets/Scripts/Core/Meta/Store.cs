using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>What the store sells for real money (in-app purchases).</summary>
    public enum Product { CoinsSmall, CoinsMedium, CoinsLarge, NoAds, Starter }

    /// <summary>What a purchase gave: coins (from the pack, or for a breed already owned), a new breed and boosters, if any.</summary>
    public readonly struct PurchaseResult
    {
        public PurchaseResult(Product product, int coins, Breed breed, int boosters = 0)
        {
            Product = product;
            Coins = coins;
            Breed = breed;
            Boosters = boosters;
        }

        public Product Product { get; }
        public int Coins { get; }
        /// <summary>The rare breed of the starter pack; null for any other product.</summary>
        public Breed Breed { get; }
        /// <summary>How many of each booster it gave (the starter pack); 0 for any other product.</summary>
        public int Boosters { get; }
    }

    /// <summary>
    /// The store behind the coins "+", per the GDD: three coin packs, No Ads (interstitials and the banner;
    /// rewarded ads stay), a one-time starter pack from level 6, and a few free coins a day for a
    /// rewarded ad. Prices come from the store (Google Play, App Store), not from here.
    /// </summary>
    public static class Store
    {
        public static int FreeCoins => Tuning.Current.FreeCoins;
        public static int FreeCoinsPerDay => Tuning.Current.FreeCoinsPerDay;
        /// <summary>The starter pack is offered once the player has passed this level.</summary>
        public static int StarterAfterLevel => Tuning.Current.StarterAfterLevel;
        public static int StarterCoins => Tuning.Current.StarterCoins;
        public static int StarterBoosters => Tuning.Current.StarterBoosters;

        /// <summary>The coin packs, smallest first.</summary>
        public static IReadOnlyList<Product> CoinPacks { get; } = new[] { Product.CoinsSmall, Product.CoinsMedium, Product.CoinsLarge };

        /// <summary>Coins a product pays.</summary>
        public static int Coins(Product product)
        {
            switch (product)
            {
                case Product.CoinsSmall: return 1000;
                case Product.CoinsMedium: return 3000;
                case Product.CoinsLarge: return 8000;
                case Product.Starter: return StarterCoins;
                case Product.NoAds: return 0;
                default: throw new ArgumentOutOfRangeException(nameof(product));
            }
        }

        /// <summary>The analytics id of a product, and its product id in Google Play and App Store Connect.</summary>
        public static string Name(Product product)
        {
            switch (product)
            {
                case Product.CoinsSmall: return "coins_small";
                case Product.CoinsMedium: return "coins_medium";
                case Product.CoinsLarge: return "coins_large";
                case Product.NoAds: return "no_ads";
                case Product.Starter: return "starter";
                default: throw new ArgumentOutOfRangeException(nameof(product));
            }
        }

        /// <summary>The product with store id <paramref name="name"/>, or null for one the game does not sell.</summary>
        public static Product? FromName(string name)
        {
            foreach (Product product in Enum.GetValues(typeof(Product)))
                if (Name(product) == name) return product;
            return null;
        }

        /// <summary>Whether a product can be bought only once (No Ads and the starter pack).</summary>
        public static bool OneTime(Product product) => product == Product.NoAds || product == Product.Starter;

        /// <summary>
        /// The one-time products missing from a store's full list of what the player owns: refunded or
        /// revoked since they were bought.
        /// </summary>
        public static IEnumerable<Product> Lost(IEnumerable<Product> owned)
        {
            var kept = new HashSet<Product>(owned);
            return ((Product[])Enum.GetValues(typeof(Product))).Where(p => OneTime(p) && !kept.Contains(p));
        }

        /// <summary>The product a store id names, exactly or inside a longer id (StoreKit's), or null.</summary>
        public static Product? Within(string id) =>
            FromName(id) ?? ((Product[])Enum.GetValues(typeof(Product))).Select(p => (Product?)p).FirstOrDefault(p => id != null && id.Contains(Name(p.Value)));

        /// <summary>Whether the starter pack shows: past <see cref="StarterAfterLevel"/> and not bought yet.</summary>
        public static bool StarterOffered(int reachedLevel, bool bought) => !bought && reachedLevel > StarterAfterLevel;

        /// <summary>
        /// The cat in the starter pack: the first rare breed the player lacks, so the store names it before the
        /// payment and nothing in it is left to chance; null when they own them all (its coins come instead).
        /// </summary>
        public static Breed StarterBreed(Collection collection) =>
            Breeds.OfRarity(Rarity.Rare).FirstOrDefault(b => !collection.Owns(b.Id));

        /// <summary>
        /// Gives what a paid product holds: its coins and, for the starter pack, <see cref="StarterBoosters"/>
        /// of each booster and a rare breed the player does not own (its duplicate coins if they own
        /// every rare one). No Ads is a flag the caller keeps.
        /// </summary>
        public static PurchaseResult Grant(Product product, Wallet wallet, Collection collection, BoosterInventory boosters)
        {
            var coins = Coins(product);
            Breed breed = null;
            var given = 0;
            if (product == Product.Starter)
            {
                given = StarterBoosters;
                foreach (var booster in BoosterInventory.All) boosters.Add(booster, given);
                breed = StarterBreed(collection);
                if (breed != null) collection.Add(breed.Id);
                else coins += Breeds.DuplicateCoins(Rarity.Rare);
            }
            wallet.Add(coins);
            return new PurchaseResult(product, coins, breed, given);
        }

        /// <summary>
        /// How many free-coin ads are left today, given the day of the last one and how many were taken
        /// that day. None while the saved day is after today (the clock was turned back).
        /// </summary>
        public static int FreeCoinsLeft(string day, int taken, DateTime localNow) =>
            day == AdRules.Day(localNow) ? Math.Max(0, FreeCoinsPerDay - taken)
            : AdRules.AheadOf(day, localNow) ? 0 : FreeCoinsPerDay;

        /// <summary>Counts one free-coin ad today: returns the day and the count to save.</summary>
        public static (string Day, int Taken) TakeFreeCoins(string day, int taken, DateTime localNow)
        {
            var today = AdRules.Day(localNow);
            return (today, day == today ? taken + 1 : 1);
        }
    }
}
