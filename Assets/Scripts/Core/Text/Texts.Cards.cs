namespace CatConveyor.Core
{
    /// <summary>The cards over the level: tutorials, pause, consent, simulated ads and purchases, toasts.</summary>
    public static partial class Texts
    {
        public static string GotIt => L("Am înțeles", "Got it");
        public static string AddSlotsButtonSays => L("Butonul ăsta adaugă locuri pe bandă.", "This button adds slots to the belt.");

        /// <summary>A tutorial card's title.</summary>
        public static string TutorialTitle(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.HiddenCrate: return L("Cutie ascunsă", "Hidden crate");
                case Tutorial.SleepyCrate: return L("Cutie adormită", "Sleepy crate");
                default: return L("Banda e plină!", "The belt is full!");
            }
        }

        /// <summary>A tutorial card's text.</summary>
        public static string TutorialBody(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.HiddenCrate:
                    return L("Nu știi ce pisici are până nu ajunge în față. Atunci îi apare culoarea.",
                        "You don't know which cats it holds until it reaches the front. Then its color shows.");
                case Tutorial.SleepyCrate:
                    return L("Nu se deschide încă. Se trezește când deschizi o cutie din coloana de lângă ea.",
                        "It doesn't open yet. It wakes up when you open a crate in the column next to it.");
                default:
                    return L("Dacă nicio pisică nu intră într-un coș cât banda face un tur întreg, pierzi nivelul. " +
                        "Eticheta benzii se înroșește, iar bara de sub ea arată cât timp mai ai.",
                        "If no cat drops into a basket while the belt goes round once, you lose the level. " +
                        "The belt's label turns red, and the bar under it shows how much time you have left.");
            }
        }

        public static string Paused => L("Pauză", "Paused");
        public static string PausedText => L("Nivelul te așteaptă exact unde l-ai lăsat.", "Your level is waiting right where you left it.");
        public static string QuitGame => L("Ieși din joc", "Quit the game");

        public static string Statistics => L("Statistici de joc", "Game statistics");
        public static string ConsentText => L(
            "Ne ajuți să facem jocul mai bun? Trimitem date despre cum joci (niveluri, boostere), " +
            "fără nume sau date de contact. Poți schimba oricând din Setări.",
            "Will you help us make the game better? We send data about how you play (levels, boosters), " +
            "with no name or contact details. You can change this anytime in Settings.");
        public static string ConsentYes => L("Da, sunt de acord", "Yes, I agree");
        public static string ConsentNo => L("Nu, mulțumesc", "No, thanks");
        public static string PrivacyPolicy => L("Politica de confidențialitate", "Privacy policy");

        public static string SimulatedAd => L("Reclamă simulată", "Simulated ad");
        public static string RewardedAd => L("cu recompensă", "rewarded");
        public static string InterstitialAd => L("între niveluri", "between levels");
        public static string AdDone => L("Gata!", "Done!");
        public static string CloseNoReward => L("Închide (fără recompensă)", "Close (no reward)");
        public static string CloseWithReward => L("Închide și primește recompensa", "Close and get the reward");
        public static string Close => L("Închide", "Close");
        public static string SimulatedBanner => L("Banner (simulat)", "Banner (simulated)");

        public static string SimulatedPurchase => L("Cumpărare simulată", "Simulated purchase");
        public static string SimulatedPurchaseText => L("Nu se plătește nimic: plățile reale vin cu Google Play și App Store.",
            "Nothing is charged: real payments come with Google Play and the App Store.");
        public static string Cancel => L("Anulează", "Cancel");
        public static string Pay(string price) => L($"Plătește {price}", $"Pay {price}");

        public static string PurchaseCancelled => L("Cumpărarea a fost anulată. Nu ți s-a luat nimic.", "The purchase was cancelled. You were not charged.");
        public static string PurchasePending => L("Plata așteaptă o aprobare. Primești produsul când se confirmă.",
            "The payment is waiting for approval. You get the product once it goes through.");
        public static string PurchaseFailed => L("Cumpărarea n-a mers și nu ți s-a luat nimic. Încearcă din nou mai târziu.",
            "The purchase didn't go through and you were not charged. Try again later.");

        public static string DailyGift => L("Cadou zilnic", "Daily gift");
        public static string DailyGiftText => L("Vino în fiecare zi și cadoul crește. O zi ratată o ia de la capăt.",
            "Come back every day and the gift grows. Miss a day and it starts again.");
        public static string Day(int day) => L($"Ziua {day}", $"Day {day}");
        public static string TakeGift => L("Ia cadoul", "Take the gift");

        public static string SaveFromBackup => L("Salvarea era stricată, așa că am refăcut-o din copia de rezervă.",
            "Your save was damaged, so we restored it from the backup.");
        public static string SaveLost => L("Salvarea nu s-a putut citi, așa că jocul începe de la capăt. Am păstrat-o deoparte; scrie-ne din Setări.",
            "Your save couldn't be read, so the game starts over. We kept it aside; write to us from Settings.");
    }
}
