namespace CatConveyor.Core
{
    /// <summary>The level's HUD: top bar, belt, booster row, end panel and floating words.</summary>
    public static partial class Texts
    {
        public static string Level(int level) => DailyLevel.Is(level) ? DailyLevelTitle : L($"Nivel {level}", $"Level {level}", $"Nivel {level}", $"Nível {level}", $"Level {level}", $"Niveau {level}");
        public static string PendingCoins(int coins) => L($"+{Number(coins)} la final", $"+{Number(coins)} at the end",
            $"+{Number(coins)} al final", $"+{Number(coins)} no final", $"+{Number(coins)} am Ende", $"+{Number(coins)} à la fin");
        public static string Tier(LevelTier tier) => tier == LevelTier.SuperHard
            ? L("Super greu", "Super hard", "Superdifícil", "Superdifícil", "Superschwer", "Super dur")
            : L("Greu", "Hard", "Difícil", "Difícil", "Schwer", "Difficile");
        public static string OnBelt(int load, int capacity) => L($"PE BANDĂ  {load} / {capacity}", $"ON BELT  {load} / {capacity}",
            $"EN LA CINTA  {load} / {capacity}", $"NA ESTEIRA  {load} / {capacity}", $"AUF DEM BAND  {load} / {capacity}", $"SUR LE TAPIS  {load} / {capacity}");

        public static string FreeBadge => L("GRATIS", "FREE", "GRATIS", "GRÁTIS", "GRATIS", "GRATUIT");
        public static string AdBadge => L("AD", "AD", "AD", "AD", "AD", "PUB");
        public static string CollectionButton => L("Colecție", "Collection", "Colección", "Coleção", "Sammlung", "Collection");
        public static string CapsulesButton => L("Capsule", "Capsules", "Cápsulas", "Cápsulas", "Kapseln", "Capsules");

        public static string LevelComplete(int level) => DailyLevel.Is(level) ? DailyLevelDone : L($"Nivel {level} complet!", $"Level {level} complete!",
            $"¡Nivel {level} completado!", $"Nível {level} concluído!", $"Level {level} geschafft!", $"Niveau {level} terminé !");
        public static string AllBasketsFull => L("Bravo! Toate coșurile sunt pline.", "Well done! Every basket is full.",
            "¡Bien hecho! Todas las cestas están llenas.", "Muito bem! Todas as cestas estão cheias.",
            "Super! Alle Körbe sind voll.", "Bravo ! Tous les paniers sont pleins.");
        public static string NextLevel(int level) => DailyLevel.Is(level) ? Continue : L($"Nivelul {level}", $"Level {level}", $"Nivel {level}", $"Nível {level}", $"Level {level}", $"Niveau {level}");
        public static string BeltStuck => L("Banda s-a blocat", "The belt is stuck",
            "La cinta se ha atascado", "A esteira travou", "Das Band steckt fest", "Le tapis est bloqué");
        public static string BeltStuckWhy => L("Pisicile s-au blocat și niciuna nu mai are coș liber.", "The cats are stuck and none has a free basket left.",
            "Los gatos se han atascado y ninguno tiene una cesta libre.", "Os gatos travaram e nenhum tem cesta livre.",
            "Die Katzen stecken fest und keine hat noch einen freien Korb.", "Les chats sont bloqués et aucun n'a de panier libre.");
        public static string FuseOut => L("Fitilul a ars", "The fuse burned down", "La mecha se consumió", "O pavio acabou",
            "Die Zündschnur ist abgebrannt", "La mèche est consumée");
        public static string FuseOutWhy => L("O cutie cu fitil n-a fost deschisă la timp.", "A fuse crate wasn't opened in time.",
            "Una caja con mecha no se abrió a tiempo.", "Uma caixa com pavio não foi aberta a tempo.",
            "Eine Kiste mit Zündschnur wurde nicht rechtzeitig geöffnet.", "Une caisse à mèche n'a pas été ouverte à temps.");
        public static string Continue => L("Continuă", "Continue", "Continuar", "Continuar", "Weiter", "Continuer");
        /// <summary>Under Continue when a fuse burned down: the coins buy a new fuse, not room on the belt.</summary>
        public static string RelightForCoins(int coins) => L($"Fitil nou · {Coins(coins)}", $"New fuse · {Coins(coins)}",
            $"Mecha nueva · {Coins(coins)}", $"Pavio novo · {Coins(coins)}", $"Neue Zündschnur · {Coins(coins)}", $"Nouvelle mèche · {Coins(coins)}");
        public static string ContinueForCoins(int coins) => L($"9 pisici în coș · {Coins(coins)}", $"9 cats to baskets · {Coins(coins)}",
            $"9 gatos a su cesta · {Coins(coins)}", $"9 gatos na cesta · {Coins(coins)}", $"9 Katzen in Körbe · {Coins(coins)}", $"9 chats au panier · {Coins(coins)}");
        public static string ContinueWithAd => L("Continuă cu o reclamă", "Continue with an ad",
            "Continuar con un anuncio", "Continuar com um anúncio", "Weiter mit Werbung", "Continuer avec une pub");
        public static string RetryLevel => L("Reîncearcă nivelul", "Retry level",
            "Reintentar nivel", "Tentar de novo", "Level wiederholen", "Rejouer le niveau");

