namespace CatConveyor.Core
{
    /// <summary>The store screen and what a purchase brings.</summary>
    public static partial class Texts
    {
        public static string StoreTitle => L("Magazin", "Store", "Tienda", "Loja", "Shop", "Boutique");
        public static string YouHave(int coins) => L($"Ai {Coins(coins)}", $"You have {Coins(coins)}",
            $"Tienes {Coins(coins)}", $"Você tem {Coins(coins)}", $"Du hast {Coins(coins)}", $"Tu as {Coins(coins)}");
        public static string StarterPack => L("Pachet de start", "Starter pack", "Pack de inicio", "Pacote inicial", "Startpaket", "Pack de départ");
        /// <summary>What the starter pack holds, its cat by name; <paramref name="breedId"/> null when it brings none.</summary>
        public static string StarterContents(int coins, int boosters, string breedId)
        {
            var given = Coins(coins) + (breedId == null ? "" : ", " + BreedName(breedId));
            return L($"{given} și {boosters} din fiecare booster", $"{given} and {boosters} of each booster", $"{given} y {boosters} de cada booster",
                $"{given} e {boosters} de cada booster", $"{given} und {boosters} von jedem Booster", $"{given} et {boosters} de chaque booster");
        }
        public static string OneTimeOnly => L("o singură dată", "one time only", "solo una vez", "só uma vez", "nur einmal", "une seule fois");
        public static string CoinsHeading => L("Monede", "Coins", "Monedas", "Moedas", "Münzen", "Pièces");
        public static string PopularTag => L("Popular", "Popular", "Popular", "Popular", "Beliebt", "Populaire");
        public static string BestValueTag => L("Cel mai avantajos", "Best value", "Mejor precio", "Melhor preço", "Bester Preis", "Meilleur prix");
        public static string NoAds => L("Fără reclame", "No ads", "Sin anuncios", "Sem anúncios", "Keine Werbung", "Sans pub");
        public static string NoAdsWhat => L(
            "Scoate reclamele dintre niveluri și bannerul de jos. Cele cu recompensă rămân.",
            "Removes the ads between levels and the bottom banner. Rewarded ads stay.",
            "Quita los anuncios entre niveles y el banner de abajo. Los anuncios con recompensa se quedan.",
            "Remove os anúncios entre os níveis e o banner de baixo. Os anúncios com recompensa continuam.",
            "Entfernt die Werbung zwischen den Levels und das Banner unten. Werbung mit Belohnung bleibt.",
            "Retire les pubs entre les niveaux et la bannière du bas. Les pubs avec récompense restent.");
        public static string RestorePurchases => L("Restaurează cumpărăturile", "Restore purchases",
            "Restaurar compras", "Restaurar compras", "Käufe wiederherstellen", "Restaurer les achats");
        public static string FreeCoinsLeft(int left) => L($"cu reclamă · încă {left} azi", $"with an ad · {left} more today",
            $"con un anuncio · {left} más hoy", $"com um anúncio · mais {left} hoje", $"mit Werbung · heute noch {left}", $"avec une pub · encore {left} aujourd'hui");
        public static string Active => L("Activ", "Active", "Activo", "Ativo", "Aktiv", "Actif");
        public static string Unavailable => L("Indisponibil", "Unavailable", "No disponible", "Indisponível", "Nicht verfügbar", "Indisponible");
        public static string StoreDown => L(
            "Magazinul nu răspunde acum. Încearcă mai târziu, cu internet.", "The store isn't answering right now. Try again later, online.",
            "La tienda no responde ahora. Inténtalo más tarde, con internet.", "A loja não está respondendo agora. Tente mais tarde, com internet.",
            "Der Shop antwortet gerade nicht. Versuch es später mit Internet.", "La boutique ne répond pas pour l'instant. Réessaie plus tard, avec internet.");
        public static string PurchasesRestored => L("Gata: cumpărăturile tale sunt înapoi.", "Done: your purchases are back.",
            "Listo: tus compras han vuelto.", "Pronto: suas compras estão de volta.", "Fertig: Deine Käufe sind wieder da.", "C'est fait : tes achats sont de retour.");
        public static string RestoreFailed => L(
            "Nu s-au putut restaura cumpărăturile. Încearcă mai târziu.", "Your purchases couldn't be restored. Try again later.",
            "No se pudieron restaurar tus compras. Inténtalo más tarde.", "Não foi possível restaurar suas compras. Tente mais tarde.",
            "Deine Käufe konnten nicht wiederhergestellt werden. Versuch es später.", "Impossible de restaurer tes achats. Réessaie plus tard.");
        public static string GotCoins(int coins) => L($"Ai primit {Coins(coins)}.", $"You got {Coins(coins)}.",
            $"Has recibido {Coins(coins)}.", $"Você recebeu {Coins(coins)}.", $"Du hast {Coins(coins)} bekommen.", $"Tu as reçu {Coins(coins)}.");

        /// <summary>A product's name, as the simulated purchase card shows it.</summary>
        public static string ProductName(Product product, int coins) =>
            product == Product.NoAds ? NoAds
            : product == Product.Starter ? StarterPack
            : Coins(coins);

        public static string NoAdsBought => L(
            "Gata: fără reclame între niveluri și fără banner.", "Done: no more ads between levels and no banner.",
            "Listo: sin anuncios entre niveles y sin banner.", "Pronto: sem anúncios entre os níveis e sem banner.",
            "Fertig: keine Werbung mehr zwischen den Levels und kein Banner.", "C'est fait : plus de pubs entre les niveaux ni de bannière.");

        /// <summary>What a paid pack brought: its coins, boosters and the breed, if it had one.</summary>
        public static string GotPack(int coins, int boosters, string breedId)
        {
            var got = Coins(coins) + (boosters > 0
                ? L($", {boosters} din fiecare booster", $", {boosters} of each booster", $", {boosters} de cada booster",
                    $", {boosters} de cada booster", $", {boosters} von jedem Booster", $", {boosters} de chaque booster")
                : "");
            if (breedId == null)
                return L($"Ai primit {got}.", $"You got {got}.", $"Has recibido {got}.", $"Você recebeu {got}.", $"Du hast {got} bekommen.", $"Tu as reçu {got}.");
            var breed = BreedName(breedId);
            return L($"Ai primit {got} și pe {breed}!", $"You got {got} and {breed}!", $"¡Has recibido {got} y a {breed}!",
                $"Você recebeu {got} e {breed}!", $"Du hast {got} und {breed} bekommen!", $"Tu as reçu {got} et {breed} !");
        }
    }
}
