using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// The breeds a player owns and which one is printed on each gameplay color. Any owned breed
    /// can go on any color, even on several at once: the shell color, not the face, is what plays.
    /// </summary>
    public sealed class Collection
    {
        private readonly HashSet<string> owned;
        private readonly Dictionary<Coat, string> equipped;

        /// <summary>A new player: the first five commons, one on each color; the later commons come like the rest.</summary>
        public Collection() : this(Starters.Select(b => b.Id), Starters.Zip(AllCoats, (b, c) => (c, b.Id)).ToDictionary(p => p.c, p => p.Id))
        {
        }

        /// <summary>Restores a saved collection; unknown or unowned equipped breeds fall back to the first owned one.</summary>
        public Collection(IEnumerable<string> ownedIds, IReadOnlyDictionary<Coat, string> equippedIds)
        {
            owned = new HashSet<string>(ownedIds.Where(id => Breeds.All.Any(b => b.Id == id)));
            if (owned.Count == 0) throw new ArgumentException("A collection owns at least one breed.", nameof(ownedIds));
            var fallback = Breeds.All.First(b => owned.Contains(b.Id)).Id;
            equipped = AllCoats.ToDictionary(c => c, c => equippedIds.TryGetValue(c, out var id) && owned.Contains(id) ? id : fallback);
        }

        public static IReadOnlyList<Coat> AllCoats { get; } = (Coat[])Enum.GetValues(typeof(Coat));

        private static IReadOnlyList<Breed> Starters { get; } = Breeds.OfRarity(Rarity.Common).Take(AllCoats.Count).ToList();

        public IReadOnlyCollection<string> Owned => owned;
        public bool Owns(string breedId) => owned.Contains(breedId);
        public string EquippedOn(Coat coat) => equipped[coat];

        /// <summary>Prints an owned breed on a color. Returns false, changing nothing, for a breed not owned.</summary>
        public bool Equip(Coat coat, string breedId)
        {
            if (!owned.Contains(breedId)) return false;
            equipped[coat] = breedId;
            return true;
        }

        /// <summary>Buys a breed the player picked for its <see cref="Breeds.Price"/>; false, changing nothing, if it is owned or the coins are short.</summary>
        public bool Buy(string breedId, Wallet wallet)
        {
            var price = Breeds.Price(Breeds.Get(breedId).Rarity);
            return !owned.Contains(breedId) && wallet.TrySpend(price) && owned.Add(breedId);
        }

        /// <summary>Adds a breed; returns false if it was already owned.</summary>
        public bool Add(string breedId)
        {
            Breeds.Get(breedId);
            return owned.Add(breedId);
        }
    }
}
