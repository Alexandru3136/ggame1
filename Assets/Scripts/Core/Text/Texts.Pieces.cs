namespace CatConveyor.Core
{
    /// <summary>The tutorial cards of the pieces of the board: arrows, wooden crates, sacks and gates.</summary>
    public static partial class Texts
    {
        // A piece's card title, or null for any other card.
        private static string PieceTitle(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.ArrowCrate: return L("Cutie cu săgeată", "Arrow crate", "Caja con flecha", "Caixa com seta", "Pfeilkiste", "Caisse à flèche");
                case Tutorial.WoodenCrate: return L("Ladă de lemn", "Wooden crate", "Caja de madera", "Caixote de madeira", "Holzkiste", "Caisse en bois");
                case Tutorial.SurpriseSack: return L("Sac surpriză", "Surprise sack", "Saco sorpresa", "Saco surpresa", "Überraschungssack", "Sac surprise");
                case Tutorial.DoubleGate: return L("Poarta x2", "x2 gate", "Puerta x2", "Portão x2", "x2-Tor", "Portail x2");
                default: return null;
            }
        }

        private static string PieceBody(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.ArrowCrate:
                    return L("Cutia cu săgeată se deschide abia după ce a plecat cutia spre care arată.",
                        "An arrow crate opens only once the crate it points at is gone.",
                        "La caja con flecha solo se abre cuando ya no está la caja a la que apunta.",
                        "A caixa com seta só abre quando a caixa para onde ela aponta já saiu.",
                        "Eine Pfeilkiste geht erst auf, wenn die Kiste weg ist, auf die sie zeigt.",
                        "Une caisse à flèche ne s'ouvre qu'une fois partie la caisse qu'elle montre.");
                case Tutorial.WoodenCrate:
                    return L("Deschide trei cutii lângă lada de lemn ca s-o spargi. Sub ea sunt patru cutii.",
                        "Open three crates beside the wooden crate to break it. Four crates lie under it.",
                        "Abre tres cajas junto a la de madera para romperla. Debajo hay cuatro cajas.",
                        "Abra três caixas ao lado do caixote de madeira para quebrá-lo. Há quatro caixas embaixo.",
                        "Öffne drei Kisten neben der Holzkiste, um sie zu zerbrechen. Darunter liegen vier Kisten.",
                        "Ouvre trois caisses à côté de la caisse en bois pour la casser. Il y en a quatre dessous.");
                case Tutorial.SurpriseSack:
                    return L("Nu vezi ce culoare e în sac până nu îl deschizi. Lasă loc pe bandă înainte.",
                        "You don't see the color in a sack until you open it. Leave room on the belt first.",
                        "No ves el color de un saco hasta que lo abres. Deja antes sitio en la cinta.",
                        "Você só vê a cor do saco quando o abre. Deixe espaço na esteira antes.",
                        "Welche Farbe im Sack ist, siehst du erst beim Öffnen. Lass vorher Platz auf dem Band.",
                        "Tu ne vois la couleur d'un sac qu'en l'ouvrant. Garde d'abord de la place sur le tapis.");
                case Tutorial.DoubleGate:
                    return L("Pisicile din cutiile din spatele porții trec prin ea și se dublează: 18 în loc de 9.",
                        "Cats from the crates behind the gate pass through it and double: 18 instead of 9.",
                        "Los gatos de las cajas detrás de la puerta pasan por ella y se duplican: 18 en vez de 9.",
                        "Os gatos das caixas atrás do portão passam por ele e dobram: 18 em vez de 9.",
                        "Katzen aus den Kisten hinter dem Tor laufen hindurch und verdoppeln sich: 18 statt 9.",
                        "Les chats des caisses derrière le portail le traversent et doublent : 18 au lieu de 9.");
                default: return null;
            }
        }
    }
}
