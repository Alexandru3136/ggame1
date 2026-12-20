using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>What a daily mission counts.</summary>
    public enum MissionKind { WinLevels, FillBaskets, Combo, UseBoosters, OpenCapsules, WinHard }

    /// <summary>A daily mission: reach <see cref="Target"/> of its kind for <see cref="Coins"/>.</summary>
    public readonly struct Mission
    {
        public Mission(MissionKind kind, int target, int coins)
        {
            Kind = kind;
            Target = target;
            Coins = coins;
        }

        public MissionKind Kind { get; }
        public int Target { get; }
        public int Coins { get; }
    }

    /// <summary>
    /// The daily missions, from level <see cref="FirstLevel"/>: <see cref="PerDay"/> a day, of
    /// different kinds, picked from the date so they stay the same all day. All of them claimed
    /// open the day's chest: <see cref="BonusCoins"/> and a booster. The rewards are small next to
    /// a level's 250-300 coins, so missions guide play more than they pay (RELEASE_AUDIT M14).
    /// </summary>
    public static class Missions
    {
        public const int FirstLevel = 5, PerDay = 3, BonusCoins = 100;

        private static readonly (MissionKind Kind, int Min, int Max, int Step, int Coins)[] Pool =
        {
            (MissionKind.WinLevels, 2, 4, 1, 75),
            (MissionKind.FillBaskets, 20, 40, 5, 50),
            (MissionKind.Combo, 8, 12, 1, 75),
            (MissionKind.UseBoosters, 1, 2, 1, 50),
            (MissionKind.OpenCapsules, 1, 1, 1, 50),
            (MissionKind.WinHard, 1, 1, 1, 100),
        };

        public static bool Open(int reached) => reached >= FirstLevel;

        /// <summary>A kind as analytics names it: "win_levels", "fill_baskets".</summary>
        public static string Name(MissionKind kind) =>
            System.Text.RegularExpressions.Regex.Replace(kind.ToString(), "(?<=.)([A-Z])", "_$1").ToLowerInvariant();

        /// <summary>The missions of a day ("yyyy-MM-dd").</summary>
        public static Mission[] Of(string day)
        {
            var rng = new Rng(Seed(day));
            var kinds = new List<int>();
            for (var i = 0; i < Pool.Length; i++) kinds.Add(i);
            rng.Shuffle(kinds);
            var missions = new Mission[PerDay];
            for (var i = 0; i < PerDay; i++)
            {
                var p = Pool[kinds[i]];
                missions[i] = new Mission(p.Kind, p.Min + p.Step * rng.Next((p.Max - p.Min) / p.Step + 1), p.Coins);
            }
            return missions;
        }

        /// <summary>The booster in a day's chest.</summary>
        public static Booster Bonus(string day) =>
            BoosterInventory.All[new Rng(Seed(day) ^ 0xB0B0UL).Next(BoosterInventory.All.Count)];

        // FNV-1a over the date: the same on every phone and runtime (string.GetHashCode is not).
        internal static ulong Seed(string day)
        {
            var hash = 14695981039346656037UL;
            foreach (var c in day ?? "")
            {
                hash ^= c;
                hash *= 1099511628211UL;
            }
            return hash;
        }
    }
}
