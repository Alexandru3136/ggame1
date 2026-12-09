using System;
using System.Collections.Generic;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>The player's live progress: what <see cref="SaveStore"/> keeps between sessions.</summary>
    public sealed class Profile
    {
        public Wallet Wallet { get; private set; }
        public Collection Collection { get; private set; }
        /// <summary>The level the player is on (the next one to play).</summary>
        public int Reached { get; set; }
        public bool Sound { get; set; }
        public bool Haptics { get; set; }
        public string FreeCapsuleDay { get; set; }
        public HashSet<Tutorial> SeenTutorials { get; private set; }
        /// <summary>Whether the player agreed to send analytics; null until asked.</summary>
        public bool? AnalyticsConsent { get; set; }

        public bool FreeCapsuleToday => AdRules.FreeCapsuleAvailable(FreeCapsuleDay, DateTime.Now);

        public static Profile Load()
        {
            var save = SaveStore.Load();
            return new Profile
            {
                Wallet = save.ToWallet(),
                Collection = save.ToCollection(),
                Reached = save.Level,
                Sound = save.Sound,
                Haptics = save.Haptics,
                FreeCapsuleDay = save.FreeCapsuleDay,
                SeenTutorials = Tutorials.Parse(save.Tutorials),
                AnalyticsConsent = save.AnalyticsConsent,
            };
        }

        public void Save() => SaveStore.Save(SaveData.Capture(Reached, Wallet, Collection, Sound, Haptics, FreeCapsuleDay, SeenTutorials, AnalyticsConsent));
    }
}
