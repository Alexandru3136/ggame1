using System;
using System.Collections.Generic;
using System.Globalization;

namespace CatConveyor.Core
{
    /// <summary>
    /// The level of the day, from level <see cref="FirstLevel"/>: one extra level a day, built like a level the
    /// player already won that had a special crate or basket, from a seed of the date. Its win pays
    /// <see cref="Bonus"/> coins over what any level pays. It moves neither the player's level nor the win streak.
    /// </summary>
    public static class DailyLevel
    {
        public const int FirstLevel = 25, Bonus = 150;
        // Its number, far over any level reached, tells it from the player's own: this plus the days since 2020.
        private const int Base = 1000000;
        private const int Lookback = 100; // Every pattern met comes up again within this many levels.
        private static readonly DateTime Epoch = new DateTime(2020, 1, 1);

        public static bool Open(int reached) => reached >= FirstLevel;

        /// <summary>Whether a level number is a day's, not one of the player's levels.</summary>
        public static bool Is(int number) => number >= Base;

        /// <summary>The number of a saved day's level ("yyyy-MM-dd"); 0 for anything else.</summary>
        public static int Number(string day) =>
            DateTime.TryParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) && date >= Epoch
                ? Base + (date - Epoch).Days : 0;

        /// <summary>The level a day's is built like: of the patterns the player met, one by the date, at its latest level won.</summary>
        public static int Like(int number, int reached)
        {
            var met = new List<int>();
            var seen = new HashSet<LevelPattern> { LevelPattern.Plain };
            for (var n = reached - 1; n > HandcraftedLevels.Count && n >= reached - Lookback; n--)
                if (seen.Add(LevelPatterns.Of(n, DifficultyCurve.TierOf(n)))) met.Add(n);
            return met.Count == 0 ? Math.Max(1, reached - 1) : met[new Rng(Rng.Seed(number, 0)).Next(met.Count)];
        }
    }
}
