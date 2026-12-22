using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>What a daily mission counts.</summary>
    public enum MissionKind { WinLevels, FillBaskets, Combo, UseBoosters, OpenCapsules, WinHard, FillColor, DressedCats, SpecialCrates, WinUnaided }

    /// <summary>
    /// What the player has that some missions need, taken when the day's missions are picked and kept with them:
    /// special crates (<see cref="Missions.SpecialFrom"/>) and an accessory worn on some color.
    /// </summary>
    [Flags]
    public enum MissionGates { None = 0, Special = 1, Dressed = 2 }

    /// <summary>
    /// A daily mission: reach <see cref="Target"/> of its kind for <see cref="Coins"/>; a
    /// <see cref="MissionKind.FillColor"/> one counts the baskets of <see cref="Color"/> only.
    /// </summary>
    public readonly struct Mission
    {
        public Mission(MissionKind kind, int target, int coins, Coat color = Coat.Red)
        {
            Kind = kind;
            Target = target;
            Coins = coins;
            Color = color;
        }

        public MissionKind Kind { get; }
        public int Target { get; }
        public int Coins { get; }
        public Coat Color { get; }
    }

    /// <summary>
    /// The daily missions, from level <see cref="FirstLevel"/>: <see cref="PerDay"/> a day, of
    /// different kinds, picked from the date and the player's <see cref="MissionGates"/> so they stay the
    /// same all day; the color of a color mission comes from the date too. All of them claimed
    /// open the day's chest: <see cref="BonusCoins"/> and a booster. The rewards are small next to
    /// a level's 250-300 coins, so missions guide play more than they pay (RELEASE_AUDIT M14).
    /// </summary>
    public static class Missions
    {
        public const int FirstLevel = 5, PerDay = 3, BonusCoins = 100;
        /// <summary>The level from which special-crate missions come up: padlocks join sleepy crates there.</summary>
        public const int SpecialFrom = 23;

        private static readonly (MissionKind Kind, int Min, int Max, int Step, int Coins, MissionGates Gate)[] Pool =
        {
            (MissionKind.WinLevels, 2, 4, 1, 75, MissionGates.None),
            (MissionKind.FillBaskets, 20, 40, 5, 50, MissionGates.None),
            (MissionKind.Combo, 8, 12, 1, 75, MissionGates.None),
            (MissionKind.UseBoosters, 1, 2, 1, 50, MissionGates.None),
            (MissionKind.OpenCapsules, 1, 1, 1, 50, MissionGates.None),
            (MissionKind.WinHard, 1, 1, 1, 100, MissionGates.None),
            (MissionKind.FillColor, 6, 12, 3, 75, MissionGates.None),
            (MissionKind.DressedCats, 15, 30, 5, 75, MissionGates.Dressed),
            (MissionKind.SpecialCrates, 3, 6, 1, 75, MissionGates.Special),
            (MissionKind.WinUnaided, 1, 2, 1, 100, MissionGates.None),
        };

        public static bool Open(int reached) => reached >= FirstLevel;

        /// <summary>The gates a player at level <paramref name="reached"/> with that wardrobe opens.</summary>
        public static MissionGates Gates(int reached, Wardrobe wardrobe) =>
            (reached >= SpecialFrom ? MissionGates.Special : MissionGates.None) |
            (Collection.AllCoats.Any(c => wardrobe.WornOn(c) != Accessory.None) ? MissionGates.Dressed : MissionGates.None);

        /// <summary>A kind as analytics names it: "win_levels", "fill_baskets".</summary>
        public static string Name(MissionKind kind) =>
            System.Text.RegularExpressions.Regex.Replace(kind.ToString(), "(?<=.)([A-Z])", "_$1").ToLowerInvariant();

        /// <summary>The missions of a day ("yyyy-MM-dd") for a player with those gates.</summary>
        public static Mission[] Of(string day, MissionGates gates = MissionGates.None)
        {
            var rng = new Rng(Seed(day));
            var kinds = new List<int>();
            for (var i = 0; i < Pool.Length; i++)
                if ((Pool[i].Gate & gates) == Pool[i].Gate) kinds.Add(i);
            rng.Shuffle(kinds);
            var color = Collection.AllCoats[new Rng(Seed(day) ^ 0xC010UL).Next(Collection.AllCoats.Count)];
            var missions = new Mission[PerDay];
            for (var i = 0; i < PerDay; i++)
            {
                var p = Pool[kinds[i]];
                missions[i] = new Mission(p.Kind, p.Min + p.Step * rng.Next((p.Max - p.Min) / p.Step + 1), p.Coins, color);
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
