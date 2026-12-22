namespace CatConveyor.Core
{
    /// <summary>The cat road (<see cref="Chapters"/>): its screen, its places and its messages.</summary>
    public static partial class Texts
    {
        public static string RoadTitle => L("Drumul pisicilor", "Cat road", "El camino de los gatos", "O caminho dos gatos",
            "Der Katzenweg", "La route des chats");
        public static string RoadSubtitle => L("Fiecare capitol are un premiu la capăt", "Every chapter has a prize at its end",
            "Cada capítulo tiene un premio al final", "Cada capítulo tem um prêmio no final", "Jedes Kapitel hat am Ende einen Preis",
            "Chaque chapitre a un prix au bout");

        /// <summary>A chapter's title, from 1: "Capitolul 3: Podul casei".</summary>
        public static string Chapter(int chapter) => L($"Capitolul {chapter + 1}: ", $"Chapter {chapter + 1}: ", $"Capítulo {chapter + 1}: ",
            $"Capítulo {chapter + 1}: ", $"Kapitel {chapter + 1}: ", $"Chapitre {chapter + 1}\u00a0: ") + Place(chapter);

        public static string ChapterLevels(int first, int last) => L($"Nivelurile {first}–{last}", $"Levels {first}–{last}",
            $"Niveles {first}–{last}", $"Níveis {first}–{last}", $"Level {first}–{last}", $"Niveaux {first}–{last}");

        public static string ChapterPrize => L("Premiul capitolului", "Chapter prize", "Premio del capítulo", "Prêmio do capítulo",
            "Kapitelpreis", "Prix du chapitre");

        /// <summary>A done chapter's prize row: "Premiul: Bucătăria".</summary>
        public static string ChapterPrizeOf(int chapter) => ChapterPrize + " · " + Place(chapter);
        /// <summary>A capsule in a chapter's prize.</summary>
        public static string ACapsule => L("o capsulă", "a capsule", "una cápsula", "uma cápsula", "eine Kapsel", "une capsule");
        /// <summary>On the capsule machine's free button while capsules won on the road wait.</summary>
        public static string RoadCapsules(int n) => L($"cadou de pe drum · {n}", $"road gift · {n}", $"regalo del camino · {n}",
            $"presente da estrada · {n}", $"Geschenk vom Weg · {n}", $"cadeau de la route · {n}");

        public static string ChapterNext(int chapter) => L("Urmează: ", "Next: ", "Siguiente: ", "A seguir: ", "Als Nächstes: ",
            "Ensuite\u00a0: ") + Place(chapter);

        public static string ChaptersDone(int done) => L($"Capitole terminate: {done}", $"Chapters done: {done}", $"Capítulos terminados: {done}",
            $"Capítulos concluídos: {done}", $"Geschaffte Kapitel: {done}", $"Chapitres terminés\u00a0: {done}");

        /// <summary>The toast as a won level ends its chapter.</summary>
        public static string ChapterDone(int chapter) => L("Capitol terminat: ", "Chapter done: ", "¡Capítulo terminado: ",
            "Capítulo concluído: ", "Kapitel geschafft: ", "Chapitre terminé\u00a0: ") + Place(chapter) + L("! Premiul te așteaptă pe drum.",
            "! Your prize waits on the road.", "! Tu premio te espera en el camino.", "! Seu prêmio espera no caminho.",
            "! Dein Preis wartet auf dem Weg.", "\u00a0! Ton prix t'attend sur la route.");

        /// <summary>
        /// The place a chapter (from 0) passes through: twelve in turn, then again with a round number ("Grădina 2"); no articles, so a name reads after a colon.
        /// </summary>
        public static string Place(int chapter)
        {
            var round = chapter / Places.Length;
            var names = Places[chapter % Places.Length];
            var name = L(names[0], names[1], names[2], names[3], names[4], names[5]);
            return round == 0 ? name : $"{name} {round + 1}";
        }

        private static readonly string[][] Places =
        {
            new[] { "Bucătăria", "Kitchen", "Cocina", "Cozinha", "Küche", "Cuisine" },
            new[] { "Grădina", "Garden", "Jardín", "Jardim", "Garten", "Jardin" },
            new[] { "Podul casei", "Attic", "Desván", "Sótão", "Dachboden", "Grenier" },
            new[] { "Piața", "Market", "Mercado", "Feira", "Markt", "Marché" },
            new[] { "Biblioteca", "Library", "Biblioteca", "Biblioteca", "Bibliothek", "Bibliothèque" },
            new[] { "Portul", "Harbor", "Puerto", "Porto", "Hafen", "Port" },
            new[] { "Gara", "Station", "Estación", "Estação", "Bahnhof", "Gare" },
            new[] { "Plaja", "Beach", "Playa", "Praia", "Strand", "Plage" },
            new[] { "Pădurea", "Forest", "Bosque", "Floresta", "Wald", "Forêt" },
            new[] { "Muntele", "Mountain", "Montaña", "Montanha", "Berg", "Montagne" },
            new[] { "Orașul", "City", "Ciudad", "Cidade", "Stadt", "Ville" },
            new[] { "Luna", "Moon", "Luna", "Lua", "Mond", "Lune" },
        };
    }
}
