using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TapCrateTests
    {
        private GameSession session;

        [SetUp]
        public void SetUp() => session = new GameSession(TestLevels.Level12(), BeltLayout.Default);

        [Test]
        public void Tap_OpensFrontCrateAndDropsCatsUnderTheNeck()
        {
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.Belt.Count, Is.EqualTo(BeltLayout.Default.EntrySlots.Count));
            Assert.That(session.PendingCount, Is.EqualTo(Crate.CatCount - BeltLayout.Default.EntrySlots.Count));
            Assert.That(session.FrontCrate(0).Coat, Is.EqualTo(Coat.Purple));
        }

        [Test]
        public void Tap_SleepyCrateIsRefused()
        {
            Assert.That(session.TapCrate(2), Is.EqualTo(TapResult.Sleeping));
            Assert.That(session.PendingCount, Is.Zero);
        }

        [Test]
        public void Tap_WakesSleepyNeighbor()
        {
            session.TapCrate(1);

            Assert.That(session.FrontCrate(2).Sleepy, Is.False);
            Assert.That(session.DrainEvents().Any(e => e.Type == GameEventType.CrateWoke && e.Column == 2), Is.True);
            Assert.That(session.TapCrate(2), Is.EqualTo(TapResult.Opened));
        }

        [Test]
        public void Tap_RevealsHiddenCrateThatReachesTheFront()
        {
            Assert.That(session.CrateColumn(1)[1].Hidden, Is.True);

            session.TapCrate(1);

            Assert.That(session.FrontCrate(1).Hidden, Is.False);
            Assert.That(session.FrontCrate(1).Coat, Is.EqualTo(Coat.Yellow));
        }

        [Test]
        public void Tap_EmptyColumn()
        {
            for (var i = 0; i < 3; i++) session.TapCrate(4);

            Assert.That(session.TapCrate(4), Is.EqualTo(TapResult.Empty));
        }
    }
}
