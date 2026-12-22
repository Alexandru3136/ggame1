using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>The season festivals, in the calendar's order.</summary>
    public enum Fest { Spring, Summer, Autumn, Winter }

    /// <summary>A prize of a festival: the points it needs, and its coins or its accessory.</summary>
    public readonly struct FestStep
    {
        public FestStep(int points, int coins, Accessory gift)
        {
            Points = points;
            Coins = coins;
            Gift = gift;
        }

        public int Points { get; }
        public int Coins { get; }
        /// <summary>An accessory only the festival gives; <see cref="Accessory.None"/> for a coin prize.</summary>
        public Accessory Gift { get; }
    }

    /// <summary>
    /// The season festivals, each from the 1st of its month to the 10th of the next: spring in April,
    /// summer in July, autumn in October, winter in December. Won levels give points (flowers, seashells,
    /// leaves, snowflakes; hard
    /// levels more, as paws), and the points reach four prizes in turn, two of them accessories no
    /// coins can buy, kept for good. Opens with the daily missions and sits under the paw week; about
    /// 35 levels over the six weeks reach the end (RELEASE_AUDIT M13).
    /// </summary>
    public static class Festivals
    {
        public const int LastDay = 10; // Of the month after the festival's.

        public static IReadOnlyList<Fest> All { get; } = new[] { Fest.Spring, Fest.Summer, Fest.Autumn, Fest.Winter };

        private static readonly int[] Months = { 4, 7, 10, 12 };
        private static readonly string[] Keys = { "spring", "summer", "autumn", "winter" };
        private static readonly Accessory[][] Gifts =
        {
            new[] { Accessory.FlowerCrown, Accessory.Butterfly },
            new[] { Accessory.Sunglasses, Accessory.StrawHat },
            new[] { Accessory.MapleLeaf, Accessory.WitchHat },
            new[] { Accessory.Scarf, Accessory.WoollyHat },
        };
        private static readonly IReadOnlyList<FestStep>[] AllSteps = Gifts.Select(g => (IReadOnlyList<FestStep>)new[]
        {
            new FestStep(8, 250, Accessory.None),
            new FestStep(20, 0, g[0]),
            new FestStep(35, 500, Accessory.None),
            new FestStep(50, 0, g[1]),
        }).ToArray();

        /// <summary>A festival's prizes, in turn.</summary>
        public static IReadOnlyList<FestStep> Steps(Fest fest) => AllSteps[(int)fest];

        public static int StepCount => 4;
        public static int MaxPoints => 50;

        /// <summary>The points a won level gives: as many as its paws.</summary>
        public static int Points(LevelTier tier) => PawWeek.Paws(tier);

        /// <summary>The analytics name of a festival ("spring").</summary>
        public static string Key(Fest fest) => Keys[(int)fest];

        /// <summary>The two accessories a festival gives.</summary>
        public static IReadOnlyList<Accessory> GiftsOf(Fest fest) => Gifts[(int)fest];

        /// <summary>The festival that gives an accessory; null for one bought or none.</summary>
        public static Fest? Of(Accessory accessory)
        {
            foreach (var fest in All) if (GiftsOf(fest).Contains(accessory)) return fest;
            return null;
        }

        /// <summary>The festival a day belongs to, by its start ("2026-12"), which sorts by date; null between festivals.</summary>
        public static string Season(DateTime localNow)
        {
            foreach (var month in Months)
            {
                if (localNow.Month == month) return Id(localNow.Year, month);
                var next = month % 12 + 1;
                if (localNow.Month == next && localNow.Day <= LastDay) return Id(next == 1 ? localNow.Year - 1 : localNow.Year, month);
            }
            return null;
        }

        /// <summary>The festival a season is of; null for a name that is not one.</summary>
        public static Fest? Of(string season)
        {
            if (season == null || season.Length != 7 || season[4] != '-' || !int.TryParse(season.Substring(0, 4), out _)
                || !int.TryParse(season.Substring(5), out var month)) return null;
            var index = Array.IndexOf(Months, month);
            return index < 0 ? (Fest?)null : (Fest)index;
        }

        /// <summary>The days left in the festival, today included; 0 between festivals.</summary>
        public static int DaysLeft(DateTime localNow)
        {
            var season = Season(localNow);
            if (season == null) return 0;
            var end = new DateTime(int.Parse(season.Substring(0, 4)), int.Parse(season.Substring(5)), 1).AddMonths(1).AddDays(LastDay - 1);
            return (int)(end - localNow.Date).TotalDays + 1;
        }

        private static string Id(int year, int month) => $"{year:D4}-{month:D2}";
    }

    /// <summary>
    /// The player's festival (<see cref="Festivals"/>): the points so far and the prizes taken. A new
    /// festival starts again from nothing, and prizes not taken by its end are lost; a saved festival
    /// after this one (the clock was turned back) keeps the older one shut.
    /// </summary>
    public sealed class FestLog
    {
        /// <summary>The festival, by its start ("2026-12"); null before the first.</summary>
        public string Season { get; private set; }
        public int Points { get; private set; }
        public int Taken { get; private set; }
        /// <summary>The festival is on, as of the last <see cref="Roll"/>.</summary>
        public bool On { get; private set; }

        /// <summary>Which festival it is; Winter before the first, unused then.</summary>
        public Fest Fest => Festivals.Of(Season) ?? Fest.Winter;
        public IReadOnlyList<FestStep> Steps => Festivals.Steps(Fest);
        public bool Finished => Taken >= Festivals.StepCount;
        /// <summary>The next prize can be taken. Asked every frame by the HUD.</summary>
        public bool Ready => On && !Finished && Points >= Steps[Taken].Points;

        /// <summary>Opens or shuts the festival by the date, moving on to a new one.</summary>
        public void Roll(DateTime localNow)
        {
            var season = Festivals.Season(localNow);
            On = season != null && (Season == null || string.CompareOrdinal(season, Season) >= 0);
            if (!On || Season == season) return;
            Season = season;
            Points = Taken = 0;
        }

        /// <summary>Adds points while a festival is on, up to the last prize's; true if this made a prize ready.</summary>
        public bool Add(int points)
        {
            if (!On || points <= 0) return false;
            var was = Ready;
            Points = Math.Min(Festivals.MaxPoints, Points + points);
            return !was && Ready;
        }

        /// <summary>Takes the next prize; null if it is not ready. Its accessory goes to the wardrobe.</summary>
        public FestStep? Claim(Wardrobe wardrobe)
        {
            if (!Ready) return null;
            var step = Steps[Taken++];
            if (step.Gift != Accessory.None) wardrobe.Give(step.Gift);
            return step;
        }

        /// <summary>The log as saved: {season, points, taken}.</summary>
        public List<KeyValuePair<string, object>> Write() => new List<KeyValuePair<string, object>>
        {
            new KeyValuePair<string, object>("season", Season),
            new KeyValuePair<string, object>("points", Points),
            new KeyValuePair<string, object>("taken", Taken),
        };

        /// <summary>Reads a saved log; anything missing or broken reads as never played, and no prize counts as taken without its points.</summary>
        public static FestLog Read(object saved)
        {
            var log = new FestLog();
            if (!(saved is Dictionary<string, object> map) || !(map.TryGetValue("season", out var season) && season is string s)
                || Festivals.Of(s) == null) return log;
            log.Season = s;
            if (map.TryGetValue("points", out var p) && p is long points) log.Points = (int)Math.Max(0, Math.Min(Festivals.MaxPoints, points));
            if (map.TryGetValue("taken", out var t) && t is long taken)
            {
                log.Taken = (int)Math.Max(0, Math.Min(Festivals.StepCount, taken));
                while (log.Taken > 0 && log.Steps[log.Taken - 1].Points > log.Points) log.Taken--;
            }
            return log;
        }
    }
}
