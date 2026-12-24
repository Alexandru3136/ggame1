using System;

namespace CatConveyor.Core
{
    /// <summary>The boosters. AddSlots sends cats home (<see cref="GameSession.SendHome"/>); its name stays, as saves and reports hold it.</summary>
    public enum Booster { AddSlots, Magnet, Shuffle }

    /// <summary>
    /// Coin prices and rewards. A cleared basket pays 3 coins, plus 1 per combo step up to 6 (combos
    /// chain long, 7-9 on average, so an uncapped multiplier would pay thousands per level), and a
    /// win pays 100, doubled on hard and tripled on super hard levels. A normal level pays about
    /// 250-300 coins, all paid on the win (<see cref="LevelPurse"/>). These are the defaults: all but
    /// the start coins can be tuned remotely (<see cref="Tuning"/>).
    /// </summary>
    public static class Economy
    {
        public const int StartCoins = 300;
        public static int BasketCoins => Tuning.Current.BasketCoins;
        public static int MaxBasketCoins => Tuning.Current.MaxBasketCoins;
        public static int WinCoins => Tuning.Current.WinCoins;
        public static int AddSlotsCost => Tuning.Current.AddSlotsCost;
        public static int MagnetCost => Tuning.Current.MagnetCost;
        public static int ShuffleCost => Tuning.Current.ShuffleCost;
        /// <summary>The first Continue's price in coins; each later one in the same level doubles it, up to four times the first.</summary>
        public static int ContinueCoins => Tuning.Current.ContinueCoins;

        /// <summary>A Continue's price in coins after <paramref name="used"/> Continues in this level, paid either way: 250, 500, 1,000.</summary>
        public static int ContinueCost(int used) => ContinueCoins << Math.Min(Math.Max(0, used), 2);

        /// <summary>The analytics name of a Continue: "continue" for an ad, "continue_coins" for coins.</summary>
        public static string ContinueName(bool withCoins) => withCoins ? "continue_coins" : "continue";

        public static int Cost(Booster booster)
        {
            switch (booster)
            {
                case Booster.AddSlots: return AddSlotsCost;
                case Booster.Magnet: return MagnetCost;
                case Booster.Shuffle: return ShuffleCost;
                default: throw new ArgumentOutOfRangeException(nameof(booster));
            }
        }

        /// <summary>The analytics name of a booster.</summary>
        public static string Name(Booster booster)
        {
            switch (booster)
            {
                case Booster.AddSlots: return "add_slots";
                case Booster.Magnet: return "magnet";
                case Booster.Shuffle: return "shuffle";
                default: throw new ArgumentOutOfRangeException(nameof(booster));
            }
        }

        public static int WinReward(LevelTier tier) =>
            WinCoins * (tier == LevelTier.SuperHard ? 3 : tier == LevelTier.Hard ? 2 : 1);

        public static int BasketReward(int combo) => Math.Min(MaxBasketCoins, BasketCoins + Math.Max(0, combo - 1));

        /// <summary>Coins a game event pays: a cleared basket (by its combo) or the win; 0 for any other event.</summary>
        public static int Reward(GameEvent e, LevelTier tier)
        {
            switch (e.Type)
            {
                case GameEventType.BasketCleared: return BasketReward(e.Combo) * Math.Max(1, e.Holes / Basket.Size); // A double pays for two.
                case GameEventType.Won: return WinReward(tier);
                default: return 0;
            }
        }
    }
}
