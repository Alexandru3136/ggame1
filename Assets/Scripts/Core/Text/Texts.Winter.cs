namespace CatConveyor.Core
{
    public static partial class Texts
    {
        public static string WinterTitle => L("Festivalul de iarnă", "Winter festival", "Festival de invierno", "Festival de inverno",
            "Winterfest", "Fête d'hiver");

        /// <summary>What gives snowflakes and how long the festival still runs.</summary>
        public static string WinterWhat(int daysLeft)
        {
            var days = Count(daysLeft, L("zi", "day", "día", "dia", "Tag", "jour"), L("zile", "days", "días", "dias", "Tage", "jours"));
            return L($"Câștigă niveluri pentru fulgi de nea, iar fularul și căciula sunt doar aici · încă {days}",
                $"Win levels for snowflakes; the scarf and the woolly hat are only here · {days} left",
                $"Gana niveles para conseguir copos de nieve; la bufanda y el gorro solo están aquí · quedan {days}",
                $"Vença níveis para ganhar flocos de neve; o cachecol e o gorro só estão aqui · faltam {days}",
                $"Gewinne Level für Schneeflocken; Schal und Wollmütze gibt es nur hier · noch {days}",
                $"Gagne des niveaux pour des flocons de neige\u00a0; l'écharpe et le bonnet ne sont qu'ici · encore {days}");
        }

        public static string WinterPrizeReady => L("Premiu de iarnă gata! Ia-l din Misiuni", "Winter prize ready! Take it in Missions",
            "¡Premio de invierno listo! Tómalo en Misiones", "Prêmio de inverno pronto! Pegue em Missões",
            "Winterpreis bereit! Hol ihn dir in Missionen", "Prix d'hiver prêt\u00a0! Prends-le dans Missions");

        /// <summary>On a festival accessory's button in the wardrobe, before it is won.</summary>
        public static string WinterPrizeTag => L("Premiu de iarnă", "Winter prize", "Premio de invierno", "Prêmio de inverno",
            "Winterpreis", "Prix d'hiver");

        public static string WinterHow => L("Se câștigă la Festivalul de iarnă, din Misiuni", "Won in the winter festival, in Missions",
            "Se gana en el festival de invierno, en Misiones", "Ganha-se no festival de inverno, em Missões",
            "Zu gewinnen beim Winterfest, in Missionen", "À gagner à la fête d'hiver, dans Missions");
    }
}
