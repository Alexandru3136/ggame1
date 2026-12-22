using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>A prize of the winter festival: the snowflakes it needs, and its coins or its accessory.</summary>
    public readonly struct FestStep
    {
        public FestStep(int flakes, int coins, Accessory gift)
        {
            Flakes = flakes;
            Coins = coins;
            Gift = gift;
        }

        public int Flakes { get; }
        public int Coins { get; }
        /// <summary>An accessory only the festival gives; <see cref="Accessory.None"/> for a coin prize.</summary>
        public Accessory Gift { get; }
    }

    /// <summary>
    /// The winter festival, a season event from 1 December to 10 January: won levels give snowflakes
    /// (hard ones more, as paws do), and the snowflakes reach four prizes in turn, two of them
    /// accessories no coins can buy, a scarf and a woolly hat, kept for good. Opens with the daily
    /// missions and sits under the paw week; about 35 levels over the six weeks reach the end.
    /// </summary>
    public static class WinterFest
    {
        public static readonly IReadOnlyList<FestStep> Steps = new[]
        {
            new FestStep(8, 250, Accessory.None),
            new FestStep(20, 0, Accessory.Scarf),
            new FestStep(35, 500, Accessory.None),
            new FestStep(50, 0, Accessory.WoollyHat),
        };

        public const int LastDay = 10; // Of January.

        public static int MaxFlakes => Steps[Steps.Count - 1].Flakes;

        /// <summary>The snowflakes a won level gives: as many as its paws.</summary>
        public static int Flakes(LevelTier tier) => PawWeek.Paws(tier);

        /// <summary>The festival a day belongs to, by its December's year ("2026"); null outside it.</summary>
        public static string Season(DateTime localNow)
        {
            if (localNow.Month == 12) return localNow.Year.ToString();
            return localNow.Month == 1 && localNow.Day <= LastDay ? (localNow.Year - 1).ToString() : null;
        }

        /// <summary>The days left in the festival, today included; 0 outside it.</summary>
        public static int DaysLeft(DateTime localNow)
        {
            if (Season(localNow) == null) return 0;
            var end = new DateTime(localNow.Month == 12 ? localNow.Year + 1 : localNow.Year, 1, LastDay);
            return (int)(end - localNow.Date).TotalDays + 1;
        }
    }

    /// <summary>
    /// The player's winter festival (<see cref="WinterFest"/>): the snowflakes so far and the prizes
    /// taken. A new festival starts again from nothing, and prizes not taken by its end are lost; a
    /// saved festival after this one (the clock was turned back) stays shut.
    /// </summary>
    public sealed class FestLog
    {
        /// <summary>The festival, by its December's year; null before the first.</summary>
        public string Season { get; private set; }
        public int Flakes { get; private set; }
        public int Taken { get; private set; }
        /// <summary>The festival is on, as of the last <see cref="Roll"/>.</summary>
        public bool On { get; private set; }

        public bool Finished => Taken >= WinterFest.Steps.Count;
        /// <summary>The next prize can be taken. Asked every frame by the HUD.</summary>
        public bool Ready => On && !Finished && Flakes >= WinterFest.Steps[Taken].Flakes;

        /// <summary>Opens or shuts the festival by the date, moving on to a new one.</summary>
        public void Roll(DateTime localNow)
        {
            var season = WinterFest.Season(localNow);
            On = season != null && (Season == null || string.CompareOrdinal(season, Season) >= 0);
            if (!On || Season == season) return;
            Season = season;
            Flakes = Taken = 0;
        }

        /// <summary>Adds snowflakes while the festival is on, up to the last prize's; true if this made a prize ready.</summary>
        public bool Add(int flakes)
        {
            if (!On || flakes <= 0) return false;
            var was = Ready;
            Flakes = Math.Min(WinterFest.MaxFlakes, Flakes + flakes);
            return !was && Ready;
        }

        /// <summary>Takes the next prize; null if it is not ready. Its accessory goes to the wardrobe.</summary>
        public FestStep? Claim(Wardrobe wardrobe)
        {
            if (!Ready) return null;
            var step = WinterFest.Steps[Taken++];
            if (step.Gift != Accessory.None) wardrobe.Give(step.Gift);
            return step;
        }

        /// <summary>The log as saved: {season, flakes, taken}.</summary>
        public List<KeyValuePair<string, object>> Write() => new List<KeyValuePair<string, object>>
        {
            new KeyValuePair<string, object>("season", Season),
            new KeyValuePair<string, object>("flakes", Flakes),
            new KeyValuePair<string, object>("taken", Taken),
        };

        /// <summary>Reads a saved log; anything missing or broken reads as never played, and no prize counts as taken without its snowflakes.</summary>
        public static FestLog Read(object saved)
        {
            var log = new FestLog();
            if (!(saved is Dictionary<string, object> map) || !(map.TryGetValue("season", out var season) && season is string s)) return log;
            log.Season = s;
            if (map.TryGetValue("flakes", out var f) && f is long flakes) log.Flakes = (int)Math.Max(0, Math.Min(WinterFest.MaxFlakes, flakes));
            if (map.TryGetValue("taken", out var t) && t is long taken)
            {
                log.Taken = (int)Math.Max(0, Math.Min(WinterFest.Steps.Count, taken));
                while (log.Taken > 0 && WinterFest.Steps[log.Taken - 1].Flakes > log.Flakes) log.Taken--;
            }
            return log;
        }
    }
}
