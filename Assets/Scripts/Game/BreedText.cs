using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>Player-facing Romanian names of breeds, rarities, colors and boosters.</summary>
    public static class BreedText
    {
        public static string Name(string breedId)
        {
            switch (breedId)
            {
                case "ginger": return "Roșcată";
                case "british": return "British";
                case "black": return "Neagră";
                case "white": return "Albă";
                case "chocolate": return "Ciocolatie";
                case "persian": return "Persană roșie";
                case "russian": return "Albastră rusească";
                case "tuxedo": return "Smoking";
                case "siamese": return "Siameză";
                case "bengal": return "Bengaleză";
                case "calico": return "Calico";
                case "scottish": return "Scottish Fold";
                case "bombay": return "Bombay";
                case "ragdoll": return "Ragdoll";
                case "abyssinian": return "Abisiniană";
                case "maneki": return "Maneki de aur";
                case "galaxy": return "Pisica cosmică";
                default: return breedId;
            }
        }

        public static string Rarity(Rarity rarity) => new[] { "Comună", "Rară", "Epică", "Legendară" }[(int)rarity];

        public static string Color(Coat coat) => new[] { "Roșu", "Albastru", "Verde", "Galben", "Mov" }[(int)coat];

        /// <summary>The color as it reads after "bilele": "bilele roșii".</summary>
        /// <summary>A booster's name, as on its button's label.</summary>
        public static string Booster(Booster booster) => new[] { "+4 locuri", "Magnet", "Amestecă" }[(int)booster];

        public static string Balls(Coat coat) => new[] { "roșii", "albastre", "verzi", "galbene", "mov" }[(int)coat];
    }
}
