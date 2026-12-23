using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// The player's coins, and the yarn balls that open capsules. Never negative: a purchase either goes
    /// through whole or not at all. Yarn comes only from won levels: nothing sold for money, or bought with
    /// coins, may ever add any, since a capsule's cat is random (docs/AGE_RATING.md).
    /// </summary>
    public sealed class Wallet
    {
        public Wallet(int coins = Economy.StartCoins, int yarn = Capsule.StartYarn)
        {
            Coins = Math.Max(0, coins);
            Yarn = Math.Max(0, yarn);
        }

        public int Coins { get; private set; }
        public int Yarn { get; private set; }

        /// <summary>Pays a won level's yarn (<see cref="Capsule.YarnFor"/>) and returns how much.</summary>
        public int WinYarn(LevelTier tier)
        {
            var won = Capsule.YarnFor(tier);
            Yarn += won;
            return won;
        }

        /// <summary>Spends <paramref name="amount"/> yarn balls; returns false, changing nothing, if they are not there.</summary>
        public bool TrySpendYarn(int amount)
        {
            if (amount < 0 || Yarn < amount) return false;
            Yarn -= amount;
            return true;
        }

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