        public static string Meow => L("Miau?", "Meow?", "¿Miau?", "Miau?", "Miau?", "Miaou ?");
        /// <summary>The puppy, getting off the belt.</summary>
        public static string Woof => L("Ham!", "Woof!", "¡Guau!", "Au au!", "Wuff!", "Ouaf !");
        public static string Combo(int combo) => $"Combo x{combo}!";
        public static string TapTheCrate => L("Atinge cutia", "Tap the crate", "Toca la caja", "Toque na caixa", "Tippe auf die Kiste", "Touche la caisse");

        public static string WinStreakGift(int wins, Booster gift) =>
            Count(wins, L("victorie", "win", "victoria", "vitória", "Sieg", "victoire"), L("victorii", "wins", "victorias", "vitórias", "Siege", "victoires")) + " " +
            L("la rând · booster cadou:", "in a row · free booster:", "seguidas · booster gratis:", "seguidas · booster grátis:",
                "in Folge · Booster geschenkt:", "d'affilée · booster offert :") + " " + BoosterName(gift);

        /// <summary>The one-line lesson under the arrow at a booster's button.</summary>
        public static string BoosterTip(Booster booster)
        {
            switch (booster)
            {
                case Booster.AddSlots:
                    return L("Banda e aproape plină: trimite 9 pisici direct în coșurile lor. Prima dată e gratis!",
                        "The belt is almost full: send 9 cats straight to their baskets. The first time is free!",
                        "La cinta está casi llena: envía 9 gatos directos a sus cestas. ¡La primera vez es gratis!",
                        "A esteira está quase cheia: mande 9 gatos direto para as cestas. A primeira vez é grátis!",
                        "Das Band ist fast voll: Schick 9 Katzen direkt in ihre Körbe. Das erste Mal ist gratis!",
                        "Le tapis est presque plein : envoie 9 chats droit dans leurs paniers. La première fois est gratuite !");
                case Booster.Magnet:
                    return L("Magnetul trage în coșuri pisicile de pe bandă. Prima dată e gratis!",
                        "The magnet pulls the cats on the belt into the baskets. The first time is free!",
                        "El imán lleva a las cestas los gatos de la cinta. ¡La primera vez es gratis!",
                        "O ímã puxa os gatos da esteira para as cestas. A primeira vez é grátis!",
                        "Der Magnet zieht die Katzen vom Band in die Körbe. Das erste Mal ist gratis!",
                        "L'aimant attire les chats du tapis dans les paniers. La première fois est gratuite !");
                default:
                    return L("Amestecă coșurile și aduce în față culorile de pe bandă. Prima dată e gratis!",
                        "Shuffle mixes the baskets and brings the belt's colors to the front. The first time is free!",
                        "Mezclar baraja las cestas y trae al frente los colores de la cinta. ¡La primera vez es gratis!",
                        "Misturar embaralha as cestas e traz para a frente as cores da esteira. A primeira vez é grátis!",
                        "Mischen ordnet die Körbe neu und holt die Farben vom Band nach vorn. Das erste Mal ist gratis!",
                        "Mélanger redistribue les paniers et amène devant les couleurs du tapis. La première fois est gratuite !");
            }
        }

        /// <summary>The one-line lesson under the arrow at a meta screen's button.</summary>
        public static string ScreenTip(Tutorial screen)
        {
            switch (screen)
            {
                case Tutorial.Collection:
                    return L("Ai o pisică nouă! O găsești în Colecție.", "You have a new cat! Find it in the Collection.",
                        "¡Tienes un gato nuevo! Lo encuentras en la Colección.", "Você tem um gato novo! Ele está na Coleção.",
                        "Du hast eine neue Katze! Du findest sie in der Sammlung.", "Tu as un nouveau chat ! Il est dans la Collection.");
                case Tutorial.Capsules:
                    return L("Ai destule gheme pentru o capsulă cu o pisică la întâmplare!", "You have enough yarn for a capsule with a random cat!",
                        "¡Tienes ovillos suficientes para una cápsula con un gato al azar!", "Você tem novelos suficientes para uma cápsula com um gato aleatório!",
                        "Du hast genug Wolle für eine Kapsel mit einer zufälligen Katze!", "Tu as assez de pelotes pour une capsule avec un chat au hasard !");
                case Tutorial.Missions:
                    return L("Misiunile zilnice s-au deschis! Fiecare dă monede.", "Daily missions are open! Each one pays coins.",
                        "¡Ya hay misiones diarias! Cada una da monedas.", "As missões diárias abriram! Cada uma dá moedas.",
                        "Tägliche Missionen sind da! Jede bringt Münzen.", "Les missions du jour sont ouvertes\u00a0! Chacune rapporte des pièces.");
                case Tutorial.Road:
                    return L("Ai terminat un capitol! Atinge nivelul pentru premiu.", "You finished a chapter! Tap the level for your prize.",
                        "¡Terminaste un capítulo! Toca el nivel para tu premio.", "Você terminou um capítulo! Toque no nível para o prêmio.",
                        "Kapitel geschafft! Tippe auf das Level für deinen Preis.", "Chapitre terminé\u00a0! Touche le niveau pour ton prix.");
                default:
                    return L("Îți lipsesc monede? Găsești mai multe în Magazin.", "Short of coins? Find more in the Store.",
                        "¿Te faltan monedas? Encuentra más en la Tienda.", "Faltam moedas? Encontre mais na Loja.",
                        "Zu wenig Münzen? Mehr gibt es im Shop.", "Pas assez de pièces ? Trouve-en plus dans la Boutique.");
            }
        }
    }
}
