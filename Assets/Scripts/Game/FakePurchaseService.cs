using System;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>
    /// A simulated store for test builds, shown by <see cref="PurchaseCard"/>: the player confirms
    /// or cancels, and nothing is charged. Prices are fixed here, in lei; a real store gives each
    /// player theirs. See <see cref="Billing"/> for when it is used.
    /// </summary>
    public sealed class FakePurchaseService : IPurchaseService
    {
        private Action<PurchaseOutcome> done;

        /// <summary>The product being bought, while the card shows.</summary>
        public Product Pending { get; private set; }

        public bool Ready => true;

        public bool Showing => done != null;

        public bool CanRestore => false;

        public event Action<Product> Paid;

        // Nothing bought here is ever taken back.
        public event Action<Product> Revoked { add { } remove { } }

        // Nothing is charged, so nothing is sold.
        public event Action<Sale> Sold { add { } remove { } }

        public void Restore(Action<bool> finished) => finished(false);

        public void Reconnect()
        {
        }

        public string Price(Product product)
        {
            switch (product)
            {
                case Product.CoinsSmall: return "9,99 lei";
                case Product.CoinsMedium: return "24,99 lei";
                case Product.CoinsLarge: return "49,99 lei";
                case Product.NoAds: return "24,99 lei";
                case Product.Starter: return "9,99 lei";
                default: throw new ArgumentOutOfRangeException(nameof(product));
            }
        }

        public void Buy(Product product, Action<PurchaseOutcome> finished)
        {
            if (Showing)
            {
                finished(PurchaseOutcome.Failed);
                return;
            }
            Pending = product;
            done = finished;
        }

        /// <summary>Closes the card: <paramref name="paid"/> true buys the product, false cancels.</summary>
        public void Answer(bool paid)
        {
            var callback = done;
            done = null;
            if (callback == null) return;
            if (paid) Paid?.Invoke(Pending);
            callback(paid ? PurchaseOutcome.Paid : PurchaseOutcome.Cancelled);
        }
    }
}
