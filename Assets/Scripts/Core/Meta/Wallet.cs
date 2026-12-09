using System;

namespace CatConveyor.Core
{
    /// <summary>The player's coins. Never negative: a purchase either goes through whole or not at all.</summary>
    public sealed class Wallet
    {
        public Wallet(int coins = Economy.StartCoins) => Coins = Math.Max(0, coins);

        public int Coins { get; private set; }

        public bool CanAfford(int amount) => amount >= 0 && Coins >= amount;

        public void Add(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Coins += amount;
        }

        /// <summary>Spends <paramref name="amount"/> coins; returns false, changing nothing, if they are not there.</summary>
        public bool TrySpend(int amount)
        {
            if (!CanAfford(amount)) return false;
            Coins -= amount;
            return true;
        }
    }
}
