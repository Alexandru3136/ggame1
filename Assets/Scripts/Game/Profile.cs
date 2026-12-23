using System;
using System.Collections.Generic;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>The player's live progress: what <see cref="SaveStore"/> keeps between sessions.</summary>
    public sealed class Profile : IBuyer
    {
        public Wallet Wallet { get; private set; }
        public Collection Collection { get; private set; }
        public BoosterInventory Boosters { get; private set; }
        /// <summary>Levels won in a row; a lost level ends the streak unless the player continues.</summary>
        public int WinStreak { get; set; }
        /// <summary>The level the player is on (the next one to play).</summary>
        public int Reached { get; set; }
        /// <summary>The language the player chose in Settings; null follows the phone.</summary>
        public Language? Language { get; set; }
        /// <summary>The graphics tier play stepped down to; null goes by the phone's memory.</summary>
        public GraphicsTier? Graphics { get; set; }
        public bool Sound { get; set; }
        public bool Music { get; set; }
        public bool Haptics { get; set; }
        /// <summary>The color-blind option: a symbol on each color.</summary>
        public bool ColorMarks { get; set; }
        /// <summary>The "Reduce motion" setting; null until the player changed it, so the phone's setting counts.</summary>
        public bool? CalmMotion { get; set; }
        /// <summary>The "Larger text" setting; null until the player changed it, so the phone's font size counts.</summary>
        public bool? LargeText { get; set; }
        public string FreeCapsuleDay { get; set; }
        public LessonSet SeenTutorials { get; private set; }
        /// <summary>Whether the player agreed to send analytics; null until asked.</summary>
        public bool? AnalyticsConsent { get; set; }
        /// <summary>Bought in the store: No Ads removes interstitials and the banner.</summary>
        public bool NoAds { get; set; }
        public bool StarterBought { get; set; }
        /// <summary>The day of the last free-coin ad, and how many were taken that day.</summary>
        public string FreeCoinsDay { get; set; }
        public int FreeCoinsTaken { get; set; }
        /// <summary>The version the game last asked for a store review in; null if never.</summary>
        public string ReviewAskedIn { get; set; }
        /// <summary>The day the last daily gift was taken, null if never, and its day of the week.</summary>
        public string DailyDay { get; set; }
        public int DailyWeekDay { get; set; }
        /// <summary>The Notifications setting, and whether the game asked the phone to allow them yet.</summary>
        public bool Reminders { get; set; }
        public bool RemindersAsked { get; set; }
        /// <summary>Today's daily missions; <see cref="MissionLog.Roll"/> moves them to a new day.</summary>
        public MissionLog Missions { get; private set; }
        /// <summary>Moves the missions to a new day, picked for this player's level and wardrobe.</summary>
        public void RollMissions() => Missions.Roll(Now, Core.Missions.Gates(Reached, Wardrobe));
        /// <summary>This week's paw event; <see cref="PawLog.Roll"/> moves it to a new week.</summary>
        public PawLog PawWeek { get; private set; }
        /// <summary>The season festival; <see cref="FestLog.Roll"/> opens and shuts it by the date.</summary>
        public FestLog Festival { get; private set; }
        /// <summary>The level of the day; <see cref="DailyLevelLog.Roll"/> moves it to a new day.</summary>
        public DailyLevelLog DailyPlay { get; private set; }
        /// <summary>The chapter prizes taken on the cat road (<see cref="Chapters"/>).</summary>
        public int ChapterPrizes { get; set; }
        /// <summary>Capsules won on the cat road, waiting in the capsule machine.</summary>
        public int GiftCapsules { get; set; }
        /// <summary>The accessories bought and the one every cat wears.</summary>
        public Wardrobe Wardrobe { get; private set; }
        /// <summary>The US-state "do not sell or share" setting for ads; null until the player chose.</summary>
        public bool? DoNotSell { get; set; }
        /// <summary>The remote tuning last received; this session plays with <see cref="Core.Tuning.Current"/>.</summary>
        public Tuning Tuning { get; set; }

        /// <summary>The last time the clock was checked; see <see cref="Now"/>.</summary>
        public ClockMark Clock { get; private set; }

        /// <summary>The local time the daily rewards go by: the phone's, unless it was set away from the real time (<see cref="TrustedClock"/>).</summary>
        public DateTime Now => TrustedClock.Local(Clock, DateTime.Now, DateTime.UtcNow, BootClock.Ms());

        public int FreeCoinsLeft => Store.FreeCoinsLeft(FreeCoinsDay, FreeCoinsTaken, Now);

        public bool FreeCapsuleToday => AdRules.FreeCapsuleAvailable(FreeCapsuleDay, Now);

        /// <summary>Where the save came from; a backup or a lost save is told to the player.</summary>
        public SaveSource LoadedFrom { get; private set; }

        public static Profile Load()
        {
            var (save, from) = SaveStore.Load();
            var store = save.ToStore();
            return new Profile
            {
                LoadedFrom = from,
                Wallet = save.ToWallet(),
                Collection = save.ToCollection(),
                Boosters = save.ToBoosters(),
                WinStreak = save.WinStreak,
                Reached = save.Level,
                Language = save.Language,
                Graphics = save.Graphics,
                Sound = save.Sound,
                Music = save.Music,
                Haptics = save.Haptics,
                ColorMarks = save.ColorMarks,
                CalmMotion = save.CalmMotion,
                LargeText = save.LargeText,
                FreeCapsuleDay = save.FreeCapsuleDay,
                SeenTutorials = new LessonSet(Tutorials.Parse(save.Tutorials)),
                AnalyticsConsent = save.AnalyticsConsent,
                NoAds = store.NoAds,
                StarterBought = store.StarterBought,
                FreeCoinsDay = store.FreeCoinsDay,
                FreeCoinsTaken = store.FreeCoinsTaken,
                ReviewAskedIn = save.ReviewAskedIn,
                DailyDay = save.DailyDay,
                DailyWeekDay = save.DailyWeekDay,
                Clock = save.Clock,
                Reminders = save.Reminders,
                RemindersAsked = save.RemindersAsked,
                Missions = save.Missions,
                PawWeek = save.PawWeek,
                Festival = save.Festival,
                DailyPlay = save.DailyPlay,
                ChapterPrizes = save.ChapterPrizes,
                GiftCapsules = save.GiftCapsules,
                Wardrobe = save.Wardrobe,
                DoNotSell = save.DoNotSell,
                Tuning = save.Tuning,
            };
        }

        public void Save()
        {
            Clock = TrustedClock.Mark(Clock, DateTime.UtcNow, BootClock.Ms());
            var save = SaveData.Capture(Reached, Wallet, Collection, Sound, Haptics, FreeCapsuleDay, SeenTutorials,
                AnalyticsConsent, new StoreState(NoAds, StarterBought, FreeCoinsDay, FreeCoinsTaken), Boosters, WinStreak, Language, Graphics, Music, ReviewAskedIn,
                DailyDay, DailyWeekDay, ColorMarks);
            save.Clock = Clock;
            save.CalmMotion = CalmMotion;
            save.LargeText = LargeText;
            save.Reminders = Reminders;
            save.RemindersAsked = RemindersAsked;
            save.Missions = Missions;
            save.PawWeek = PawWeek;
            save.Festival = Festival;
            save.DailyPlay = DailyPlay;
            save.ChapterPrizes = ChapterPrizes;
            save.GiftCapsules = GiftCapsules;
            save.Wardrobe = Wardrobe;
            save.DoNotSell = DoNotSell;
            save.Tuning = Tuning;
            SaveStore.Save(save);
        }
    }
}
