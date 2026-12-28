namespace CatConveyor.Core
{
    /// <summary>The names of breeds, rarities, colors and boosters.</summary>
    public static partial class Texts
    {
        public static string BreedName(string breedId)
        {
            switch (breedId)
            {
                case "ginger": return L("Roșcată", "Ginger", "Pelirroja", "Ruiva", "Rote Katze", "Rousse");
                case "british": return "British";
                case "black": return L("Neagră", "Black", "Negra", "Preta", "Schwarze Katze", "Noire");
                case "white": return L("Albă", "White", "Blanca", "Branca", "Weiße Katze", "Blanche");
                case "chocolate": return L("Ciocolatie", "Chocolate", "Chocolate", "Chocolate", "Schoko", "Chocolat");
                case "persian": return L("Persană roșie", "Red Persian", "Persa roja", "Persa vermelha", "Rote Perser", "Persan roux");
                case "russian": return L("Albastră rusească", "Russian Blue", "Azul ruso", "Azul russo", "Russisch Blau", "Bleu russe");
                case "tuxedo": return L("Smoking", "Tuxedo", "Esmoquin", "Smoking", "Smoking", "Smoking");
                case "siamese": return L("Siameză", "Siamese", "Siamesa", "Siamesa", "Siamkatze", "Siamoise");
                case "bengal": return L("Bengaleză", "Bengal", "Bengalí", "Bengal", "Bengal", "Bengal");
                case "calico": return "Calico";
                case "scottish": return "Scottish Fold";
                case "bombay": return "Bombay";
                case "ragdoll": return "Ragdoll";
                case "abyssinian": return L("Abisiniană", "Abyssinian", "Abisinia", "Abissínia", "Abessinier", "Abyssine");
                case "maneki": return L("Maneki de aur", "Golden Maneki", "Maneki dorada", "Maneki dourada", "Goldene Maneki", "Maneki dorée");
                case "galaxy": return L("Pisica cosmică", "Cosmic Cat", "Gato cósmico", "Gato cósmico", "Kosmische Katze", "Chat cosmique");
                case "silver": return L("Tigrată argintie", "Silver Tabby", "Atigrada plateada", "Tigrada prateada", "Silber-Tabby", "Tigrée argentée");
                case "cream": return L("Crem", "Cream", "Crema", "Creme", "Creme", "Crème");
                case "mainecoon": return "Maine Coon";
                case "sphynx": return "Sphynx";
                case "tortie": return L("Șildpat", "Tortoiseshell", "Carey", "Escaminha", "Schildpatt", "Écaille de tortue");
                case "turkishvan": return L("Van turcească", "Turkish Van", "Van turco", "Van turco", "Türkisch Van", "Van turc");
                case "rainbow": return L("Pisica curcubeu", "Rainbow Cat", "Gato arcoíris", "Gato arco-íris", "Regenbogenkatze", "Chat arc-en-ciel");
                default: return breedId;
            }
        }

        public static string RarityName(Rarity rarity) => L(
            new[] { "Comună", "Rară", "Epică", "Legendară" },
            new[] { "Common", "Rare", "Epic", "Legendary" },
            new[] { "Común", "Rara", "Épica", "Legendaria" },
            new[] { "Comum", "Rara", "Épica", "Lendária" },
            new[] { "Gewöhnlich", "Selten", "Episch", "Legendär" },
            new[] { "Commune", "Rare", "Épique", "Légendaire" })[(int)rarity];

        public static string ColorName(Coat coat) => L(
            new[] { "Roșu", "Albastru", "Verde", "Galben", "Mov", "Portocaliu", "Roz", "Bleumarin", "Alb" },
            new[] { "Red", "Blue", "Green", "Yellow", "Purple", "Orange", "Pink", "Navy", "White" },
            new[] { "Rojo", "Azul", "Verde", "Amarillo", "Morado", "Naranja", "Rosa", "Azul marino", "Blanco" },
            new[] { "Vermelho", "Azul", "Verde", "Amarelo", "Roxo", "Laranja", "Rosa", "Azul-marinho", "Branco" },
            new[] { "Rot", "Blau", "Grün", "Gelb", "Lila", "Orange", "Rosa", "Dunkelblau", "Weiß" },
            new[] { "Rouge", "Bleu", "Vert", "Jaune", "Violet", "Orange", "Rose", "Bleu marine", "Blanc" })[(int)coat];

        /// <summary>The color as it reads with "balls": "bilele roșii", "the red balls", "allen roten Kugeln".</summary>
        public static string Balls(Coat coat) => L(
            new[] { "roșii", "albastre", "verzi", "galbene", "mov", "portocalii", "roz", "bleumarin", "albe" },
            new[] { "red", "blue", "green", "yellow", "purple", "orange", "pink", "navy", "white" },
            new[] { "rojas", "azules", "verdes", "amarillas", "moradas", "naranjas", "rosas", "azul marino", "blancas" },
            new[] { "vermelhas", "azuis", "verdes", "amarelas", "roxas", "laranja", "rosa", "azul-marinho", "brancas" },
            new[] { "roten", "blauen", "grünen", "gelben", "lila", "orangen", "rosa", "dunkelblauen", "weißen" },
            new[] { "rouges", "bleues", "vertes", "jaunes", "violettes", "orange", "roses", "bleu marine", "blanches" })[(int)coat];

        /// <summary>A booster's name, as on its button's label.</summary>
        public static string BoosterName(Booster booster) => L(
            new[] { "La coș", "Magnet", "Amestecă" },
            new[] { "To baskets", "Magnet", "Shuffle" },
            new[] { "A la cesta", "Imán", "Mezclar" },
            new[] { "Para a cesta", "Ímã", "Misturar" },
            new[] { "In den Korb", "Magnet", "Mischen" },
            new[] { "Au panier", "Aimant", "Mélanger" })[(int)booster];
    }
}
