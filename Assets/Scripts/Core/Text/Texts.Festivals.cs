namespace CatConveyor.Core
{
    public static partial class Texts
    {
        public static string FestTitle(Fest fest)
        {
            switch (fest)
            {
                case Fest.Spring: return L("Festivalul de primăvară", "Spring festival", "Festival de primavera", "Festival de primavera",
                    "Frühlingsfest", "Fête du printemps");
                case Fest.Summer: return L("Festivalul de vară", "Summer festival", "Festival de verano", "Festival de verão",
                    "Sommerfest", "Fête de l'été");
                case Fest.Autumn: return L("Festivalul de toamnă", "Autumn festival", "Festival de otoño", "Festival de outono",
                    "Herbstfest", "Fête d'automne");
                default: return L("Festivalul de iarnă", "Winter festival", "Festival de invierno", "Festival de inverno",
                    "Winterfest", "Fête d'hiver");
            }
        }

        /// <summary>What gives the festival's points, its two accessories, and how long it still runs.</summary>
        public static string FestWhat(Fest fest, int daysLeft)
        {
            var days = Count(daysLeft, L("zi", "day", "día", "dia", "Tag", "jour"), L("zile", "days", "días", "dias", "Tage", "jours"));
            switch (fest)
            {
                case Fest.Spring:
                    return L($"Câștigă niveluri pentru flori; coronița și fluturele sunt doar aici · încă {days}",
                        $"Win levels for flowers; the flower crown and the butterfly are only here · {days} left",
                        $"Gana niveles para conseguir flores; la corona de flores y la mariposa solo están aquí · quedan {days}",
                        $"Vença níveis para ganhar flores; a coroa de flores e a borboleta só estão aqui · faltam {days}",
                        $"Gewinne Level für Blumen; Blumenkranz und Schmetterling gibt es nur hier · noch {days}",
                        $"Gagne des niveaux pour des fleurs\u00a0; la couronne de fleurs et le papillon ne sont qu'ici · encore {days}");
                case Fest.Summer:
                    return L($"Câștigă niveluri pentru scoici; ochelarii de soare și pălăria de paie sunt doar aici · încă {days}",
                        $"Win levels for seashells; the sunglasses and the straw hat are only here · {days} left",
                        $"Gana niveles para conseguir conchas; las gafas de sol y el sombrero de paja solo están aquí · quedan {days}",
                        $"Vença níveis para ganhar conchas; os óculos de sol e o chapéu de palha só estão aqui · faltam {days}",
                        $"Gewinne Level für Muscheln; Sonnenbrille und Strohhut gibt es nur hier · noch {days}",
                        $"Gagne des niveaux pour des coquillages\u00a0; les lunettes de soleil et le chapeau de paille ne sont qu'ici · encore {days}");
                case Fest.Autumn:
                    return L($"Câștigă niveluri pentru frunze; frunza de arțar și pălăria de vrăjitoare sunt doar aici · încă {days}",
                        $"Win levels for leaves; the maple leaf and the witch hat are only here · {days} left",
                        $"Gana niveles para conseguir hojas; la hoja de arce y el sombrero de bruja solo están aquí · quedan {days}",
                        $"Vença níveis para ganhar folhas; a folha de bordo e o chapéu de bruxa só estão aqui · faltam {days}",
                        $"Gewinne Level für Blätter; Ahornblatt und Hexenhut gibt es nur hier · noch {days}",
                        $"Gagne des niveaux pour des feuilles\u00a0; la feuille d'érable et le chapeau de sorcière ne sont qu'ici · encore {days}");
                default:
                    return L($"Câștigă niveluri pentru fulgi de nea; fularul și căciula sunt doar aici · încă {days}",
                        $"Win levels for snowflakes; the scarf and the woolly hat are only here · {days} left",
                        $"Gana niveles para conseguir copos de nieve; la bufanda y el gorro solo están aquí · quedan {days}",
                        $"Vença níveis para ganhar flocos de neve; o cachecol e o gorro só estão aqui · faltam {days}",
                        $"Gewinne Level für Schneeflocken; Schal und Wollmütze gibt es nur hier · noch {days}",
                        $"Gagne des niveaux pour des flocons de neige\u00a0; l'écharpe et le bonnet ne sont qu'ici · encore {days}");
            }
        }

        /// <summary>On a festival accessory's button in the wardrobe, before it is won.</summary>
        public static string FestPrizeTag(Fest fest)
        {
            switch (fest)
            {
                case Fest.Spring: return L("Premiu de primăvară", "Spring prize", "Premio de primavera", "Prêmio de primavera",
                    "Frühlingspreis", "Prix du printemps");
                case Fest.Summer: return L("Premiu de vară", "Summer prize", "Premio de verano", "Prêmio de verão", "Sommerpreis", "Prix d'été");
                case Fest.Autumn: return L("Premiu de toamnă", "Autumn prize", "Premio de otoño", "Prêmio de outono", "Herbstpreis",
                    "Prix d'automne");
                default: return L("Premiu de iarnă", "Winter prize", "Premio de invierno", "Prêmio de inverno", "Winterpreis", "Prix d'hiver");
            }
        }

        public static string FestPrizeReady(Fest fest)
        {
            var tag = FestPrizeTag(fest);
            return L(tag + " gata! Ia-l din Misiuni", tag + " ready! Take it in Missions", "¡" + tag + " listo! Tómalo en Misiones",
                tag + " pronto! Pegue em Missões", tag + " bereit! Hol ihn dir in Missionen", tag + " prêt\u00a0! Prends-le dans Missions");
        }

        /// <summary>Where a festival accessory not won yet is won.</summary>
        public static string FestHow(Fest fest)
        {
            var title = FestTitle(fest);
            var lower = char.ToLowerInvariant(title[0]) + title.Substring(1);
            return L("Se câștigă la " + title + ", din Misiuni", "Won in the " + lower + ", in Missions",
                "Se gana en el " + lower + ", en Misiones", "Ganha-se no " + lower + ", em Missões",
                "Zu gewinnen beim " + title + ", in Missionen", "À gagner à la " + lower + ", dans Missions");
        }
    }
}
