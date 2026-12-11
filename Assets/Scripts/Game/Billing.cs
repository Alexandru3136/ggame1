using System;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>
    /// Picks the store: the real billing, which the assembly of an installed billing package sets
    /// in <see cref="Real"/> before the first scene, and the simulated store in test builds
    /// (<see cref="TestBuild"/>) while the real one is not ready. A release build without a ready
    /// store shows the store as unavailable.
    /// </summary>
    public static class Billing
    {
        /// <summary>Set before the first scene by the billing assembly; null without one.</summary>
        public static Func<IPurchaseService> Real { get; set; }

        public static PurchaseSwitch Create(FakePurchaseService simulated) =>
            new PurchaseSwitch(Real?.Invoke(), TestBuild.On ? simulated : null);
    }
}
