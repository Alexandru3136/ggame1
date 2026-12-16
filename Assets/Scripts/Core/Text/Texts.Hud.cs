namespace CatConveyor.Core
{
    /// <summary>The level's HUD: top bar, belt, booster row, end panel, floating words and hints.</summary>
    public static partial class Texts
    {
        public static string Level(int level) => L($"Nivel {level}", $"Level {level}");
        public static string PendingCoins(int coins) => L($"+{Number(coins)} la final", $"+{Number(coins)} at the end");
        public static string Tier(LevelTier tier) => tier == LevelTier.SuperHard ? L("Super greu", "Super hard") : L("Greu", "Hard");
        public static string OnBelt(int load, int capacity) => L($"PE BANDĂ  {load} / {capacity}", $"ON BELT  {load} / {capacity}");

        public static string FreeBadge => L("GRATIS", "FREE");
        public static string AdBadge => L("AD", "AD");
        public static string CollectionButton => L("Colecție", "Collection");
        public static string CapsulesButton => L("Capsule", "Capsules");

        public static string LevelComplete(int level) => L($"Nivel {level} complet!", $"Level {level} complete!");
        public static string AllBasketsFull => L("Bravo! Toate coșurile sunt pline.", "Well done! Every basket is full.");
        public static string NextLevel(int level) => L($"Nivelul {level}", $"Level {level}");
        public static string BeltStuck => L("Banda s-a blocat", "The belt is stuck");
        public static string BeltStuckWhy => L("Pisicile s-au blocat și niciuna nu mai are coș liber.", "The cats are stuck and none has a free basket left.");
        public static string Continue => L("Continuă", "Continue");
        public static string ContinueWithAd => L("+4 locuri · reclamă", "+4 slots · ad");
        public static string RetryLevel => L("Reîncearcă nivelul", "Retry level");

        public static string Meow => L("Miau?", "Meow?");
        public static string Combo(int combo) => $"Combo x{combo}!";
        public static string TapTheCrate => L("Atinge cutia", "Tap the crate");

        public static string WinStreakGift(int wins, Booster gift) =>
            $"{Count(wins, "victorie", "victorii", "win", "wins")} {L("la rând · booster cadou", "in a row · free booster")}: {BoosterName(gift)}";

        /// <summary>The one-line lesson under the arrow at a booster's button.</summary>
        public static string BoosterTip(Booster booster)
        {
            switch (booster)
            {
                case Booster.AddSlots:
                    return L("Banda e aproape plină: adaugă locuri pe ea. Prima dată e gratis!",
                        "The belt is almost full: add slots to it. The first time is free!");
                case Booster.Magnet:
                    return L("Magnetul trage în coșuri pisicile de pe bandă. Prima dată e gratis!",
                        "The magnet pulls the cats on the belt into the baskets. The first time is free!");
                default:
                    return L("Amestecă coșurile și aduce în față culorile de pe bandă. Prima dată e gratis!",
                        "Shuffle mixes the baskets and brings the belt's colors to the front. The first time is free!");
            }
        }

        /// <summary>The one-line lesson under the arrow at a meta screen's button.</summary>
        public static string ScreenTip(Tutorial screen)
        {
            switch (screen)
            {
                case Tutorial.Collection: return L("Ai o pisică nouă! O găsești în Colecție.", "You have a new cat! Find it in the Collection.");
                case Tutorial.Capsules: return L("Ai destule monede pentru o capsulă cu o pisică la întâmplare!", "You have enough coins for a capsule with a random cat!");
                default: return L("Îți lipsesc monede? Găsești mai multe în Magazin.", "Short of coins? Find more in the Store.");
            }
        }
    }
}
