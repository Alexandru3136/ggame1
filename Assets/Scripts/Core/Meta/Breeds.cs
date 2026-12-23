using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    public enum Rarity { Common, Rare, Epic, Legendary }

    /// <summary>A cat breed: the face printed on the balls. Cosmetic only, and not tied to any color.</summary>
    public sealed class Breed
    {
        public Breed(string id, Rarity rarity)
        {
            Id = id;
            Rarity = rarity;
        }

        public string Id { get; }
        public Rarity Rarity { get; }
    }

    /// <summary>The roster of 24 breeds and the per-rarity capsule numbers.</summary>
    public static class Breeds
    {
        public static readonly IReadOnlyList<Breed> All = new[]
        {
            C("ginger"), C("british"), C("black"), C("white"), C("chocolate"),
            new Breed("persian", Rarity.Rare), new Breed("russian", Rarity.Rare), new Breed("tuxedo", Rarity.Rare),
            new Breed("siamese", Rarity.Rare), new Breed("bengal", Rarity.Rare),
            new Breed("calico", Rarity.Epic), new Breed("scottish", Rarity.Epic), new Breed("bombay", Rarity.Epic),
            new Breed("ragdoll", Rarity.Epic), new Breed("abyssinian", Rarity.Epic),
            new Breed("maneki", Rarity.Legendary), new Breed("galaxy", Rarity.Legendary),
            // Added after the launch 17: always at the end, so the saved collection and the faces' order stay.
            C("silver"), C("cream"), new Breed("mainecoon", Rarity.Rare), new Breed("sphynx", Rarity.Rare),
            new Breed("tortie", Rarity.Epic), new Breed("turkishvan", Rarity.Epic), new Breed("rainbow", Rarity.Legendary)
        };

        /// <summary>Capsule odds in percent, by rarity; they sum to 100 and are shown to players.</summary>
        public static int OddsPercent(Rarity rarity) => new[] { 60, 28, 10, 2 }[(int)rarity];

        /// <summary>Coins a duplicate converts to, by rarity.</summary>
        public static int DuplicateCoins(Rarity rarity) => new[] { 25, 60, 150, 500 }[(int)rarity];

        /// <summary>
        /// The fixed price of a breed bought by name in the collection, by rarity: far above what its duplicate
        /// gives back. Fine to sell for coins, since nothing about it is random (docs/AGE_RATING.md).
        /// </summary>
        public static int Price(Rarity rarity) => new[] { 600, 1500, 4000, 10000 }[(int)rarity];

        public static Breed Get(string id) =>
            All.FirstOrDefault(b => b.Id == id) ?? throw new ArgumentException($"Unknown breed '{id}'.", nameof(id));

        public static IEnumerable<Breed> OfRarity(Rarity rarity) => All.Where(b => b.Rarity == rarity);

        private static Breed C(string id) => new Breed(id, Rarity.Common);
    }
}
