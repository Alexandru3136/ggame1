using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>One analytics event: a snake_case name and string parameters, ready for any backend.</summary>
    public readonly struct AnalyticsEvent
    {
        public AnalyticsEvent(string name, IReadOnlyDictionary<string, string> parameters)
        {
            Name = name;
            Parameters = parameters;
        }

        public string Name { get; }
        public IReadOnlyDictionary<string, string> Parameters { get; }

        public override string ToString() => Name + " " + string.Join(" ", Parameters.Select(p => p.Key + "=" + p.Value));
    }

    /// <summary>Where events go: a local log in v0.1, an analytics SDK later.</summary>
    public interface IAnalytics
    {
        void Log(AnalyticsEvent e);
    }

    /// <summary>Keeps events in memory, for tests and for a debug overlay.</summary>
    public sealed class MemoryAnalytics : IAnalytics
    {
        public List<AnalyticsEvent> Events { get; } = new List<AnalyticsEvent>();
        public void Log(AnalyticsEvent e) => Events.Add(e);
    }

    /// <summary>The v0.1 events from the GDD, with the parameters each one carries.</summary>
    public static class Analytics
    {
        public static AnalyticsEvent LevelStart(int level, LevelTier tier) =>
            Make("level_start", ("level", level), ("tier", tier));

        public static AnalyticsEvent LevelWin(int level, LevelTier tier, GameSession session, int continues) =>
            Make("level_win", ("level", level), ("tier", tier), ("ticks", session.TickCount), ("continues", continues));

        /// <summary>A lost level; <c>reason</c> is "belt" for a stuck belt, "fuse" for a fuse that burned down.</summary>
        public static AnalyticsEvent LevelLose(int level, LevelTier tier, GameSession session, int continues) =>
            Make("level_lose", ("level", level), ("tier", tier), ("ticks", session.TickCount), ("continues", continues),
                ("baskets_left", Enumerable.Range(0, session.BasketColumnCount).Sum(c => session.BasketColumn(c).Count)),
                ("reason", session.FuseOut ? "fuse" : "belt"));

        public static AnalyticsEvent BoosterUsed(int level, string booster) =>
            Make("booster_used", ("level", level), ("booster", booster));

        public static AnalyticsEvent AdShown(string placement) => Make("ad_shown", ("placement", placement));

        /// <summary>An impression's revenue in US dollars, written so it reads back exactly.</summary>
        public static AnalyticsEvent AdRevenue(AdRevenue paid) => Make("ad_revenue", ("format", Core.AdRevenue.Name(paid.Format)),
            ("network", paid.Network), ("revenue", paid.Usd.ToString("R", System.Globalization.CultureInfo.InvariantCulture)), ("precision", paid.Precision));

        public static AnalyticsEvent CapsuleOpened(CapsuleResult result) =>
            Make("capsule_opened", ("breed", result.Breed.Id), ("rarity", result.Breed.Rarity), ("new", result.IsNew));

        /// <summary>A daily mission finished, by its kind ("win_levels") and target.</summary>
        public static AnalyticsEvent MissionDone(Mission mission) =>
            Make("mission_done", ("mission", Missions.Name(mission.Kind)), ("target", mission.Target));

        /// <summary>A one-time lesson learned (by its short name, e.g. "first_tap") on level <paramref name="level"/>.</summary>
        public static AnalyticsEvent TutorialDone(Tutorial lesson, int level) =>
            Make("tutorial_done", ("tutorial", Tutorials.Name(lesson)), ("level", level));

        public static AnalyticsEvent MissionsChest(Booster booster) => Make("missions_chest", ("booster", Economy.Name(booster)));

        /// <summary>A paw-week prize taken: its number, from 1, and the paws the player had.</summary>
        public static AnalyticsEvent PawPrize(int step, int paws) => Make("paw_prize", ("step", step + 1), ("paws", paws));
        /// <summary>A festival prize taken: the festival, the prize's number, from 1, and the points the player had.</summary>
        public static AnalyticsEvent FestPrize(Fest fest, int step, int points) =>
            Make("festival_prize", ("festival", Festivals.Key(fest)), ("step", step + 1), ("points", points));

        /// <summary>A chapter prize taken on the cat road: the chapter, from 1, and its coins.</summary>
        public static AnalyticsEvent ChapterPrize(int chapter, int coins) =>
            Make("chapter_prize", ("chapter", chapter + 1), ("coins", coins), ("capsule", Chapters.Capsule(chapter) ? 1 : 0));

        /// <summary>An accessory bought with coins.</summary>
        public static AnalyticsEvent AccessoryBought(Accessory accessory) =>
            Make("accessory_bought", ("accessory", Wardrobe.Key(accessory)), ("coins", Wardrobe.Price(accessory)));

        /// <summary>A cat bought by name with coins.</summary>
        public static AnalyticsEvent BreedBought(Breed breed) =>
            Make("breed_bought", ("breed", breed.Id), ("rarity", breed.Rarity), ("coins", Breeds.Price(breed.Rarity)));

        /// <summary>The level of the day: "start", "win" or "lose", and the level it is built like.</summary>
        public static AnalyticsEvent DailyLevel(string result, int like) => Make("daily_level", ("result", result), ("like", like));

        /// <summary>The prize of a full rarity of the collection.</summary>
        public static AnalyticsEvent SetPrize(Rarity rarity) =>
            Make("set_prize", ("rarity", rarity), ("coins", CollectionSets.Coins(rarity)), ("accessory", Wardrobe.Key(CollectionSets.Gift(rarity))));

        public static AnalyticsEvent Purchased(PurchaseResult result) =>
            Make("purchase", ("product", Store.Name(result.Product)), ("coins", result.Coins), ("breed", result.Breed?.Id ?? ""));

        /// <summary>A real-money sale: the product, and its price in cents of the currency the store charged.</summary>
        public static AnalyticsEvent Sold(Sale sale) => Make("sale", ("product", Store.Name(sale.Product)), ("cents", sale.Cents), ("currency", sale.Currency));

        private static AnalyticsEvent Make(string name, params (string Key, object Value)[] parameters) =>
            new AnalyticsEvent(name, parameters.ToDictionary(p => p.Key,
                p => p.Value is bool b ? (b ? "true" : "false") : p.Value is LevelTier || p.Value is Rarity ? p.Value.ToString().ToLowerInvariant() : p.Value.ToString()));
    }
}
