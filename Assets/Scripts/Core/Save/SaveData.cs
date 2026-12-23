using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>What the store keeps: the one-time purchases and today's free-coin ads.</summary>
    public readonly struct StoreState
    {
        public StoreState(bool noAds, bool starterBought, string freeCoinsDay, int freeCoinsTaken)
        {
            NoAds = noAds;
            StarterBought = starterBought;
            FreeCoinsDay = freeCoinsDay;
            FreeCoinsTaken = freeCoinsTaken;
        }

        public bool NoAds { get; }
        public bool StarterBought { get; }
        public string FreeCoinsDay { get; }
        public int FreeCoinsTaken { get; }
    }

    /// <summary>
    /// Everything the game keeps between sessions: reached level, coins, owned and equipped breeds,
    /// settings, analytics consent, the tutorials already shown and the store's purchases. Written as JSON by <see cref="SaveJson"/>; the game turns it into a
    /// <see cref="Wallet"/> and a <see cref="Collection"/> on load.
    /// </summary>
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int Version { get; set; } = CurrentVersion;
        /// <summary>The level the player is on (the next one to play).</summary>
        public int Level { get; set; } = 1;
        public int Coins { get; set; } = Economy.StartCoins;
        /// <summary>The yarn balls that open capsules; a save from before them starts as a new player's.</summary>
        public int Yarn { get; set; } = Capsule.StartYarn;
        public List<string> Owned { get; set; } = new Collection().Owned.ToList();
        public Dictionary<Coat, string> Equipped { get; set; } = Collection.AllCoats.ToDictionary(c => c, new Collection().EquippedOn);
        public bool Sound { get; set; } = true;
        /// <summary>The background music, apart from the sound effects.</summary>
        public bool Music { get; set; } = true;
        public bool Haptics { get; set; } = true;
        /// <summary>The color-blind option: a symbol on each color (<see cref="CoatMarks"/>).</summary>
        public bool ColorMarks { get; set; }
        /// <summary>Fewer animations (no bounces, squashes or shakes); null follows the phone's setting.</summary>
        public bool? CalmMotion { get; set; }
        /// <summary>Larger body text (<see cref="TextSize"/>); null follows the phone's font size.</summary>
        public bool? LargeText { get; set; }
        /// <summary>The day the last free capsule was taken (<see cref="AdRules.Day"/>); null if never.</summary>
        public string FreeCapsuleDay { get; set; }
        /// <summary>The tutorials already shown, by <see cref="Tutorials.Key"/>.</summary>
        public List<string> Tutorials { get; set; } = new List<string>();
        /// <summary>Whether the player agreed to send anonymous analytics; null until asked.</summary>
        public bool? AnalyticsConsent { get; set; }
        /// <summary>Bought in the store: No Ads, and the one-time starter pack.</summary>
        public bool NoAds { get; set; }
        public bool StarterBought { get; set; }
        /// <summary>The day of the last free-coin ad (<see cref="AdRules.Day"/>) and how many were taken that day.</summary>
        public string FreeCoinsDay { get; set; }
        public int FreeCoinsTaken { get; set; }
        /// <summary>Boosters held, and levels won in a row (<see cref="WinStreak"/>).</summary>
        public Dictionary<Booster, int> Boosters { get; set; } = new BoosterInventory().Snapshot();
        public int WinStreak { get; set; }
        /// <summary>The language the player chose in Settings; null to follow the phone's.</summary>
        public Language? Language { get; set; }
        /// <summary>The graphics tier play stepped down to (<see cref="GraphicsTiers"/>); null to go by the phone's memory.</summary>
        public GraphicsTier? Graphics { get; set; }
        /// <summary>The version the game last asked for a store review in (<see cref="ReviewAsk"/>); null if never.</summary>
        public string ReviewAskedIn { get; set; }
        /// <summary>The day the last daily gift was taken (<see cref="AdRules.Day"/>), null if never, and its day of the week (<see cref="DailyReward"/>).</summary>
        public string DailyDay { get; set; }
        public int DailyWeekDay { get; set; }
        /// <summary>The last time the game checked the clock (<see cref="TrustedClock"/>); none in older saves.</summary>
        public ClockMark Clock { get; set; }
        /// <summary>Whether the phone may show reminders (<see cref="Reminders"/>), and whether the game asked to allow them yet.</summary>
        public bool Reminders { get; set; } = true;
        public bool RemindersAsked { get; set; }
        /// <summary>Today's daily missions and how far they got.</summary>
        public MissionLog Missions { get; set; } = new MissionLog();
        /// <summary>This week's paws and the prizes taken (<see cref="PawWeek"/>).</summary>
        public PawLog PawWeek { get; set; } = new PawLog();
        /// <summary>The last season festival's points and the prizes taken (<see cref="Festivals"/>).</summary>
        public FestLog Festival { get; set; } = new FestLog();
        /// <summary>The level of the day (<see cref="DailyLevel"/>), and whether it was won.</summary>
        public DailyLevelLog DailyPlay { get; set; } = new DailyLevelLog();
        /// <summary>The chapter prizes taken on the cat road (<see cref="Chapters"/>), in order.</summary>
        public int ChapterPrizes { get; set; }
        /// <summary>Capsules won on the cat road and not opened yet.</summary>
        public int GiftCapsules { get; set; }
        /// <summary>The accessories bought and the one the cats wear (<see cref="Core.Wardrobe"/>).</summary>
        public Wardrobe Wardrobe { get; set; } = new Wardrobe();
        /// <summary>The player's US-state "do not sell or share" choice for ads; null until they chose.</summary>
        public bool? DoNotSell { get; set; }
        /// <summary>The remote tuning last received, played with from the next launch.</summary>
        public Tuning Tuning { get; set; } = Tuning.Defaults;

        /// <summary>A snapshot of the live game state.</summary>
        public static SaveData Capture(int level, Wallet wallet, Collection collection, bool sound, bool haptics, string freeCapsuleDay = null,
            IEnumerable<Tutorial> tutorials = null, bool? analyticsConsent = null, StoreState store = default,
            BoosterInventory boosters = null, int winStreak = 0, Language? language = null, GraphicsTier? graphics = null, bool music = true,
            string reviewAskedIn = null, string dailyDay = null, int dailyWeekDay = 0, bool colorMarks = false) => new SaveData
        {
            Level = level,
            Coins = wallet.Coins,
            Yarn = wallet.Yarn,
            Owned = collection.Owned.OrderBy(id => id, StringComparer.Ordinal).ToList(),
            Equipped = Collection.AllCoats.ToDictionary(c => c, collection.EquippedOn),
            Sound = sound,
            Music = music,
            Haptics = haptics,
            FreeCapsuleDay = freeCapsuleDay,
            Tutorials = (tutorials ?? Enumerable.Empty<Tutorial>()).OrderBy(t => t).Select(Core.Tutorials.Key).ToList(),
            AnalyticsConsent = analyticsConsent,
            NoAds = store.NoAds,
            StarterBought = store.StarterBought,
            FreeCoinsDay = store.FreeCoinsDay,
            FreeCoinsTaken = store.FreeCoinsTaken,
            Boosters = (boosters ?? new BoosterInventory()).Snapshot(),
            WinStreak = winStreak,
            Language = language,
            Graphics = graphics,
            ReviewAskedIn = reviewAskedIn,
            DailyDay = dailyDay,
            DailyWeekDay = dailyWeekDay,
            ColorMarks = colorMarks,
        };

        public BoosterInventory ToBoosters() => new BoosterInventory(Boosters);

        /// <summary>The saved store state.</summary>
        public StoreState ToStore() => new StoreState(NoAds, StarterBought, FreeCoinsDay, FreeCoinsTaken);

        public Wallet ToWallet() => new Wallet(Coins, Yarn);

        /// <summary>The saved collection; a save with no known breed left falls back to a new player's.</summary>
        public Collection ToCollection()
        {
            var known = Owned.Where(id => Breeds.All.Any(b => b.Id == id)).ToList();
            return known.Count == 0 ? new Collection() : new Collection(known, Equipped);
        }
    }
}
