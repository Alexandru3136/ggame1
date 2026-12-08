namespace CatConveyor.Core
{
    /// <summary>An analytics service that sends data off the device, so it runs only with the player's consent.</summary>
    public interface IRemoteAnalytics : IAnalytics
    {
        /// <summary>Starts sending (the first time, this starts the service) or stops it, automatic session events included.</summary>
        void SetEnabled(bool enabled);
    }

    /// <summary>
    /// Every event goes to the local log; it reaches the remote service only while the player
    /// consents. Without a remote service (the SDK is not installed) only the local log runs.
    /// </summary>
    public sealed class ConsentGate : IAnalytics
    {
        private readonly IAnalytics local;
        private readonly IRemoteAnalytics remote;
        private bool consented;

        public ConsentGate(IAnalytics local, IRemoteAnalytics remote)
        {
            this.local = local;
            this.remote = remote;
        }

        public bool Consented => consented;

        public void SetConsent(bool value)
        {
            if (value == consented) return;
            consented = value;
            remote?.SetEnabled(value);
        }

        public void Log(AnalyticsEvent e)
        {
            local.Log(e);
            if (consented) remote?.Log(e);
        }
    }
}
