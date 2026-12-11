using System;

namespace CatConveyor.Core
{
    /// <summary>How a purchase the player started ended.</summary>
    public enum PurchaseOutcome
    {
        /// <summary>Paid: the product came through <see cref="IPurchaseService.Paid"/>.</summary>
        Paid,
        /// <summary>The player closed the store's sheet.</summary>
        Cancelled,
        /// <summary>The store refused or failed, or was not there to ask.</summary>
        Failed,
        /// <summary>The payment waits (a parent's approval, a slow method); the product comes when it clears.</summary>
        Pending,
    }

    /// <summary>What the player is told about a purchase, and how long to wait before asking the store again.</summary>
    public static class PurchaseText
    {
        /// <summary>A toast for the outcome; null when paid, since the delivery has its own.</summary>
        public static string Of(PurchaseOutcome outcome)
        {
            switch (outcome)
            {
                case PurchaseOutcome.Paid: return null;
                case PurchaseOutcome.Cancelled: return "Cumpărarea a fost anulată. Nu ți s-a luat nimic.";
                case PurchaseOutcome.Pending: return "Plata așteaptă o aprobare. Primești produsul când se confirmă.";
                case PurchaseOutcome.Failed: return "Cumpărarea n-a mers și nu ți s-a luat nimic. Încearcă din nou mai târziu.";
                default: throw new ArgumentOutOfRangeException(nameof(outcome));
            }
        }

        /// <summary>Seconds before the next try at a store that did not answer: 2, 4, 8 … up to a minute.</summary>
        public static int RetrySeconds(int failedTries) => Math.Min(60, 2 << Math.Min(Math.Max(0, failedTries), 5));
    }
}
