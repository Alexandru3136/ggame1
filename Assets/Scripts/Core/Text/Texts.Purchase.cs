namespace CatConveyor.Core
{
    /// <summary>The simulated ad and purchase cards, and how a real purchase ended.</summary>
    public static partial class Texts
    {
        public static string SimulatedAd => L("Reclamă simulată", "Simulated ad", "Anuncio simulado", "Anúncio simulado", "Simulierte Werbung", "Pub simulée");
        public static string RewardedAd => L("cu recompensă", "rewarded", "con recompensa", "com recompensa", "mit Belohnung", "avec récompense");
        public static string InterstitialAd => L("între niveluri", "between levels", "entre niveles", "entre níveis", "zwischen Levels", "entre les niveaux");
        public static string AdDone => L("Gata!", "Done!", "¡Listo!", "Pronto!", "Fertig!", "Terminé !");
        public static string CloseNoReward => L("Închide (fără recompensă)", "Close (no reward)",
            "Cerrar (sin recompensa)", "Fechar (sem recompensa)", "Schließen (ohne Belohnung)", "Fermer (sans récompense)");
        public static string CloseWithReward => L("Închide și primește recompensa", "Close and get the reward",
            "Cerrar y recibir la recompensa", "Fechar e receber a recompensa", "Schließen und Belohnung holen", "Fermer et recevoir la récompense");
        public static string Close => L("Închide", "Close", "Cerrar", "Fechar", "Schließen", "Fermer");
        public static string SimulatedBanner => L("Banner (simulat)", "Banner (simulated)",
            "Banner (simulado)", "Banner (simulado)", "Banner (simuliert)", "Bannière (simulée)");

        public static string SimulatedPurchase => L("Cumpărare simulată", "Simulated purchase",
            "Compra simulada", "Compra simulada", "Simulierter Kauf", "Achat simulé");
        public static string SimulatedPurchaseText => L(
            "Nu se plătește nimic: plățile reale vin cu Google Play și App Store.",
            "Nothing is charged: real payments come with Google Play and the App Store.",
            "No se cobra nada: los pagos reales llegan con Google Play y App Store.",
            "Nada é cobrado: os pagamentos reais vêm com o Google Play e a App Store.",
            "Es wird nichts berechnet: Echte Zahlungen kommen mit Google Play und dem App Store.",
            "Rien n'est facturé : les vrais paiements arrivent avec Google Play et l'App Store.");
        public static string Cancel => L("Anulează", "Cancel", "Cancelar", "Cancelar", "Abbrechen", "Annuler");
        public static string Pay(string price) => L($"Plătește {price}", $"Pay {price}", $"Pagar {price}", $"Pagar {price}", $"{price} bezahlen", $"Payer {price}");

        public static string PurchaseCancelled => L(
            "Cumpărarea a fost anulată. Nu ți s-a luat nimic.", "The purchase was cancelled. You were not charged.",
            "La compra se canceló. No se te cobró nada.", "A compra foi cancelada. Nada foi cobrado.",
            "Der Kauf wurde abgebrochen. Dir wurde nichts berechnet.", "L'achat a été annulé. Rien ne t'a été facturé.");
        public static string PurchasePending => L(
            "Plata așteaptă o aprobare. Primești produsul când se confirmă.",
            "The payment is waiting for approval. You get the product once it goes through.",
            "El pago espera una aprobación. Recibirás el producto cuando se confirme.",
            "O pagamento está aguardando aprovação. Você recebe o produto quando ele for confirmado.",
            "Die Zahlung wartet auf eine Freigabe. Du bekommst das Produkt, sobald sie bestätigt ist.",
            "Le paiement attend une validation. Tu recevras le produit dès qu'il sera confirmé.");
        public static string PurchaseFailed => L(
            "Cumpărarea n-a mers și nu ți s-a luat nimic. Încearcă din nou mai târziu.",
            "The purchase didn't go through and you were not charged. Try again later.",
            "La compra no salió bien y no se te cobró nada. Inténtalo de nuevo más tarde.",
            "A compra não deu certo e nada foi cobrado. Tente de novo mais tarde.",
            "Der Kauf hat nicht geklappt und dir wurde nichts berechnet. Versuch es später noch einmal.",
            "L'achat n'a pas abouti et rien ne t'a été facturé. Réessaie plus tard.");
    }
}
