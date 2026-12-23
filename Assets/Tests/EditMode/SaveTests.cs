using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class SaveTests
    {
        private static SaveData Played()
        {
            var collection = new Collection();
            collection.Add("galaxy");
            collection.Add("siamese");
            collection.Equip(Coat.Blue, "galaxy");
            collection.Equip(Coat.Purple, "galaxy");
            return SaveData.Capture(42, new Wallet(1234, 7), collection, sound: false, haptics: true, freeCapsuleDay: "2026-12-06",
                tutorials: new[] { Tutorial.SleepyCrate, Tutorial.FirstTap }, analyticsConsent: false,
                store: new StoreState(noAds: true, starterBought: true, freeCoinsDay: "2026-12-10", freeCoinsTaken: 2),
                boosters: new BoosterInventory(new Dictionary<Booster, int> { [Booster.Magnet] = 2, [Booster.Shuffle] = 1 }), winStreak: 2, music: false,
                reviewAskedIn: "0.0.240", dailyDay: "2026-12-16", dailyWeekDay: 4, colorMarks: true);
        }

        [Test]
        public void ANewSaveIsANewPlayer()
        {
            var save = new SaveData();
            Assert.That(save.Level, Is.EqualTo(1));
            Assert.That(save.Coins, Is.EqualTo(Economy.StartCoins));
            Assert.That(save.ToCollection().Owned, Is.EquivalentTo(new Collection().Owned));
            Assert.That(save.Sound && save.Haptics && save.Music, Is.True);
        }

        [Test]
        public void WrittenSaveReadsBackTheSameState()
        {
            var json = SaveJson.Write(Played());
            var back = SaveJson.Read(json);

            Assert.That(back.Level, Is.EqualTo(42));
            Assert.That(back.ToWallet().Coins, Is.EqualTo(1234));
            Assert.That(back.ToWallet().Yarn, Is.EqualTo(7));
            Assert.That(SaveJson.Read("{\"coins\": 5}").ToWallet().Yarn, Is.EqualTo(Capsule.StartYarn), "a save from before yarn");
            Assert.That(SaveJson.Read("{\"yarn\": -3}").ToWallet().Yarn, Is.Zero);
            var collection = back.ToCollection();
            Assert.That(collection.Owned.Count, Is.EqualTo(7));
            Assert.That(collection.EquippedOn(Coat.Blue), Is.EqualTo("galaxy"));
            Assert.That(collection.EquippedOn(Coat.Purple), Is.EqualTo("galaxy"));
            Assert.That(collection.EquippedOn(Coat.Red), Is.EqualTo(new Collection().EquippedOn(Coat.Red)));
            Assert.That(back.Sound, Is.False);
            Assert.That(back.Music, Is.False);
            Assert.That(SaveJson.Read("{\"sound\": false}").Music, Is.True, "a save from before the music keeps it on");
            Assert.That(back.Haptics, Is.True);
            Assert.That(back.ReviewAskedIn, Is.EqualTo("0.0.240"));
            Assert.That(new SaveData().ReviewAskedIn, Is.Null, "a new player was never asked for a review");
            Assert.That((back.DailyDay, back.DailyWeekDay), Is.EqualTo(("2026-12-16", 4)));
            Assert.That(back.ColorMarks, Is.True);
            Assert.That(new SaveData().ColorMarks, Is.False, "the symbols are off until asked for");
            Assert.That(SaveJson.Read("{\"daily_week_day\": 99}").DailyWeekDay, Is.EqualTo(DailyReward.Days));
            Assert.That(back.FreeCapsuleDay, Is.EqualTo("2026-12-06"));
            Assert.That(new SaveData().FreeCapsuleDay, Is.Null, "a new player has a free capsule waiting");
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData())).FreeCapsuleDay, Is.Null);
            Assert.That(Tutorials.Parse(back.Tutorials), Is.EquivalentTo(new[] { Tutorial.FirstTap, Tutorial.SleepyCrate }));
            Assert.That(back.AnalyticsConsent, Is.False, "a refusal is kept, not asked again");
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData())).AnalyticsConsent, Is.Null, "a new player is asked");
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData())).DoNotSell, Is.Null, "no US-state choice made yet");
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData())).CalmMotion, Is.Null, "reduce motion follows the phone until changed");
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData { CalmMotion = false })).CalmMotion, Is.False, "switched off over the phone's setting");
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData { CalmMotion = true })).CalmMotion, Is.True);
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData())).LargeText, Is.Null, "larger text follows the phone until changed");
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData { LargeText = false })).LargeText, Is.False);
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData { LargeText = true })).LargeText, Is.True);
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData { DoNotSell = true })).DoNotSell, Is.True);
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData { DoNotSell = false })).DoNotSell, Is.False, "switching it back off is kept too");
            var store = back.ToStore();
            Assert.That(store.NoAds && store.StarterBought, Is.True);
            Assert.That((store.FreeCoinsDay, store.FreeCoinsTaken), Is.EqualTo(("2026-12-10", 2)));
            var boosters = back.ToBoosters();
            Assert.That(BoosterInventory.All.Select(boosters.Count), Is.EqualTo(new[] { 0, 2, 1 }));
            Assert.That(back.WinStreak, Is.EqualTo(2));
            Assert.That(BoosterInventory.All.Sum(new SaveData().ToBoosters().Count), Is.Zero, "a new player holds no booster");
            var fresh = new SaveData().ToStore();
            Assert.That(fresh.NoAds || fresh.StarterBought || fresh.FreeCoinsDay != null || fresh.FreeCoinsTaken != 0, Is.False, "a new player bought nothing");
            Assert.That(SaveJson.Write(back), Is.EqualTo(json), "writing is stable");
        }

        [Test]
        public void WrittenSaveIsPlainReadableJson()
        {
            var json = SaveJson.Write(Played());
            StringAssert.Contains("\"level\": 42", json);
            StringAssert.Contains("\"coins\": 1234", json);
            StringAssert.Contains("\"blue\": \"galaxy\"", json);
            StringAssert.Contains("\"sound\": false", json);
            var root = (Dictionary<string, object>)MiniJson.Parse(json);
            Assert.That(root.Keys, Is.EqualTo(new[] { "version", "level", "coins", "yarn", "owned", "equipped", "sound", "haptics", "free_capsule_day", "tutorials", "analytics_consent",
                "no_ads", "starter_bought", "free_coins_day", "free_coins_taken", "boosters", "win_streak", "language", "graphics", "music", "review_asked_in", "daily_day", "daily_week_day", "color_marks", "calm_motion", "large_text",
                "clock_utc_ticks", "clock_boot_ms", "reminders", "reminders_asked", "missions", "paw_week", "festival", "daily_level", "chapter_prizes", "gift_capsules", "accessories", "accessory_on", "do_not_sell", "tuning" }));
            StringAssert.Contains("\"magnet\": 2", json);
            Assert.That(root["tutorials"], Is.EqualTo(new List<object> { "first_tap", "sleepy_crate" }));
            Assert.That(root["version"], Is.EqualTo((long)SaveData.CurrentVersion));
        }

        [Test]
        public void ReadingIsForgiving()
        {
            var save = SaveJson.Read("{\"level\": 0, \"coins\": -50, \"future_field\": {\"x\": [1, 2.5, null]}, " +
                                     "\"sound\": \"yes\", \"owned\": [\"ginger\", \"unicorn\", 7, \"ginger\"], \"equipped\": {\"red\": \"unicorn\"}}");

            Assert.That(save.Level, Is.EqualTo(1), "level is at least 1");
            Assert.That(save.Coins, Is.Zero, "coins are never negative");
            Assert.That(save.Sound, Is.True, "a mistyped field keeps its default");
            var collection = save.ToCollection();
            Assert.That(collection.Owned, Is.EquivalentTo(new[] { "ginger" }), "unknown breeds and duplicates are dropped");
            Assert.That(collection.EquippedOn(Coat.Red), Is.EqualTo("ginger"));

            Assert.That(SaveJson.Read("{}").Coins, Is.EqualTo(Economy.StartCoins), "missing fields keep their defaults");
            Assert.That(SaveJson.Read("{}").Tutorials, Is.Empty, "a save from before tutorials has seen none");
            Assert.That(SaveJson.Read("{\"analytics_consent\": \"yes\"}").AnalyticsConsent, Is.Null, "a mistyped consent asks again");
            Assert.That(Tutorials.Parse(SaveJson.Read("{\"tutorials\": [\"hidden_crate\", \"dance\", 3]}").Tutorials),
                Is.EquivalentTo(new[] { Tutorial.HiddenCrate }), "unknown tutorials are skipped");
            Assert.That(SaveJson.Read("{\"owned\": [\"unicorn\"]}").ToCollection().Owned.Count, Is.EqualTo(5), "no known breed left: a new player's collection");
        }

        [TestCase(""), TestCase("not json"), TestCase("[1, 2]"), TestCase("{\"level\": 3"), TestCase("{\"level\": 3} x"), TestCase("{\"a\" 1}")]
        public void TextThatIsNotASaveThrows(string text)
        {
            Assert.Throws<FormatException>(() => SaveJson.Read(text));
        }

        [Test]
        public void MiniJsonRoundTripsEscapesAndNesting()
        {
            var tricky = "quote \" backslash \\ tab \t newline \n control \u0001 unicode ă";
            var json = MiniJson.Write(new List<KeyValuePair<string, object>>
            {
                new KeyValuePair<string, object>("s", tricky),
                new KeyValuePair<string, object>("list", new List<object> { 1, -2L, true, null, new List<object>() }),
                new KeyValuePair<string, object>("empty", new Dictionary<string, object>()),
            });
            var back = (Dictionary<string, object>)MiniJson.Parse(json);

            Assert.That(back["s"], Is.EqualTo(tricky));
            Assert.That(back["list"], Is.EqualTo(new List<object> { 1L, -2L, true, null, new List<object>() }));
            Assert.That(back["empty"], Is.Empty);
            Assert.That(MiniJson.Parse("\"\\u0041\\/\\b\\f\\r\""), Is.EqualTo("A/\b\f\r"));
            Assert.That(MiniJson.Parse(" 1.5e2 "), Is.EqualTo(150.0));
        }
    }
}
