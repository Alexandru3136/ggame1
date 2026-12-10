using System;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>
    /// Picks the store: the real billing, which the assembly of an installed billing package sets
    /// in <see cref="Real"/> before the first scene, and the simulated store in test builds (the
    /// Editor, and builds with the SIMULATED_STORE define, which CI builds have) while the real one
    /// is not ready. A release build without a ready store shows the store as unavailable.
    /// </summary>
    public static class Billing
    {
        /// <summary>Set before the first scene by the billing assembly; null without one.</summary>
        public static Func<IPurchaseService> Real { get; set; }

#if UNITY_EDITOR || SIMULATED_STORE
        public const bool Simulated = true;
#else
        public const bool Simulated = false;
#endif

        public static PurchaseSwitch Create(FakePurchaseService simulated) =>
            new PurchaseSwitch(Real?.Invoke(), Simulated ? simulated : null);
    }
}
