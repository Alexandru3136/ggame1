using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CatConveyor.Core
{
    public enum GaCallKind { Progression, Design, Business }

    public enum GaProgression { Start, Complete, Fail }

    /// <summary>One GameAnalytics call, engine- and SDK-free: a progression, design or business event with custom fields.</summary>
    public readonly struct GaCall
    {
        public GaCall(GaCallKind kind, GaProgression progression, string id, IReadOnlyDictionary<string, object> fields, float? value = null, string currency = null)
        {
            Currency = currency;
            Value = value;
            Kind = kind;
            Progression = progression;
            Id = id;
            Fields = fields;
        }

        public GaCallKind Kind { get; }
        /// <summary>Start, complete or fail; only for progression calls.</summary>
        public GaProgression Progression { get; }
        /// <summary>The progression name ("level_0012"), the design event id ("booster:magnet") or the product sold ("no_ads").</summary>
        public string Id { get; }
        /// <summary>The other parameters; whole numbers as ints, the rest as strings.</summary>
        public IReadOnlyDictionary<string, object> Fields { get; }
        /// <summary>
        /// The value the dashboard sums: a design event's (an ad's revenue in US dollars) or a business
        /// event's amount in cents of <see cref="Currency"/>; null for none.
        /// </summary>
        public float? Value { get; }
        /// <summary>A business event's currency (ISO 4217, "EUR"); null for the other kinds.</summary>
        public string Currency { get; }
    }

    /// <summary>
    /// Turns our <see cref="AnalyticsEvent"/>s into GameAnalytics calls: level start, win and lose
    /// become progression events, which GameAnalytics turns into level funnels; the others become
    /// design events named "kind:value" so the dashboard splits them by booster, placement or rarity.
    /// An ad's revenue becomes "ad_revenue:format" with the dollars as the event's value. A real-money
    /// sale becomes a business event, which GameAnalytics converts to dollars for its revenue figures.
    /// </summary>
    public static class GaMapping
    {
        // For each design event: its id prefix and the parameter that names the second part.
        private static readonly Dictionary<string, (string Prefix, string Key)> Design = new Dictionary<string, (string, string)>
        {
            ["booster_used"] = ("booster", "booster"),
            ["ad_shown"] = ("ad", "placement"),
            ["capsule_opened"] = ("capsule", "rarity"),
            ["purchase"] = ("purchase", "product"),
            ["mission_done"] = ("mission", "mission"),
            ["tutorial_done"] = ("tutorial", "tutorial"),
            ["chapter_prize"] = ("chapter", "chapter"),
            ["daily_level"] = ("daily_level", "result"),
            ["set_prize"] = ("set", "rarity"),
            ["breed_bought"] = ("cat", "breed"),
            ["accessory_bought"] = ("accessory", "accessory"),
            ["festival_prize"] = ("festival", "festival"),
        };

        public static GaCall Map(AnalyticsEvent e)
        {
            switch (e.Name)
            {
                case "level_start": return Progress(GaProgression.Start, e);
                case "level_win": return Progress(GaProgression.Complete, e);
                case "level_lose": return Progress(GaProgression.Fail, e);
                case "ad_revenue": return Revenue(e);
                case "sale": return Sale(e);
            }
            if (!Design.TryGetValue(e.Name, out var design) || !e.Parameters.TryGetValue(design.Key, out var value))
                return new GaCall(GaCallKind.Design, default, e.Name, Fields(e));
            return new GaCall(GaCallKind.Design, default, design.Prefix + ":" + value, Fields(e, design.Key));
        }

        /// <summary>The progression name of a level, zero-padded so the dashboard sorts levels in order.</summary>
        public static string LevelName(int level) => "level_" + level.ToString("D4");

        private static GaCall Progress(GaProgression status, AnalyticsEvent e) =>
            new GaCall(GaCallKind.Progression, status, LevelName(int.Parse(e.Parameters["level"])), Fields(e, "level"));

        private static GaCall Revenue(AnalyticsEvent e)
        {
            double.TryParse(e.Parameters["revenue"], NumberStyles.Float, CultureInfo.InvariantCulture, out var usd);
            return new GaCall(GaCallKind.Design, default, "ad_revenue:" + e.Parameters["format"], Fields(e, "format", "revenue"), (float)usd);
        }

        // Without a price or currency GameAnalytics would refuse the business event; a design event keeps the count.
        private static GaCall Sale(AnalyticsEvent e)
        {
            var product = e.Parameters["product"];
            int.TryParse(e.Parameters["cents"], NumberStyles.Integer, CultureInfo.InvariantCulture, out var cents);
            var currency = e.Parameters["currency"].ToUpperInvariant();
            if (cents <= 0 || currency.Length != 3) return new GaCall(GaCallKind.Design, default, "sale:" + product, Fields(e, "product"));
            return new GaCall(GaCallKind.Business, default, product, Fields(e, "product", "cents", "currency"), cents, currency);
        }

        private static IReadOnlyDictionary<string, object> Fields(AnalyticsEvent e, params string[] skip) =>
            e.Parameters.Where(p => !skip.Contains(p.Key))
                .ToDictionary(p => p.Key, p => int.TryParse(p.Value, out var n) ? (object)n : p.Value);
    }
}
