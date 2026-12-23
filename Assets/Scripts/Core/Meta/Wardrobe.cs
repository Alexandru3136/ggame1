using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>Something the cats wear on their faces, bought once with coins or won (<see cref="Wardrobe"/>).</summary>
    public enum Accessory
    {
        None, Bow, Flower, Glasses, BowTie, PartyHat, Crown, Scarf, WoollyHat, FlowerCrown, Butterfly, Sunglasses, StrawHat, MapleLeaf, WitchHat,
        Bell, Headphones, Halo, Laurel,
    }

    /// <summary>
    /// The accessories: bought once with coins, one worn (or none) by the cats of each ball color, the
    /// same on all or a different one on each, drawn on the faces by <see cref="AccessoryArt"/>. Over 11,000 coins in all, a sink for the coins that keep
    /// coming once the collection is full (RELEASE_AUDIT M13). Twelve more are only won: two in each
    /// season festival (<see cref="Festivals"/>) and one for each full rarity of the collection (<see cref="CollectionSets"/>).
    /// </summary>
    public sealed class Wardrobe
    {
        /// <summary>The accessories for sale, cheapest first.</summary>
        public static IReadOnlyList<Accessory> ForSale { get; } = new[]
            { Accessory.Bow, Accessory.Flower, Accessory.Glasses, Accessory.BowTie, Accessory.PartyHat, Accessory.Crown };

        /// <summary>The accessories only won: the festivals', in their order, then the collection sets'.</summary>
        public static IReadOnlyList<Accessory> Won { get; } = Festivals.All.SelectMany(Festivals.GiftsOf).Concat(CollectionSets.Gifts).ToList();

        private static readonly int[] Prices = { 0, 600, 900, 1200, 1500, 2000, 5000, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        private static readonly string[] Keys =
        {
            "none", "bow", "flower", "glasses", "bow_tie", "party_hat", "crown", "scarf", "woolly_hat",
            "flower_crown", "butterfly", "sunglasses", "straw_hat", "maple_leaf", "witch_hat",
            "bell", "headphones", "halo", "laurel",
        };

        private readonly HashSet<Accessory> owned;
        private readonly Dictionary<Coat, Accessory> worn = Collection.AllCoats.ToDictionary(c => c, c => Accessory.None);

        /// <summary>A new player: nothing bought, nothing worn.</summary>
        public Wardrobe() : this(Enumerable.Empty<Accessory>(), Accessory.None)
        {
        }

        /// <summary>Restores a saved wardrobe with one accessory on every color; one not owned is taken off.</summary>
        public Wardrobe(IEnumerable<Accessory> bought, Accessory wornByAll)
            : this(bought, Collection.AllCoats.ToDictionary(c => c, c => wornByAll))
        {
        }

        /// <summary>Restores a saved wardrobe, each color's accessory apart; one not owned, or a color missing, wears nothing.</summary>
        public Wardrobe(IEnumerable<Accessory> bought, IReadOnlyDictionary<Coat, Accessory> wornOn)
        {
            owned = new HashSet<Accessory>(bought.Where(a => a != Accessory.None));
            foreach (var coat in Collection.AllCoats)
                if (wornOn.TryGetValue(coat, out var accessory) && owned.Contains(accessory)) worn[coat] = accessory;
        }

        /// <summary>What the cats of a ball color wear; <see cref="Accessory.None"/> for nothing.</summary>
        public Accessory WornOn(Coat coat) => worn[coat];

        /// <summary>What every cat wears when all colors wear the same; null when they differ.</summary>
        public Accessory? Worn => worn.Values.Distinct().Count() == 1 ? worn[Collection.AllCoats[0]] : (Accessory?)null;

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

        /// <summary>
        /// Buys an accessory with coins and puts it on one color's cats, or every cat's when
        /// <paramref name="on"/> is null; false, changing nothing, if owned, not for sale or the coins are short.
        /// </summary>
        public bool Buy(Accessory accessory, Wallet wallet, Coat? on = null)
        {
            if (Owns(accessory) || !ForSale.Contains(accessory) || !wallet.TrySpend(Price(accessory))) return false;
            owned.Add(accessory);
            return Wear(accessory, on);
        }

        /// <summary>Gives a won accessory and puts it on every cat.</summary>
        public void Give(Accessory accessory)
        {
            if (accessory == Accessory.None) return;
            owned.Add(accessory);
            Wear(accessory);
        }

        /// <summary>
        /// Puts an owned accessory, or <see cref="Accessory.None"/> to take it off, on one color's cats, or
        /// every cat's when <paramref name="on"/> is null; false if not owned.
        /// </summary>
        public bool Wear(Accessory accessory, Coat? on = null)
        {
            if (!Owns(accessory)) return false;
            foreach (var coat in Collection.AllCoats)
                if (on == null || on == coat) worn[coat] = accessory;
            return true;
        }
    }
}
