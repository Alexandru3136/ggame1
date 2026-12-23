namespace CatConveyor.Core
{
    public readonly struct CapsuleResult
    {
        public CapsuleResult(Breed breed, bool isNew, int coins)
        {
            Breed = breed;
            IsNew = isNew;
            Coins = coins;
        }

        public Breed Breed { get; }
        public bool IsNew { get; }
        /// <summary>Coins a duplicate converted to; 0 for a new breed.</summary>
        public int Coins { get; }
    }

    /// <summary>Opens a capsule: a rarity by the published odds, then any breed of it with equal chance.</summary>
    public static class Capsule
    {
        /// <summary>The price in yarn balls, which only won levels give (<see cref="Wallet"/>): never in coins, which are sold.</summary>
        public const int Cost = 2;
        /// <summary>A new player's yarn: the first won level completes the first capsule.</summary>
        public const int StartYarn = 1;

        /// <summary>The yarn balls a won level gives: 1, 2 on a hard one, 3 on a super hard one.</summary>
        public static int YarnFor(LevelTier tier) => tier == LevelTier.SuperHard ? 3 : tier == LevelTier.Hard ? 2 : 1;

        /// <summary>Pays <see cref="Cost"/> and opens a capsule; a duplicate's coins go to the wallet. Null if the yarn is not there.</summary>
        public static CapsuleResult? Buy(Wallet wallet, Collection collection, Rng rng)
        {
            if (!wallet.TrySpendYarn(Cost)) return null;
            return OpenFree(wallet, collection, rng);
        }

        /// <summary>Opens a capsule without paying (the daily one, after a rewarded ad); a duplicate's coins go to the wallet.</summary>
        public static CapsuleResult OpenFree(Wallet wallet, Collection collection, Rng rng)
        {
            var result = Open(collection, rng);
            wallet.Add(result.Coins);
            return result;
        }

        public static CapsuleResult Open(Collection collection, Rng rng)
        {
            var roll = rng.Next(100);
            var rarity = Rarity.Common;
            for (var r = Rarity.Common; r <= Rarity.Legendary; r++)
            {
                rarity = r;
                roll -= Breeds.OddsPercent(r);
                if (roll < 0) break;
            }
            var pool = System.Linq.Enumerable.ToList(Breeds.OfRarity(rarity));
            var breed = pool[rng.Next(pool.Count)];
            var isNew = collection.Add(breed.Id);
            return new CapsuleResult(breed, isNew, isNew ? 0 : Breeds.DuplicateCoins(rarity));
        }
    }
}
