namespace CatConveyor.Core
{
    /// <summary>The store screen and what a purchase brings.</summary>
    public static partial class Texts
    {
        public static string StoreTitle => L("Magazin", "Store");
        public static string YouHave(int coins) => L($"Ai {Coins(coins)}", $"You have {Coins(coins)}");
        public static string StarterPack => L("Pachet de start", "Starter pack");
        public static string StarterContents(int coins, int boosters) =>
            L($"{Coins(coins)}, o pisică rară și {boosters} din fiecare booster", $"{Coins(coins)}, a rare cat and {boosters} of each booster");
        public static string OneTimeOnly => L("o singură dată", "one time only");
        public static string CoinsHeading => L("Monede", "Coins");
        public static string PopularTag => L("Popular", "Popular");
        public static string BestValueTag => L("Cel mai avantajos", "Best value");
        public static string NoAds => L("Fără reclame", "No ads");
        public static string NoAdsWhat => L("Scoate reclamele dintre niveluri și bannerul de jos. Cele cu recompensă rămân.", "Removes the ads between levels and the bottom banner. Rewarded ads stay.");
        public static string RestorePurchases => L("Restaurează cumpărăturile", "Restore purchases");
        public static string FreeCoinsLeft(int left) => L($"cu reclamă · încă {left} azi", $"with an ad · {left} more today");
        public static string Active => L("Activ", "Active");
        public static string Unavailable => L("Indisponibil", "Unavailable");
        public static string StoreDown => L("Magazinul nu răspunde acum. Încearcă mai târziu, cu internet.", "The store isn't answering right now. Try again later, online.");
        public static string PurchasesRestored => L("Gata: cumpărăturile tale sunt înapoi.", "Done: your purchases are back.");
        public static string RestoreFailed => L("Nu s-au putut restaura cumpărăturile. Încearcă mai târziu.", "Your purchases couldn't be restored. Try again later.");
        public static string GotCoins(int coins) => L($"Ai primit {Coins(coins)}.", $"You got {Coins(coins)}.");

        /// <summary>A product's name, as the simulated purchase card shows it.</summary>
        public static string ProductName(Product product, int coins, int boosters) =>
            product == Product.NoAds ? NoAds
            : product == Product.Starter ? $"{StarterPack}: {StarterContents(coins, boosters)}"
            : Coins(coins);

        public static string NoAdsBought => L("Gata: fără reclame între niveluri și fără banner.", "Done: no more ads between levels and no banner.");

        /// <summary>What a paid pack brought: its coins, boosters and the breed, if it had one.</summary>
        public static string GotPack(int coins, int boosters, string breedId)
        {
            var got = Coins(coins) + (boosters > 0 ? L($", {boosters} din fiecare booster", $", {boosters} of each booster") : "");
            return breedId == null ? L($"Ai primit {got}.", $"You got {got}.") : L($"Ai primit {got} și pe {BreedName(breedId)}!", $"You got {got} and {BreedName(breedId)}!");
        }
    }
}
