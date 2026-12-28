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

        /// <summary>A new player: the first five commons, on the nine colors; the later commons come like the rest.</summary>
        public Collection() : this(Starters.Select(b => b.Id), new Dictionary<Coat, string>())
        {
        }

        /// <summary>Restores a saved collection; a color without a breed takes its first one, and an unknown or unowned breed
        /// falls back to the first owned.</summary>
        public Collection(IEnumerable<string> ownedIds, IReadOnlyDictionary<Coat, string> equippedIds)
        {
            owned = new HashSet<string>(ownedIds.Where(id => Breeds.All.Any(b => b.Id == id)));
            if (owned.Count == 0) throw new ArgumentException("A collection owns at least one breed.", nameof(ownedIds));
            var fallback = Breeds.All.First(b => owned.Contains(b.Id)).Id;
            equipped = AllCoats.ToDictionary(c => c, c => (equippedIds.TryGetValue(c, out var id) ? id : FirstOn(c)) is string breed && owned.Contains(breed) ? breed : fallback);
        }

        public static IReadOnlyList<Coat> AllCoats { get; } = (Coat[])Enum.GetValues(typeof(Coat));

        private static IReadOnlyList<Breed> Starters { get; } = Breeds.OfRarity(Rarity.Common).Take(5).ToList();

        // The starter on each color, in coat order: the last four colors share the first four's, each on a shell it stands out from.
        private static readonly int[] StarterOn = { 0, 1, 2, 3, 4, 3, 2, 0, 1 };

        private static string FirstOn(Coat coat) => Starters[StarterOn[(int)coat]].Id;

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
