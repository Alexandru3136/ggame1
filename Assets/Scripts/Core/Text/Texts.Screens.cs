namespace CatConveyor.Core
{
    /// <summary>The meta screens: Capsules and Collection.</summary>
    public static partial class Texts
    {
        public static string CapsulesSubtitle(int yarn) => L(
            $"O pisică la întâmplare din fiecare capsulă · ai {Yarn(yarn)}", $"A random cat in every capsule · you have {Yarn(yarn)}",
            $"Un gato al azar en cada cápsula · tienes {Yarn(yarn)}", $"Um gato aleatório em cada cápsula · você tem {Yarn(yarn)}",
            $"Eine zufällige Katze in jeder Kapsel · du hast {Yarn(yarn)}", $"Un chat au hasard dans chaque capsule · tu as {Yarn(yarn)}");
        /// <summary>A number of yarn balls, which open capsules: "1 ghem", "3 gheme"; "1 yarn ball".</summary>
        public static string Yarn(int n) => Count(n,
            L("ghem", "yarn ball", "ovillo", "novelo", "Wollknäuel", "pelote"),
            L("gheme", "yarn balls", "ovillos", "novelos", "Wollknäuel", "pelotes"));
        /// <summary>On the won card: the yarn the level gave.</summary>
        public static string YarnWon(int n) => L($"+{Yarn(n)} pentru capsule", $"+{Yarn(n)} for capsules", $"+{Yarn(n)} para cápsulas",
            $"+{Yarn(n)} para cápsulas", $"+{Yarn(n)} für Kapseln", $"+{Yarn(n)} pour les capsules");
        public static string OpenCapsule => L("deschide", "open", "abrir", "abrir", "öffnen", "ouvrir");
        public static string Free => L("Gratis", "Free", "Gratis", "Grátis", "Gratis", "Gratuit");
        public static string OneFreeADay => L("cu reclamă · 1 pe zi", "with an ad · 1 a day",
            "con un anuncio · 1 al día", "com um anúncio · 1 por dia", "mit Werbung · 1 pro Tag", "avec une pub · 1 par jour");
        public static string BackTomorrow => L("revine mâine", "back tomorrow", "vuelve mañana", "volta amanhã", "morgen wieder", "de retour demain");
        public static string BackToTheMachine => L("Înapoi la aparat", "Back to the machine",
            "Volver a la máquina", "Voltar à máquina", "Zurück zum Automaten", "Retour à la machine");
        public static string NewCat => L("Pisică nouă în colecție!", "A new cat in your collection!",
            "¡Un gato nuevo en tu colección!", "Um gato novo na sua coleção!", "Eine neue Katze in deiner Sammlung!", "Un nouveau chat dans ta collection !");
        public static string AlreadyOwned(int coins) => L($"O ai deja: +{Coins(coins)}", $"You have it already: +{Coins(coins)}",
            $"Ya lo tienes: +{Coins(coins)}", $"Você já tem: +{Coins(coins)}", $"Hast du schon: +{Coins(coins)}", $"Tu l'as déjà : +{Coins(coins)}");

        public static string MyCollection => L("Colecția mea", "My collection", "Mi colección", "Minha coleção", "Meine Sammlung", "Ma collection");
        public static string CollectionSubtitle(int owned, int all) => L(
            $"{owned} din {all} pisici · orice pisică pe orice culoare", $"{owned} of {all} cats · any cat on any color",
            $"{owned} de {all} gatos · cualquier gato en cualquier color", $"{owned} de {all} gatos · qualquer gato em qualquer cor",
            $"{owned} von {all} Katzen · jede Katze auf jeder Farbe", $"{owned} chats sur {all} · n'importe quel chat sur n'importe quelle couleur");
        /// <summary>Where a cat not owned yet comes from, beside its price in the collection.</summary>
        public static string CatForSale(Rarity rarity) => L(
            $"{RarityName(rarity)} · în capsule sau cu monede", $"{RarityName(rarity)} · in capsules or for coins",
            $"{RarityName(rarity)} · en cápsulas o con monedas", $"{RarityName(rarity)} · em cápsulas ou com moedas",
            $"{RarityName(rarity)} · in Kapseln oder für Münzen", $"{RarityName(rarity)} · en capsule ou contre des pièces");
        public static string CatJoined(string breedId) => L(
            $"{BreedName(breedId)} e în colecția ta", $"{BreedName(breedId)} joined your collection",
            $"{BreedName(breedId)} ya está en tu colección", $"{BreedName(breedId)} entrou na sua coleção",
            $"{BreedName(breedId)} ist jetzt in deiner Sammlung", $"{BreedName(breedId)} rejoint ta collection");
        public static string NowOnBalls(string breedId, Coat coat) => L(
            $"{BreedName(breedId)} apare acum pe toate bilele {Balls(coat)}.", $"{BreedName(breedId)} now shows on all the {Balls(coat)} balls.",
            $"{BreedName(breedId)} ahora aparece en todas las bolas {Balls(coat)}.", $"{BreedName(breedId)} agora aparece em todas as bolas {Balls(coat)}.",
            $"{BreedName(breedId)} erscheint jetzt auf allen {Balls(coat)} Kugeln.", $"{BreedName(breedId)} apparaît maintenant sur toutes les boules {Balls(coat)}.");
        public static string WhichBalls => L("Pe ce bile o pui?", "Which balls do you put it on?",
            "¿En qué bolas lo pones?", "Em quais bolas você coloca?", "Auf welche Kugeln kommt sie?", "Sur quelles boules le mets-tu ?");
    }
}
