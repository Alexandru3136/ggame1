namespace CatConveyor.Core
{
    /// <summary>The daily missions (<see cref="Missions"/>) and their screen.</summary>
    public static partial class Texts
    {
        public static string MissionsTitle => L("Misiuni", "Missions", "Misiones", "Missões", "Missionen", "Missions");
        public static string MissionsSubtitle => L("Misiuni noi în fiecare zi", "New missions every day", "Misiones nuevas cada día",
            "Missões novas todo dia", "Jeden Tag neue Missionen", "De nouvelles missions chaque jour");
        public static string MissionsLocked => L($"Misiunile se deschid la nivelul {Missions.FirstLevel}.", $"Missions open at level {Missions.FirstLevel}.",
            $"Las misiones se abren en el nivel {Missions.FirstLevel}.", $"As missões abrem no nível {Missions.FirstLevel}.",
            $"Missionen gibt es ab Level {Missions.FirstLevel}.", $"Les missions s'ouvrent au niveau {Missions.FirstLevel}.");
        public static string Claim => L("Ia", "Claim", "Tomar", "Pegar", "Nehmen", "Prendre");
        public static string Claimed => L("Luat", "Claimed", "Tomado", "Pego", "Genommen", "Pris");
        public static string MissionsChest => L("Cufărul zilei", "Daily chest", "Cofre del día", "Baú do dia", "Tagestruhe", "Coffre du jour");
        public static string MissionsChestWhat => L("Termină toate cele 3 misiuni", "Finish all 3 missions", "Completa las 3 misiones",
            "Complete as 3 missões", "Schaffe alle 3 Missionen", "Termine les 3 missions");
        public static string PawWeekTitle => L("Săptămâna lăbuțelor", "Paw week", "Semana de patitas", "Semana das patinhas",
            "Pfotenwoche", "Semaine des pattes");
        public static string PawPrize(int n, int of) => L($"Premiul {n} din {of}", $"Prize {n} of {of}", $"Premio {n} de {of}",
            $"Prêmio {n} de {of}", $"Preis {n} von {of}", $"Prix {n} sur {of}");
        /// <summary>What gives paws and how long the week still runs.</summary>
        public static string PawWeekWhat(int daysLeft)
        {
            var days = Count(daysLeft, L("zi", "day", "día", "dia", "Tag", "jour"), L("zile", "days", "días", "dias", "Tage", "jours"));
            return L($"Câștigă niveluri pentru lăbuțe (cele grele dau mai multe) · încă {days}",
                $"Win levels for paws (hard ones give more) · {days} left", $"Gana niveles para conseguir patitas (los difíciles dan más) · quedan {days}",
                $"Vença níveis para ganhar patinhas (os difíceis dão mais) · faltam {days}", $"Gewinne Level für Pfoten (schwere geben mehr) · noch {days}",
                $"Gagne des niveaux pour des pattes (les difficiles en donnent plus) · encore {days}");
        }
        public static string PawPrizeReady => L("Premiu de lăbuțe gata! Ia-l din Misiuni", "Paw prize ready! Take it in Missions",
            "¡Premio de patitas listo! Tómalo en Misiones", "Prêmio de patinhas pronto! Pegue em Missões",
            "Pfotenpreis bereit! Hol ihn dir in Missionen", "Prix des pattes prêt\u00a0! Prends-le dans Missions");

        /// <summary>A mission as its row and toast say it: "Umple 6 coșuri roșii".</summary>
        public static string Mission(Mission mission) => Mission(mission.Kind, mission.Target, mission.Color);

        public static string Mission(MissionKind kind, int target, Coat color = Coat.Red)
        {
            switch (kind)
            {
                case MissionKind.FillColor:
                    var shade = BasketColor(color);
                    return L($"Umple {Number(target)} coșuri {shade}", $"Fill {Number(target)} {shade} baskets", $"Llena {Number(target)} cestas {shade}",
                        $"Encha {Number(target)} cestas {shade}", $"Fülle {Number(target)} {shade} Körbe", $"Remplis {Number(target)} paniers {shade}");
                case MissionKind.DressedCats:
                    return L("Pune ", "Drop ", "Mete ", "Coloque ", "Bringe ", "Mets ") + Count(target,
                        L("pisică", "cat", "gato", "gato", "Katze", "chat"), L("pisici", "cats", "gatos", "gatos", "Katzen", "chats")) +
                        L(" cu accesorii în coșuri", " wearing accessories into baskets", " con accesorios en las cestas", " com acessórios nas cestas",
                            " mit Accessoires in die Körbe", " avec accessoires dans les paniers");
                case MissionKind.SpecialCrates:
                    return L("Deschide ", "Open ", "Abre ", "Abra ", "Öffne ", "Ouvre ") + Count(target,
                        L("cutie specială", "special crate", "caja especial", "caixa especial", "besondere Kiste", "caisse spéciale"),
                        L("cutii speciale", "special crates", "cajas especiales", "caixas especiais", "besondere Kisten", "caisses spéciales"));
                case MissionKind.WinUnaided:
                    return L("Câștigă ", "Win ", "Gana ", "Vença ", "Gewinne ", "Gagne ") + (target == 1
                        ? L("un nivel", "a level", "un nivel", "um nível", "ein Level", "un niveau")
                        : Count(target, L("nivel", "level", "nivel", "nível", "Level", "niveau"), L("niveluri", "levels", "niveles", "níveis", "Level", "niveaux"))) +
                        L(" fără boostere sau Continuă", " without boosters or Continue", " sin boosters ni Continuar", " sem boosters nem Continuar",
                            " ohne Booster oder Weiter", " sans boosters ni Continuer");
                case MissionKind.WinLevels:
                    return L("Câștigă ", "Win ", "Gana ", "Vença ", "Gewinne ", "Gagne ") + Count(target,
                        L("nivel", "level", "nivel", "nível", "Level", "niveau"), L("niveluri", "levels", "niveles", "níveis", "Level", "niveaux"));
                case MissionKind.FillBaskets:
                    return L("Umple ", "Fill ", "Llena ", "Encha ", "Fülle ", "Remplis ") + Count(target,
                        L("coș", "basket", "cesta", "cesta", "Korb", "panier"), L("coșuri", "baskets", "cestas", "cestas", "Körbe", "paniers"));
                case MissionKind.Combo:
                    return L($"Fă un combo x{target}", $"Make a x{target} combo", $"Haz un combo x{target}", $"Faça um combo x{target}",
                        $"Schaffe eine Combo x{target}", $"Fais un combo x{target}");
                case MissionKind.UseBoosters:
                    return L("Folosește ", "Use ", "Usa ", "Use ", "Nutze ", "Utilise ") + (target == 1
                        ? L("un booster", "a booster", "un booster", "um booster", "einen Booster", "un booster")
                        : Count(target, "booster", L("boostere", "boosters", "boosters", "boosters", "Booster", "boosters")));
                case MissionKind.OpenCapsules:
                    return L("Deschide ", "Open ", "Abre ", "Abra ", "Öffne ", "Ouvre ") + (target == 1
                        ? L("o capsulă", "a capsule", "una cápsula", "uma cápsula", "eine Kapsel", "une capsule")
                        : Count(target, L("capsulă", "capsule", "cápsula", "cápsula", "Kapsel", "capsule"),
                            L("capsule", "capsules", "cápsulas", "cápsulas", "Kapseln", "capsules")));
                default:
                    return L("Câștigă ", "Win ", "Gana ", "Vença ", "Gewinne ", "Gagne ") + (target == 1
                        ? L("un nivel greu", "a hard level", "un nivel difícil", "um nível difícil", "ein schweres Level", "un niveau difficile")
                        : Count(target, L("nivel greu", "hard level", "nivel difícil", "nível difícil", "schweres Level", "niveau difficile"),
                            L("niveluri grele", "hard levels", "niveles difíciles", "níveis difíceis", "schwere Level", "niveaux difficiles")));
            }
        }

        // A color as it reads with baskets, many of them: "coșuri roșii", "rote Körbe", "paniers bleus".
        private static string BasketColor(Coat coat) => L(
            new[] { "roșii", "albastre", "verzi", "galbene", "mov", "portocalii", "roz", "bleumarin", "albe" },
            new[] { "red", "blue", "green", "yellow", "purple", "orange", "pink", "navy", "white" },
            new[] { "rojas", "azules", "verdes", "amarillas", "moradas", "naranjas", "rosas", "azul marino", "blancas" },
            new[] { "vermelhas", "azuis", "verdes", "amarelas", "roxas", "laranja", "rosa", "azul-marinho", "brancas" },
            new[] { "rote", "blaue", "grüne", "gelbe", "lila", "orange", "rosa", "dunkelblaue", "weiße" },
            new[] { "rouges", "bleus", "verts", "jaunes", "violets", "orange", "roses", "bleu marine", "blancs" })[(int)coat];
    }
}
