namespace CatConveyor.Core
{
    /// <summary>The wardrobe (<see cref="Wardrobe"/>): its screen and the accessories' names.</summary>
    public static partial class Texts
    {
        public static string WardrobeTitle => L("Garderoba", "Wardrobe", "Vestidor", "Guarda-roupa", "Kleiderschrank", "Garde-robe");
        public static string WardrobeSubtitle => L("Toate pisicile poartă accesoriul ales", "Every cat wears the one you pick",
            "Todos los gatos llevan el que elijas", "Todos os gatos usam o que você escolher", "Alle Katzen tragen, was du wählst",
            "Tous les chats portent celui que tu choisis");
        /// <summary>The collection's button to the wardrobe.</summary>
        public static string AccessoriesButton => L("Accesorii", "Accessories", "Accesorios", "Acessórios", "Accessoires", "Accessoires");
        public static string Wear => L("Poartă", "Wear", "Poner", "Usar", "Anziehen", "Porter");
        public static string Worn => L("Purtat", "Worn", "Puesto", "Usando", "Getragen", "Porté");

        public static string AccessoryOn(Accessory accessory) => accessory == Accessory.None
            ? L("Pisicile nu mai poartă nimic", "Your cats wear nothing now", "Tus gatos ya no llevan nada", "Seus gatos não usam mais nada",
                "Deine Katzen tragen jetzt nichts", "Tes chats ne portent plus rien")
            : L("Pisicile poartă acum: ", "Your cats now wear: ", "Tus gatos llevan ahora: ", "Seus gatos agora usam: ",
                "Deine Katzen tragen jetzt: ", "Tes chats portent maintenant\u00a0: ") + AccessoryName(accessory);

        public static string AccessoryShort(int missing) => L($"Îți mai trebuie {missing} monede", $"You need {missing} more coins",
            $"Te faltan {missing} monedas", $"Faltam {missing} moedas", $"Dir fehlen {missing} Münzen", $"Il te manque {missing} pièces");

        public static string AccessoryName(Accessory accessory)
        {
            switch (accessory)
            {
                case Accessory.Bow: return L("Fundiță", "Bow", "Lazo", "Laço", "Schleife", "Nœud");
                case Accessory.Flower: return L("Floare", "Flower", "Flor", "Flor", "Blume", "Fleur");
                case Accessory.Glasses: return L("Ochelari", "Glasses", "Gafas", "Óculos", "Brille", "Lunettes");
                case Accessory.BowTie: return L("Papion", "Bow tie", "Pajarita", "Gravatinha", "Fliege", "Nœud papillon");
                case Accessory.PartyHat: return L("Coif de petrecere", "Party hat", "Gorro de fiesta", "Chapéu de festa", "Partyhut", "Chapeau de fête");
                case Accessory.Crown: return L("Coroană", "Crown", "Corona", "Coroa", "Krone", "Couronne");
                case Accessory.Scarf: return L("Fular", "Scarf", "Bufanda", "Cachecol", "Schal", "Écharpe");
                case Accessory.WoollyHat: return L("Căciulă", "Woolly hat", "Gorro de lana", "Gorro de lã", "Wollmütze", "Bonnet");
                case Accessory.FlowerCrown: return L("Coroniță de flori", "Flower crown", "Corona de flores", "Coroa de flores",
                    "Blumenkranz", "Couronne de fleurs");
                case Accessory.Butterfly: return L("Fluture", "Butterfly", "Mariposa", "Borboleta", "Schmetterling", "Papillon");
                case Accessory.Sunglasses: return L("Ochelari de soare", "Sunglasses", "Gafas de sol", "Óculos de sol", "Sonnenbrille",
                    "Lunettes de soleil");
                case Accessory.StrawHat: return L("Pălărie de paie", "Straw hat", "Sombrero de paja", "Chapéu de palha", "Strohhut",
                    "Chapeau de paille");
                default: return L("Nimic", "Nothing", "Nada", "Nada", "Nichts", "Rien");
            }
        }
    }
}
