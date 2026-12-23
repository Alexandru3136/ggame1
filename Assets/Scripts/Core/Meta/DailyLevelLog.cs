using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>
    /// The player's <see cref="DailyLevel"/>: the day, the level it is built like (kept, so it stays the same all day
    /// however far the player gets), and whether it was won. A saved day after today (the clock was turned back) is kept.
    /// </summary>
    public sealed class DailyLevelLog
    {
        /// <summary>The day ("yyyy-MM-dd"); null before the first.</summary>
        public string Day { get; private set; }
        /// <summary>The level it is built like (<see cref="DailyLevel.Like"/>).</summary>
        public int Like { get; private set; } = 1;
        public bool Won { get; private set; }

        /// <summary>The level's number; 0 before the first day.</summary>
        public int Number => DailyLevel.Number(Day);

        /// <summary>Moves on to today's level if a new day began and the player reached it.</summary>
        public void Roll(DateTime localNow, int reached)
        {
            var today = AdRules.Day(localNow);
            if (!DailyLevel.Open(reached) || Day == today || (Day != null && AdRules.AheadOf(Day, localNow))) return;
            Day = today;
            Like = DailyLevel.Like(Number, reached);
            Won = false;
        }

        /// <summary>Builds the level; the same one each time. Pure, so it may run on a worker thread.</summary>
        public CatalogLevel Build() => LevelCatalog.Generate(Number, Like);

        /// <summary>Counts a won level: the bonus coins, once; 0 for another day's, finished after midnight.</summary>
        public int Win(int number)
        {
            if (Won || Day == null || number != Number) return 0;
            Won = true;
            return DailyLevel.Bonus;
        }

        /// <summary>The log as saved: {day, like, won}.</summary>
        public List<KeyValuePair<string, object>> Write() => new List<KeyValuePair<string, object>>
        {
            new KeyValuePair<string, object>("day", Day),
            new KeyValuePair<string, object>("like", Like),
            new KeyValuePair<string, object>("won", Won),
        };

        /// <summary>Reads a saved log; anything missing or broken reads as not started.</summary>
        public static DailyLevelLog Read(object saved)
        {
            var log = new DailyLevelLog();
            if (!(saved is Dictionary<string, object> map) || !(map.TryGetValue("day", out var day) && day is string d) || DailyLevel.Number(d) == 0) return log;
            log.Day = d;
            if (map.TryGetValue("like", out var like) && like is long l) log.Like = (int)Math.Max(1, Math.Min(DailyLevel.Number(d) - 1, l));
            log.Won = map.TryGetValue("won", out var won) && won is bool w && w;
            return log;
        }
    }
}
