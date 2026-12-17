namespace CatConveyor.Core
{
    /// <summary>The meta screens: Capsules, Collection and Settings.</summary>
    public static partial class Texts
    {
        public static string CapsulesSubtitle(int coins) =>
            L($"O pisică la întâmplare din fiecare capsulă · ai {Coins(coins)}", $"A random cat in every capsule · you have {Coins(coins)}");
        public static string OpenCapsule => L("deschide", "open");
        public static string Free => L("Gratis", "Free");
        public static string OneFreeADay => L("cu reclamă · 1 pe zi", "with an ad · 1 a day");
        public static string BackTomorrow => L("revine mâine", "back tomorrow");
        public static string BackToTheMachine => L("Înapoi la aparat", "Back to the machine");
        public static string NewCat => L("Pisică nouă în colecție!", "A new cat in your collection!");
        public static string AlreadyOwned(int coins) => L($"O ai deja: +{Coins(coins)}", $"You have it already: +{Coins(coins)}");

        public static string MyCollection => L("Colecția mea", "My collection");
        public static string CollectionSubtitle(int owned, int all) =>
            L($"{owned} din {all} pisici · orice pisică pe orice culoare", $"{owned} of {all} cats · any cat on any color");
        public static string FindInCapsules(Rarity rarity) => L($"{RarityName(rarity)}. O găsești în capsule.", $"{RarityName(rarity)}. Find it in capsules.");
        public static string NowOnBalls(string breedId, Coat coat) =>
            L($"{BreedName(breedId)} apare acum pe toate bilele {Balls(coat)}.", $"{BreedName(breedId)} now shows on all the {Balls(coat)} balls.");
        public static string WhichBalls => L("Pe ce bile o pui?", "Which balls do you put it on?");

        public static string Settings => L("Setări", "Settings");
        public static string SavedRightAway => L("Se salvează pe loc", "Saved right away");
        public static string Sound => L("Sunet", "Sound");
        public static string SoundEffects => L("Efectele sonore", "Sound effects");
        public static string Music => L("Muzică", "Music");
        public static string MusicWhat => L("Melodia de fundal", "The background tune");
        public static string Vibration => L("Vibrații", "Vibration");
        public static string ColorMarks => L("Simboluri pe culori", "Color symbols");
        public static string ColorMarksWhat => L("O formă pe fiecare culoare, pentru daltoniști", "A shape on each color, for color blindness");
        public static string VibrationWhen => L("La deschideri, combo și câștig", "On openings, combos and wins");
        public static string StatisticsWhat => L("Date despre niveluri, fără nume sau contact", "Level data, with no name or contact");
        public static string PrivacyPolicyWhat => L("Ce date folosește jocul și de ce", "What data the game uses and why");
        public static string Contact => L("Contact", "Contact");
        public static string LanguageRow => L("Limba", "Language");
        public static string CreditsRow => L("Credite și licențe", "Credits and licenses");
        public static string CreditsWhat => L("Fonturile și uneltele jocului", "The game's fonts and tools");
        public static string AdPrivacy => L("Confidențialitate reclame", "Ad privacy");
        public static string Version(string version, bool test) => L($"Versiunea {version}", $"Version {version}") + (test ? " (test)" : "");
        public static string Credits => L(
            "Cat Conveyor, făcut cu Unity.\n" +
            "Fonturi: Baloo 2 (The Baloo 2 Project Authors) și Nunito (The Nunito Project Authors), " +
            "sub SIL Open Font License 1.1.\n" +
            "Reclame prin AppLovin MAX.",
            "Cat Conveyor, made with Unity.\n" +
            "Fonts: Baloo 2 (The Baloo 2 Project Authors) and Nunito (The Nunito Project Authors), " +
            "under the SIL Open Font License 1.1.\n" +
            "Ads by AppLovin MAX.");
    }
}
