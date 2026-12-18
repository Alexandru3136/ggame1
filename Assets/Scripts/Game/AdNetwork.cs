using System;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>
    /// Picks the ads: the SDK's, which the ad assembly sets in <see cref="Real"/> before the first
    /// scene when the build has its keys, and the simulated ads in test builds (<see cref="TestBuild"/>)
    /// while the SDK has none loaded. A release build without the SDK shows no ads, and the offers
    /// that pay with one are greyed out.
    /// </summary>
    public static class AdNetwork
    {
        /// <summary>Set before the first scene by the ad SDK's assembly; null without one. It gets the saved
        /// "do not sell" choice (null for none), which the SDK must have before it starts.</summary>
        public static Func<bool?, IAdService> Real { get; set; }

        public static AdSwitch Create(FakeAdService simulated, bool? doNotSell) =>
            new AdSwitch(Real?.Invoke(doNotSell), TestBuild.On ? simulated : null);
    }
}
