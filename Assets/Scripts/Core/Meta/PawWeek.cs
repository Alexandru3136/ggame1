using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>A prize of the paw week: the paws it needs, its coins, and whether a booster comes with it.</summary>
    public readonly struct PawStep
    {
        public PawStep(int paws, int coins, bool booster)
        {
            Paws = paws;
            Coins = coins;
            Booster = booster;
        }

        public int Paws { get; }
        public int Coins { get; }
        public bool Booster { get; }
    }

    /// <summary>
    /// The weekly event, from Monday to Sunday: won levels give paws (hard ones more), and the
    /// paws reach five prizes in turn, the last one the biggest. Opens with the daily missions and
    /// sits under them; a few levels a day reach the end of the week (RELEASE_AUDIT M13).
    /// </summary>
    public static class PawWeek
    {
        public static readonly IReadOnlyList<PawStep> Steps = new[]
        {
            new PawStep(5, 100, false),
            new PawStep(12, 150, true),
            new PawStep(20, 200, false),
            new PawStep(30, 250, true),
            new PawStep(40, 400, true),
        };

        public static int MaxPaws => Steps[Steps.Count - 1].Paws;

        /// <summary>The paws a won level gives: 1, 2 for a hard one, 3 for a super hard one.</summary>
        public static int Paws(LevelTier tier) => tier == LevelTier.SuperHard ? 3 : tier == LevelTier.Hard ? 2 : 1;

        /// <summary>The week a day belongs to, by its Monday ("yyyy-MM-dd").</summary>
        public static string Week(DateTime localNow) => AdRules.Day(localNow.Date.AddDays(-DaysIn(localNow)));

        /// <summary>The days left in the week, today included: 7 on a Monday, 1 on a Sunday.</summary>
        public static int DaysLeft(DateTime localNow) => 7 - DaysIn(localNow);

        /// <summary>The booster that comes with a prize of a week, the same on every phone; null if it has none.</summary>
        public static Booster? Prize(string week, int step) => step < 0 || step >= Steps.Count || !Steps[step].Booster ? (Booster?)null
            : BoosterInventory.All[new Rng(Missions.Seed(week) ^ (0x9E3779B9UL * (ulong)(step + 1))).Next(BoosterInventory.All.Count)];

        private static int DaysIn(DateTime day) => ((int)day.DayOfWeek + 6) % 7;
    }
}
