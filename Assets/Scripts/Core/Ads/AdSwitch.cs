using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// The ads the game shows: the SDK's while it has one loaded, else the simulated ones in test
    /// builds, else none, which greys out the offers that pay with an ad. The banner comes from the
    /// SDK when there is one, else from the simulated service.
    /// </summary>
    public sealed class AdSwitch : IAdService
    {
        private readonly IAdService real, simulated;

        /// <param name="real">The ad SDK, or null if none is set up in the build.</param>
        /// <param name="simulated">The simulated ads, or null outside test builds.</param>
        public AdSwitch(IAdService real, IAdService simulated)
        {
            this.real = real;
            this.simulated = simulated;
            if (real != null)
            {
                real.Shown += placement => Shown?.Invoke(placement);
                real.Paid += revenue => Paid?.Invoke(revenue);
            }
            if (simulated != null) simulated.Shown += placement => Shown?.Invoke(placement);
        }

        public event Action<AdPlacement> Shown;

        /// <summary>The SDK's revenue reports; simulated ads earn nothing.</summary>
        public event Action<AdRevenue> Paid;

        public bool RewardedReady => !Showing && (real?.RewardedReady == true || simulated?.RewardedReady == true);

        public bool InterstitialReady => !Showing && (real?.InterstitialReady == true || simulated?.InterstitialReady == true);

        public bool Showing => real?.Showing == true || simulated?.Showing == true;

        public void ShowRewarded(AdPlacement placement, Action<bool> done)
        {
            if (Showing) done(false);
            else if (real?.RewardedReady == true) real.ShowRewarded(placement, done);
            else if (simulated?.RewardedReady == true) simulated.ShowRewarded(placement, done);
            else done(false);
        }

        public void ShowInterstitial(Action done)
        {
            if (Showing) done();
            else if (real?.InterstitialReady == true) real.ShowInterstitial(done);
            else if (simulated?.InterstitialReady == true) simulated.ShowInterstitial(done);
            else done();
        }

        public void SetBanner(bool wanted)
        {
            real?.SetBanner(wanted);
            simulated?.SetBanner(wanted && real == null);
        }

        public float BannerHeight => Math.Max(real?.BannerHeight ?? 0, simulated?.BannerHeight ?? 0);

        public bool HasPrivacyChoices => real?.HasPrivacyChoices == true;

        /// <summary>The SDK's when there is one, else the simulated ads', so test builds show the row.</summary>
        public bool HasDoNotSell => real != null ? real.HasDoNotSell : simulated?.HasDoNotSell == true;

        public void SetDoNotSell(bool on)
        {
            real?.SetDoNotSell(on);
            simulated?.SetDoNotSell(on);
        }

        public void ShowPrivacyChoices(Action done)
        {
            if (HasPrivacyChoices) real.ShowPrivacyChoices(done);
            else done();
        }
    }
}
