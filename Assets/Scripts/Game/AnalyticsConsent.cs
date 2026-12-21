using System;
using System.Collections.Generic;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>
    /// The game's analytics: every event goes to <see cref="LocalAnalytics"/>, and to the remote
    /// service only with the player's consent, asked once on first launch (<see cref="ConsentCard"/>)
    /// and changed in Settings. Tuning values the remote service sends are saved for the next launch.
    /// </summary>
    public sealed class AnalyticsConsent : IAnalytics
    {
        private readonly ConsentGate gate;
        private readonly Profile profile;

        public AnalyticsConsent(Profile profile)
        {
            this.profile = profile;
            var remote = Remote?.Invoke();
            gate = new ConsentGate(new LocalAnalytics(), remote);
            if (remote is IRemoteTuning tuning) tuning.Received += Keep;
            Refresh();
        }

        /// <summary>Set before the first scene by the assembly of an installed analytics SDK; null without one.</summary>
        public static Func<IRemoteAnalytics> Remote { get; set; }

        public void Log(AnalyticsEvent e) => gate.Log(e);

        /// <summary>Applies the profile's consent; call after Settings changed it.</summary>
        public void Refresh() => gate.SetConsent(profile.AnalyticsConsent == true);

        /// <summary>The card that asks for consent, once; null when the player already answered.</summary>
        public MetaScreen Ask() => profile.AnalyticsConsent == null ? new ConsentCard(Answer) : null;

        private void Keep(IReadOnlyDictionary<string, string> values)
        {
            profile.Tuning = Tuning.Parse(values);
            profile.Save();
        }

        private void Answer(bool consent)
        {
            profile.AnalyticsConsent = consent;
            profile.Save();
            Refresh();
        }
    }
}
