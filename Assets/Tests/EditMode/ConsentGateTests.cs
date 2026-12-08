using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class ConsentGateTests
    {
        private sealed class FakeRemote : IRemoteAnalytics
        {
            public List<AnalyticsEvent> Sent { get; } = new List<AnalyticsEvent>();
            public List<bool> Switches { get; } = new List<bool>();
            public void Log(AnalyticsEvent e) => Sent.Add(e);
            public void SetEnabled(bool enabled) => Switches.Add(enabled);
        }

        [Test]
        public void NothingLeavesTheDeviceUntilThePlayerConsents()
        {
            var local = new MemoryAnalytics();
            var remote = new FakeRemote();
            var gate = new ConsentGate(local, remote);

            gate.Log(Analytics.LevelStart(1, LevelTier.Normal));
            Assert.That(remote.Sent, Is.Empty);
            Assert.That(remote.Switches, Is.Empty, "the remote service is not even started");

            gate.SetConsent(true);
            gate.Log(Analytics.LevelStart(2, LevelTier.Normal));
            gate.SetConsent(false);
            gate.Log(Analytics.LevelStart(3, LevelTier.Normal));

            Assert.That(local.Events.Select(e => e.Parameters["level"]), Is.EqualTo(new[] { "1", "2", "3" }), "the local log keeps everything");
            Assert.That(remote.Sent.Select(e => e.Parameters["level"]), Is.EqualTo(new[] { "2" }));
            Assert.That(remote.Switches, Is.EqualTo(new[] { true, false }));
        }

        [Test]
        public void RepeatedConsentDoesNotRestartTheService()
        {
            var remote = new FakeRemote();
            var gate = new ConsentGate(new MemoryAnalytics(), remote);
            gate.SetConsent(false);
            gate.SetConsent(true);
            gate.SetConsent(true);
            Assert.That(remote.Switches, Is.EqualTo(new[] { true }));
        }

        [Test]
        public void WithoutARemoteServiceOnlyTheLocalLogRuns()
        {
            var local = new MemoryAnalytics();
            var gate = new ConsentGate(local, null);
            gate.SetConsent(true);
            gate.Log(Analytics.AdShown("continue"));
            Assert.That(local.Events.Count, Is.EqualTo(1));
            Assert.That(gate.Consented, Is.True);
        }
    }
}
