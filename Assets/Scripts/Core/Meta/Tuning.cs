using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// The coin, price and ad values that can change without a store update, from GameAnalytics
    /// Remote Configs (docs/ANALYTICS.md). Each has a default, the value the game shipped with, and a
    /// range: a remote value outside it, or not a whole number, is ignored. A session plays with the
    /// values saved when it started (<see cref="Current"/>); values that arrive while playing are
    /// saved for the next launch, so a price never changes in front of the player. Level generation
    /// is not tuned here: it stays the same for everyone on a version.
    /// </summary>
    public sealed class Tuning
    {
        private static readonly (string Key, int Default, int Min, int Max)[] Knobs =
        {
            ("basket_coins", 3, 0, 20),
            ("max_basket_coins", 6, 0, 50),
            ("win_coins", 100, 0, 1000),
            ("add_slots_cost", 150, 1, 5000),
            ("magnet_cost", 200, 1, 5000),
            ("shuffle_cost", 100, 1, 5000),
            ("continue_coins", 250, 1, 5000),
            ("interstitial_every", 3, 1, 50),
            ("no_interstitials_up_to", 5, 0, 200),
            ("banner_from", 10, 1, 1000),
            ("free_coins", 100, 0, 1000),
            ("free_coins_per_day", 3, 0, 10),
            ("starter_after_level", 5, 0, 200),
            ("starter_coins", 1500, 0, 20000),
            ("starter_boosters", 2, 0, 10),
        };

        private readonly Dictionary<string, int> values;

        /// <summary>Keeps the known keys with values in range; the rest play with their defaults.</summary>
        public Tuning(IEnumerable<KeyValuePair<string, int>> values = null)
        {
            this.values = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var pair in values ?? Enumerable.Empty<KeyValuePair<string, int>>())
                if (Knob(pair.Key) is var knob && knob.Key != null && pair.Value >= knob.Min && pair.Value <= knob.Max && pair.Value != knob.Default)
                    this.values[pair.Key] = pair.Value;
        }

        /// <summary>The shipped values.</summary>
        public static Tuning Defaults { get; } = new Tuning();

        /// <summary>The values this session plays with; set once at launch from the save.</summary>
        public static Tuning Current { get; private set; } = Defaults;

        /// <summary>Plays with <paramref name="tuning"/> from now on; null means the defaults.</summary>
        public static void Use(Tuning tuning) => Current = tuning ?? Defaults;

        /// <summary>The remote config keys, as set in GameAnalytics.</summary>
        public static IReadOnlyList<string> Keys { get; } = Knobs.Select(k => k.Key).ToArray();

        /// <summary>The values as remote configs give them, text; keys missing from them play with their defaults.</summary>
        public static Tuning Parse(IEnumerable<KeyValuePair<string, string>> remote) =>
            new Tuning((remote ?? Enumerable.Empty<KeyValuePair<string, string>>())
                .Select(p => (p.Key, Ok: int.TryParse(p.Value?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n), Value: n))
                .Where(p => p.Ok)
                .Select(p => new KeyValuePair<string, int>(p.Key, p.Value)));

        /// <summary>The values that differ from the defaults, by key, as the save keeps them.</summary>
        public IReadOnlyDictionary<string, int> Changed => values;

        public int Get(string key)
        {
            var knob = Knob(key);
            if (knob.Key == null) throw new ArgumentOutOfRangeException(nameof(key), key, "Not a tuning key.");
            return values.TryGetValue(key, out var value) ? value : knob.Default;
        }

        public int BasketCoins => Get("basket_coins");
        public int MaxBasketCoins => Get("max_basket_coins");
        public int WinCoins => Get("win_coins");
        public int AddSlotsCost => Get("add_slots_cost");
        public int MagnetCost => Get("magnet_cost");
        public int ShuffleCost => Get("shuffle_cost");
        public int ContinueCoins => Get("continue_coins");
        public int InterstitialEvery => Get("interstitial_every");
        public int NoInterstitialsUpTo => Get("no_interstitials_up_to");
        public int BannerFrom => Get("banner_from");
        public int FreeCoins => Get("free_coins");
        public int FreeCoinsPerDay => Get("free_coins_per_day");
        public int StarterAfterLevel => Get("starter_after_level");
        public int StarterCoins => Get("starter_coins");
        public int StarterBoosters => Get("starter_boosters");

        private static (string Key, int Default, int Min, int Max) Knob(string key) =>
            Array.Find(Knobs, k => k.Key == key);
    }
}
