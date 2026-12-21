using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// The store the game talks to: the real one while it is ready, else the simulated one in test
    /// builds, else none, which makes the store screen say it is unavailable. Purchases paid on
    /// either come out of <see cref="Paid"/>; only the real store's are <see cref="Sold"/>.
    /// </summary>
    public sealed class PurchaseSwitch : IPurchaseService
    {
        private readonly IPurchaseService real, simulated;

        /// <param name="real">The store's billing, or null if no billing package is in the build.</param>
        /// <param name="simulated">The simulated store, or null outside test builds.</param>
        public PurchaseSwitch(IPurchaseService real, IPurchaseService simulated)
        {
            this.real = real;
            this.simulated = simulated;
            if (real != null) real.Paid += product => Paid?.Invoke(product);
            if (real != null) real.Revoked += product => Revoked?.Invoke(product);
            if (real != null) real.Sold += sale => Sold?.Invoke(sale);
            if (simulated != null) simulated.Paid += product => Paid?.Invoke(product);
        }

        public event Action<Product> Paid;

        /// <summary>Only the real store takes money; the simulated one gives products away.</summary>
        public event Action<Sale> Sold;

        /// <summary>Only the real store takes products back; the simulated one never does.</summary>
        public event Action<Product> Revoked;

        private IPurchaseService Active => real != null && real.Ready ? real : simulated;

        public bool Ready => Active?.Ready == true;

        public string Price(Product product) => Ready ? Active.Price(product) : null;

        public bool Showing => real?.Showing == true || simulated?.Showing == true;

        public void Buy(Product product, Action<PurchaseOutcome> done)
        {
            if (Ready && !Showing) Active.Buy(product, done);
            else done(PurchaseOutcome.Failed);
        }

        public void Reconnect() => real?.Reconnect();

        public bool CanRestore => real != null && real.Ready && real.CanRestore;

        public void Restore(Action<bool> done)
        {
            if (CanRestore) real.Restore(done);
            else done(false);
        }
    }
}
