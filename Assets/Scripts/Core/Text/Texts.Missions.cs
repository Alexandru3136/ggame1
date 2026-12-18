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
        public static string MissionDone(string mission) => L("Misiune gata: ", "Mission done: ", "Misión cumplida: ", "Missão cumprida: ",
            "Mission geschafft: ", "Mission réussie\u00a0: ") + mission;

        public static string Mission(MissionKind kind, int target)
        {
            switch (kind)
            {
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
    }
}
