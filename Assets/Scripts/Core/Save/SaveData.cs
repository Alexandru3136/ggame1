using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Everything the game keeps between sessions: reached level, coins, owned and equipped breeds,
    /// settings, analytics consent and the tutorials already shown. Written as JSON by <see cref="SaveJson"/>; the game turns it into a
    /// <see cref="Wallet"/> and a <see cref="Collection"/> on load.
    /// </summary>
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int Version { get; set; } = CurrentVersion;
        /// <summary>The level the player is on (the next one to play).</summary>
        public int Level { get; set; } = 1;
        public int Coins { get; set; } = Economy.StartCoins;
        public List<string> Owned { get; set; } = new Collection().Owned.ToList();
        public Dictionary<Coat, string> Equipped { get; set; } = Collection.AllCoats.ToDictionary(c => c, new Collection().EquippedOn);
        public bool Sound { get; set; } = true;
        public bool Haptics { get; set; } = true;
        /// <summary>The day the last free capsule was taken (<see cref="AdRules.Day"/>); null if never.</summary>
        public string FreeCapsuleDay { get; set; }
        /// <summary>The tutorials already shown, by <see cref="Tutorials.Key"/>.</summary>
        public List<string> Tutorials { get; set; } = new List<string>();
        /// <summary>Whether the player agreed to send anonymous analytics; null until asked.</summary>
        public bool? AnalyticsConsent { get; set; }

        /// <summary>A snapshot of the live game state.</summary>
        public static SaveData Capture(int level, Wallet wallet, Collection collection, bool sound, bool haptics, string freeCapsuleDay = null,
            IEnumerable<Tutorial> tutorials = null, bool? analyticsConsent = null) => new SaveData
        {
            Level = level,
            Coins = wallet.Coins,
            Owned = collection.Owned.OrderBy(id => id, StringComparer.Ordinal).ToList(),
            Equipped = Collection.AllCoats.ToDictionary(c => c, collection.EquippedOn),
            Sound = sound,
            Haptics = haptics,
            FreeCapsuleDay = freeCapsuleDay,
            Tutorials = (tutorials ?? Enumerable.Empty<Tutorial>()).OrderBy(t => t).Select(Core.Tutorials.Key).ToList(),
            AnalyticsConsent = analyticsConsent,
        };

        public Wallet ToWallet() => new Wallet(Coins);

        /// <summary>The saved collection; a save with no known breed left falls back to a new player's.</summary>
        public Collection ToCollection()
        {
            var known = Owned.Where(id => Breeds.All.Any(b => b.Id == id)).ToList();
            return known.Count == 0 ? new Collection() : new Collection(known, Equipped);
        }
    }
}
