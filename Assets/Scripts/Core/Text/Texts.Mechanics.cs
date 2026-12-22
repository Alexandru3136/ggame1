namespace CatConveyor.Core
{
    /// <summary>The tutorial cards of the mechanics after the fuse crate.</summary>
    public static partial class Texts
    {
        // A later mechanic's card title, or null for one Texts.Cards tells.
        private static string LaterTitle(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.ChameleonCrate: return L("Cutie cameleon", "Chameleon crate", "Caja camaleón", "Caixa camaleão", "Chamäleon-Kiste",
                    "Caisse caméléon");
                default: return null;
            }
        }

        // A later mechanic's card text, or null for one Texts.Cards tells.
        private static string LaterBody(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.ChameleonCrate:
                    return L("La fiecare cutie deschisă, cutiile cameleon își dau culoarea mai departe. Bulina din colț arată culoarea pe care o ia cutia data viitoare.",
                        "Each time a crate opens, the chameleon crates pass their colors along. The dot in the corner shows the color this crate takes next.",
                        "Cada vez que se abre una caja, las cajas camaleón se pasan los colores. El punto de la esquina muestra el color que tomará después.",
                        "Cada vez que uma caixa abre, as caixas camaleão passam as cores adiante. O ponto no canto mostra a cor que esta caixa terá depois.",
                        "Jedes Mal, wenn eine Kiste aufgeht, geben die Chamäleon-Kisten ihre Farben weiter. Der Punkt in der Ecke zeigt die Farbe, die diese Kiste als Nächstes bekommt.",
                        "Chaque fois qu'une caisse s'ouvre, les caisses caméléon se passent leurs couleurs. Le point dans le coin montre la couleur que cette caisse prendra ensuite.");
                default: return null;
            }
        }
    }
}
