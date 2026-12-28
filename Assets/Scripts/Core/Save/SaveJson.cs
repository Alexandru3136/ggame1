using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Converts <see cref="SaveData"/> to and from JSON. Reading is forgiving so an older or
    /// hand-edited save still loads: unknown keys are ignored, and a missing or mistyped field
    /// keeps its default. Only text that is not JSON at all throws <see cref="FormatException"/>.
    /// </summary>
    public static class SaveJson
    {
        public static string Write(SaveData save)
        {
            var equipped = Collection.AllCoats
                .Where(save.Equipped.ContainsKey)
                .Select(c => new KeyValuePair<string, object>(Key(c), save.Equipped[c]))
                .ToList();
            return MiniJson.Write(new List<KeyValuePair<string, object>>
            {
                Pair("version", save.Version),
                Pair("level", save.Level),
                Pair("coins", save.Coins),
                Pair("yarn", save.Yarn),
                Pair("owned", save.Owned.Cast<object>().ToList()),
                Pair("equipped", equipped),
                Pair("sound", save.Sound),
                Pair("haptics", save.Haptics),
                Pair("free_capsule_day", save.FreeCapsuleDay),
                Pair("tutorials", save.Tutorials.Cast<object>().ToList()),
                Pair("analytics_consent", save.AnalyticsConsent),
                Pair("no_ads", save.NoAds),
                Pair("starter_bought", save.StarterBought),
                Pair("free_coins_day", save.FreeCoinsDay),
                Pair("free_coins_taken", save.FreeCoinsTaken),
                Pair("boosters", BoosterInventory.All
                    .Select(b => Pair(Economy.Name(b), save.Boosters.TryGetValue(b, out var n) ? n : 0)).ToList()),
                Pair("win_streak", save.WinStreak),
                Pair("language", save.Language is Language language ? Texts.Key(language) : null),
                Pair("graphics", save.Graphics is GraphicsTier graphics ? GraphicsTiers.Key(graphics) : null),
                Pair("music", save.Music),
                Pair("review_asked_in", save.ReviewAskedIn),
                Pair("daily_day", save.DailyDay),
                Pair("daily_week_day", save.DailyWeekDay),
                Pair("color_marks", save.ColorMarks),
                Pair("calm_motion", save.CalmMotion),
                Pair("large_text", save.LargeText),
                Pair("clock_utc_ticks", save.Clock.UtcTicks),
                Pair("clock_boot_ms", save.Clock.BootMs),
                Pair("reminders", save.Reminders),
                Pair("reminders_asked", save.RemindersAsked),
                Pair("missions", save.Missions.Write()),
                Pair("paw_week", save.PawWeek.Write()),
                Pair("festival", save.Festival.Write()),
                Pair("daily_level", save.DailyPlay.Write()),
                Pair("chapter_prizes", save.ChapterPrizes),
                Pair("gift_capsules", save.GiftCapsules),
                Pair("accessories", save.Wardrobe.Owned.Select(Wardrobe.Key).Cast<object>().ToList()),
                Pair("accessory_on", Collection.AllCoats
                    .Select(c => new KeyValuePair<string, object>(Key(c), Wardrobe.Key(save.Wardrobe.WornOn(c)))).ToList()),
                Pair("do_not_sell", save.DoNotSell),
                Pair("tuning", save.Tuning.Changed.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => Pair(p.Key, p.Value)).ToList()),
            });
        }

        public static SaveData Read(string json)
        {
            if (!(MiniJson.Parse(json) is Dictionary<string, object> root))
                throw new FormatException("A save file holds a JSON object.");
            var save = new SaveData();
            if (Int(root, "version") is int version) save.Version = version;
            if (Int(root, "level") is int level) save.Level = Math.Max(1, level);
            if (Int(root, "coins") is int coins) save.Coins = Math.Max(0, coins);
            if (Int(root, "yarn") is int yarn) save.Yarn = Math.Max(0, yarn);
            if (root.TryGetValue("owned", out var owned) && owned is List<object> list)
                save.Owned = list.OfType<string>().Distinct().ToList();
            if (root.TryGetValue("equipped", out var equipped) && equipped is Dictionary<string, object> map)
                foreach (var coat in Collection.AllCoats)
                    if (map.TryGetValue(Key(coat), out var id) && id is string breed) save.Equipped[coat] = breed;
            if (root.TryGetValue("sound", out var sound) && sound is bool s) save.Sound = s;
            if (root.TryGetValue("haptics", out var haptics) && haptics is bool h) save.Haptics = h;
            if (root.TryGetValue("free_capsule_day", out var day) && day is string d) save.FreeCapsuleDay = d;
            if (root.TryGetValue("tutorials", out var tutorials) && tutorials is List<object> shown)
                save.Tutorials = shown.OfType<string>().Distinct().ToList();
            if (root.TryGetValue("analytics_consent", out var consent) && consent is bool c) save.AnalyticsConsent = c;
            if (root.TryGetValue("no_ads", out var noAds) && noAds is bool n) save.NoAds = n;
            if (root.TryGetValue("starter_bought", out var starter) && starter is bool b) save.StarterBought = b;
            if (root.TryGetValue("free_coins_day", out var coinsDay) && coinsDay is string cd) save.FreeCoinsDay = cd;
            if (Int(root, "free_coins_taken") is int taken) save.FreeCoinsTaken = Math.Max(0, taken);
            if (root.TryGetValue("boosters", out var held) && held is Dictionary<string, object> boosters)
                foreach (var booster in BoosterInventory.All)
                    if (Int(boosters, Economy.Name(booster)) is int count) save.Boosters[booster] = Math.Max(0, count);
            if (Int(root, "win_streak") is int streak) save.WinStreak = Math.Max(0, streak);
            if (root.TryGetValue("language", out var language) && language is string key) save.Language = Texts.Parse(key);
            if (root.TryGetValue("graphics", out var graphics) && graphics is string tier) save.Graphics = GraphicsTiers.Parse(tier);
            if (root.TryGetValue("music", out var music) && music is bool m) save.Music = m;
            if (root.TryGetValue("review_asked_in", out var asked) && asked is string askedIn) save.ReviewAskedIn = askedIn;
            if (root.TryGetValue("daily_day", out var dailyDay) && dailyDay is string dd) save.DailyDay = dd;
            if (Int(root, "daily_week_day") is int weekDay) save.DailyWeekDay = Math.Max(0, Math.Min(DailyReward.Days, weekDay));
            if (root.TryGetValue("color_marks", out var marks) && marks is bool cm) save.ColorMarks = cm;
            if (root.TryGetValue("calm_motion", out var calm) && calm is bool calmOn) save.CalmMotion = calmOn;
            if (root.TryGetValue("large_text", out var large) && large is bool largeOn) save.LargeText = largeOn;
            if (root.TryGetValue("clock_utc_ticks", out var ticks) && ticks is long utc && utc > 0
                && root.TryGetValue("clock_boot_ms", out var boot) && boot is long ms && ms >= 0)
                save.Clock = new ClockMark(utc, ms);
            if (root.TryGetValue("reminders", out var reminders) && reminders is bool r) save.Reminders = r;
            if (root.TryGetValue("reminders_asked", out var remindersAsked) && remindersAsked is bool ra) save.RemindersAsked = ra;
            if (Int(root, "chapter_prizes") is int prizes) save.ChapterPrizes = Math.Max(0, prizes);
            if (Int(root, "gift_capsules") is int gifts) save.GiftCapsules = Math.Max(0, gifts);
            var bought = root.TryGetValue("accessories", out var accessories) && accessories is List<object> items
                ? items.OfType<string>().Select(Wardrobe.Parse).Where(a => a != null).Select(a => a.Value) : Enumerable.Empty<Accessory>();
            save.Wardrobe = new Wardrobe(bought, WornOn(root));
            if (root.TryGetValue("do_not_sell", out var doNotSell) && doNotSell is bool dns) save.DoNotSell = dns;
            if (root.TryGetValue("tuning", out var tuning) && tuning is Dictionary<string, object> tuned)
                save.Tuning = new Tuning(Tuning.Keys.Where(k => Int(tuned, k) != null).Select(k => new KeyValuePair<string, int>(k, Int(tuned, k).Value)));
            save.Missions = MissionLog.Read(root.TryGetValue("missions", out var missions) ? missions : null);
            save.PawWeek = PawLog.Read(root.TryGetValue("paw_week", out var paws) ? paws : null);
            save.Festival = FestLog.Read(root.TryGetValue("festival", out var festival) ? festival : null);
            save.DailyPlay = DailyLevelLog.Read(root.TryGetValue("daily_level", out var dailyLevel) ? dailyLevel : null);
            return save;
        }

        private static string Key(Coat coat) => coat.ToString().ToLowerInvariant();

        // Each color's accessory; a save from before colors had their own ("accessory") puts its one on all.
        private static Dictionary<Coat, Accessory> WornOn(Dictionary<string, object> root)
        {
            var all = root.TryGetValue("accessory", out var one) && one is string oneKey ? Wardrobe.Parse(oneKey) : null;
            var map = root.TryGetValue("accessory_on", out var on) ? on as Dictionary<string, object> : null;
            // A save from before the last four colors: they join in when all the others wear the same.
            if (map != null && map.Count > 1 && map.Values.Distinct().Count() == 1 && map.Values.First() is string same) all = Wardrobe.Parse(same);
            return Collection.AllCoats.ToDictionary(c => c, c =>
                (map != null && map.TryGetValue(Key(c), out var key) && key is string k ? Wardrobe.Parse(k) : all) ?? Accessory.None);
        }

        private static KeyValuePair<string, object> Pair(string key, object value) => new KeyValuePair<string, object>(key, value);

        private static int? Int(Dictionary<string, object> root, string key) =>
            root.TryGetValue(key, out var value) && value is long l && l >= int.MinValue && l <= int.MaxValue ? (int)l : (int?)null;
    }
}
