namespace CatConveyor.Core
{
    /// <summary>The collection's prizes (<see cref="CollectionSets"/>).</summary>
    public static partial class Texts
    {
        /// <summary>What a set gives: "+300 de monede · Clopoțel".</summary>
        public static string SetPrize(Rarity rarity) =>
            "+" + Coins(CollectionSets.Coins(rarity)) + " · " + AccessoryName(CollectionSets.Gift(rarity));

        /// <summary>On a set accessory's button in the wardrobe, before it is won.</summary>
        public static string SetPrizeTag => L("Premiu de colecție", "Collection prize", "Premio de colección", "Prêmio de coleção",
            "Sammlungspreis", "Prix de collection");

        /// <summary>How a set's prize is won.</summary>
        public static string SetHow(Rarity rarity)
        {
            var name = L(
                new[] { "comune", "rare", "epice", "legendare" }, new[] { "common", "rare", "epic", "legendary" },
                new[] { "comunes", "raros", "épicos", "legendarios" }, new[] { "comuns", "raros", "épicos", "lendários" },
                new[] { "gewöhnlichen", "seltenen", "epischen", "legendären" },
                new[] { "communs", "rares", "épiques", "légendaires" })[(int)rarity];
            return L($"Strânge toate pisicile {name} ca să iei premiul", $"Collect every {name} cat to get the prize",
                $"Reúne todos los gatos {name} para conseguir el premio", $"Junte todos os gatos {name} para ganhar o prêmio",
                $"Sammle alle {name} Katzen, um den Preis zu bekommen", $"Réunis tous les chats {name} pour gagner le prix");
        }
    }
}
