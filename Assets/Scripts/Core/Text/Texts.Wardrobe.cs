namespace CatConveyor.Core
{
    /// <summary>The wardrobe (<see cref="Wardrobe"/>): its screen and the accessories' names.</summary>
    public static partial class Texts
    {
        public static string WardrobeTitle => L("Garderoba", "Wardrobe", "Vestidor", "Guarda-roupa", "Kleiderschrank", "Garde-robe");
        public static string WardrobeSubtitle => L("Pe toate bilele sau pe o culoare", "On all the balls, or on one color",
            "En todas las bolas o en un color", "Em todas as bolas ou em uma cor", "Auf allen Kugeln oder auf einer Farbe",
            "Sur toutes les boules ou sur une couleur");
        /// <summary>The wardrobe's choice of every ball color at once, beside the five colors.</summary>
        public static string AllColors => L("Toate", "All", "Todas", "Todas", "Alle", "Toutes");
        /// <summary>The collection's button to the wardrobe.</summary>
        public static string AccessoriesButton => L("Accesorii", "Accessories", "Accesorios", "Acessórios", "Accessoires", "Accessoires");
        public static string Wear => L("Poartă", "Wear", "Poner", "Usar", "Anziehen", "Porter");
        public static string Worn => L("Purtat", "Worn", "Puesto", "Usando", "Getragen", "Porté");

        /// <summary>What the cats of one ball color wear now, or every cat's when <paramref name="coat"/> is null.</summary>
        public static string AccessoryOn(Accessory accessory, Coat? coat)
        {
            if (!(coat is Coat c)) return AccessoryOn(accessory);
            var b = Balls(c);
            return accessory == Accessory.None
                ? L($"Pisicile de pe bilele {b} nu mai poartă nimic", $"The cats on the {b} balls wear nothing now",
                    $"Los gatos de las bolas {b} ya no llevan nada", $"Os gatos das bolas {b} não usam mais nada",
                    $"Die Katzen auf den {b} Kugeln tragen jetzt nichts", $"Les chats des boules {b} ne portent plus rien")
                : L($"Pisicile de pe bilele {b} poartă acum: ", $"The cats on the {b} balls now wear: ",
                    $"Los gatos de las bolas {b} llevan ahora: ", $"Os gatos das bolas {b} agora usam: ",
                    $"Die Katzen auf den {b} Kugeln tragen jetzt: ", $"Les chats des boules {b} portent maintenant\u00a0: ") + AccessoryName(accessory);
        }

        public static string AccessoryOn(Accessory accessory) => accessory == Accessory.None
            ? L("Pisicile nu mai poartă nimic", "Your cats wear nothing now", "Tus gatos ya no llevan nada", "Seus gatos não usam mais nada",
                "Deine Katzen tragen jetzt nichts", "Tes chats ne portent plus rien")
            : L("Pisicile poartă acum: ", "Your cats now wear: ", "Tus gatos llevan ahora: ", "Seus gatos agora usam: ",
                "Deine Katzen tragen jetzt: ", "Tes chats portent maintenant\u00a0: ") + AccessoryName(accessory);

        public static string AccessoryShort(int missing) => L($"Îți mai trebuie {Coins(missing)}", $"You need {Number(missing)} more coins",
            $"Te faltan {Coins(missing)}", $"Faltam {Coins(missing)}", $"Dir fehlen {Coins(missing)}", $"Il te manque {Coins(missing)}");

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
                case Accessory.MapleLeaf: return L("Frunză de arțar", "Maple leaf", "Hoja de arce", "Folha de bordo", "Ahornblatt",
                    "Feuille d'érable");
                case Accessory.WitchHat: return L("Pălărie de vrăjitoare", "Witch hat", "Sombrero de bruja", "Chapéu de bruxa", "Hexenhut",
                    "Chapeau de sorcière");
                case Accessory.Bell: return L("Clopoțel", "Bell", "Cascabel", "Sininho", "Glöckchen", "Grelot");
                case Accessory.Headphones: return L("Căști", "Headphones", "Auriculares", "Fones de ouvido", "Kopfhörer", "Casque audio");
                case Accessory.Halo: return L("Aureolă", "Halo", "Aureola", "Auréola", "Heiligenschein", "Auréole");
                case Accessory.Laurel: return L("Cunună de lauri", "Laurel wreath", "Corona de laurel", "Coroa de louros", "Lorbeerkranz",
                    "Couronne de lauriers");
                default: return L("Nimic", "Nothing", "Nada", "Nada", "Nichts", "Rien");
            }
        }
    }
}
