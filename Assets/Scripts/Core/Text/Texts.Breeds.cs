namespace CatConveyor.Core
{
    /// <summary>The names of breeds, rarities, colors and boosters.</summary>
    public static partial class Texts
    {
        public static string BreedName(string breedId)
        {
            switch (breedId)
            {
                case "ginger": return L("Roșcată", "Ginger");
                case "british": return "British";
                case "black": return L("Neagră", "Black");
                case "white": return L("Albă", "White");
                case "chocolate": return L("Ciocolatie", "Chocolate");
                case "persian": return L("Persană roșie", "Red Persian");
                case "russian": return L("Albastră rusească", "Russian Blue");
                case "tuxedo": return L("Smoking", "Tuxedo");
                case "siamese": return L("Siameză", "Siamese");
                case "bengal": return L("Bengaleză", "Bengal");
                case "calico": return "Calico";
                case "scottish": return "Scottish Fold";
                case "bombay": return "Bombay";
                case "ragdoll": return "Ragdoll";
                case "abyssinian": return L("Abisiniană", "Abyssinian");
                case "maneki": return L("Maneki de aur", "Golden Maneki");
                case "galaxy": return L("Pisica cosmică", "Cosmic Cat");
                default: return breedId;
            }
        }

        public static string RarityName(Rarity rarity) =>
            Language == Language.Romanian ? new[] { "Comună", "Rară", "Epică", "Legendară" }[(int)rarity] : new[] { "Common", "Rare", "Epic", "Legendary" }[(int)rarity];

        public static string ColorName(Coat coat) =>
            Language == Language.Romanian ? new[] { "Roșu", "Albastru", "Verde", "Galben", "Mov" }[(int)coat] : new[] { "Red", "Blue", "Green", "Yellow", "Purple" }[(int)coat];

        /// <summary>The color as it reads with "balls": "bilele roșii", "the red balls".</summary>
        public static string Balls(Coat coat) =>
            Language == Language.Romanian ? new[] { "roșii", "albastre", "verzi", "galbene", "mov" }[(int)coat] : new[] { "red", "blue", "green", "yellow", "purple" }[(int)coat];

        /// <summary>A booster's name, as on its button's label.</summary>
        public static string BoosterName(Booster booster) =>
            Language == Language.Romanian ? new[] { "+4 locuri", "Magnet", "Amestecă" }[(int)booster] : new[] { "+4 slots", "Magnet", "Shuffle" }[(int)booster];
    }
}
