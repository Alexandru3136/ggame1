using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>Something every cat wears on its face, bought once with coins or won (<see cref="Wardrobe"/>).</summary>
    public enum Accessory
    {
        None, Bow, Flower, Glasses, BowTie, PartyHat, Crown, Scarf, WoollyHat, FlowerCrown, Butterfly, Sunglasses, StrawHat,
    }

    /// <summary>
    /// The accessories: bought once with coins, worn by every cat (one at a time, or none), drawn on
    /// the faces by <see cref="AccessoryArt"/>. Over 11,000 coins in all, a sink for the coins that keep
    /// coming once the collection is full (RELEASE_AUDIT M13). Six more are only won, two in each
    /// season festival (<see cref="Festivals"/>).
    /// </summary>
    public sealed class Wardrobe
    {
        /// <summary>The accessories for sale, cheapest first.</summary>
        public static IReadOnlyList<Accessory> ForSale { get; } = new[]
            { Accessory.Bow, Accessory.Flower, Accessory.Glasses, Accessory.BowTie, Accessory.PartyHat, Accessory.Crown };

        /// <summary>The accessories only won, in the festivals' order.</summary>
        public static IReadOnlyList<Accessory> Won { get; } = Festivals.All.SelectMany(Festivals.GiftsOf).ToList();

        private static readonly int[] Prices = { 0, 600, 900, 1200, 1500, 2000, 5000, 0, 0, 0, 0, 0, 0 };
        private static readonly string[] Keys =
        {
            "none", "bow", "flower", "glasses", "bow_tie", "party_hat", "crown", "scarf", "woolly_hat",
            "flower_crown", "butterfly", "sunglasses", "straw_hat",
        };

        private readonly HashSet<Accessory> owned;

        /// <summary>A new player: nothing bought, nothing worn.</summary>
        public Wardrobe() : this(Enumerable.Empty<Accessory>(), Accessory.None)
        {
        }

        /// <summary>Restores a saved wardrobe; an accessory worn but not owned is taken off.</summary>
        public Wardrobe(IEnumerable<Accessory> bought, Accessory worn)
        {
            owned = new HashSet<Accessory>(bought.Where(a => a != Accessory.None));
            Worn = owned.Contains(worn) ? worn : Accessory.None;
        }

        /// <summary>What every cat wears now; <see cref="Accessory.None"/> for nothing.</summary>
        public Accessory Worn { get; private set; }

        /// <summary>The accessories owned, in the shop's order, then the ones won.</summary>
        public IReadOnlyList<Accessory> Owned => ForSale.Concat(Won).Where(owned.Contains).ToList();

        /// <summary>"Nothing" is always there to wear.</summary>
        public bool Owns(Accessory accessory) => accessory == Accessory.None || owned.Contains(accessory);

        public static int Price(Accessory accessory) => Prices[(int)accessory];

        /// <summary>The save and analytics name of an accessory ("party_hat").</summary>
        public static string Key(Accessory accessory) => Keys[(int)accessory];

        public static Accessory? Parse(string key)
        {
            var index = Array.IndexOf(Keys, key);
            return index < 0 ? (Accessory?)null : (Accessory)index;
        }

        /// <summary>Buys an accessory with coins and puts it on; false, changing nothing, if owned, not for sale or the coins are short.</summary>
        public bool Buy(Accessory accessory, Wallet wallet)
        {
            if (Owns(accessory) || !ForSale.Contains(accessory) || !wallet.TrySpend(Price(accessory))) return false;
            owned.Add(accessory);
            Worn = accessory;
            return true;
        }

        /// <summary>Gives a won accessory and puts it on.</summary>
        public void Give(Accessory accessory)
        {
            if (accessory == Accessory.None) return;
            owned.Add(accessory);
            Worn = accessory;
        }

        /// <summary>Puts on an owned accessory, or <see cref="Accessory.None"/> to take it off; false if not owned.</summary>
        public bool Wear(Accessory accessory)
        {
            if (!Owns(accessory)) return false;
            Worn = accessory;
            return true;
        }
    }
}
