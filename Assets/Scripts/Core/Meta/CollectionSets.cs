using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// The collection's prizes: every cat of a rarity owned pays coins and an accessory no coins can buy, once.
    /// A prize counts as taken when its accessory is in the wardrobe, so the save needs nothing more, and a set
    /// completed before the prizes came pays too.
    /// </summary>
    public static class CollectionSets
    {
        private static readonly int[] Paid = { 300, 1000, 2500, 5000 };
        private static readonly Accessory[] Given = { Accessory.Bell, Accessory.Headphones, Accessory.Halo, Accessory.Laurel };

        public static IReadOnlyList<Rarity> All { get; } = (Rarity[])Enum.GetValues(typeof(Rarity));

        /// <summary>The accessories only the sets give, by rarity.</summary>
        public static IReadOnlyList<Accessory> Gifts => Given;

        public static int Coins(Rarity rarity) => Paid[(int)rarity];
        public static Accessory Gift(Rarity rarity) => Given[(int)rarity];

        /// <summary>The set that gives an accessory; null for any other.</summary>
        public static Rarity? Of(Accessory accessory)
        {
            var index = Array.IndexOf(Given, accessory);
            return index < 0 ? (Rarity?)null : (Rarity)index;
        }

        /// <summary>How many cats of a rarity are owned, and how many there are.</summary>
        public static (int Owned, int All) Progress(Collection collection, Rarity rarity)
        {
            var (owned, all) = (0, 0);
            foreach (var breed in Breeds.All)
            {
                if (breed.Rarity != rarity) continue;
                all++;
                if (collection.Owns(breed.Id)) owned++;
            }
            return (owned, all);
        }

        public static bool Taken(Wardrobe wardrobe, Rarity rarity) => wardrobe.Owns(Gift(rarity));

        /// <summary>Whether a set is complete and its prize still waits.</summary>
        public static bool Ready(Collection collection, Wardrobe wardrobe, Rarity rarity)
        {
            if (Taken(wardrobe, rarity)) return false;
            var (owned, all) = Progress(collection, rarity);
            return owned == all;
        }

        /// <summary>Whether any prize waits. Asked every frame by the HUD.</summary>
        public static bool AnyReady(Collection collection, Wardrobe wardrobe)
        {
            for (var r = 0; r < Given.Length; r++) if (Ready(collection, wardrobe, (Rarity)r)) return true;
            return false;
        }

        /// <summary>Takes a complete set's prize: its coins, and its accessory put on every cat; false, changing nothing, if it is not ready.</summary>
        public static bool Claim(Collection collection, Wardrobe wardrobe, Wallet wallet, Rarity rarity)
        {
            if (!Ready(collection, wardrobe, rarity)) return false;
            wallet.Add(Coins(rarity));
            wardrobe.Give(Gift(rarity));
            return true;
        }
    }
}
