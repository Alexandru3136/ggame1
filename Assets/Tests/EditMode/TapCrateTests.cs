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
        public void Tap_FunnelFullRefusesUntilItsCatsFit()
        {
            session.AutoSpawn = false; // As with the funnel physics: cats wait until the presentation spawns them.
            session.FunnelRoom = 2 * Crate.CatCount;
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Opened));
            Assert.That(session.PendingCount, Is.EqualTo(session.FunnelRoom));

            var front = session.FrontCrate(3);
            Assert.That(session.TapCrate(3), Is.EqualTo(TapResult.FunnelFull));
            Assert.That(session.FrontCrate(3), Is.SameAs(front));
            Assert.That(session.PendingCount, Is.EqualTo(session.FunnelRoom));

            Assert.That(SpawnOne(), Is.True);
            Assert.That(session.TapCrate(3), Is.EqualTo(TapResult.FunnelFull), "one free place is not a whole crate");
            for (var spawned = 1; spawned < Crate.CatCount; session.Tick())
                if (SpawnOne()) spawned++;
            Assert.That(session.TapCrate(3), Is.EqualTo(TapResult.Opened));
        }

        // Moves the oldest waiting cat onto a free pocket under the neck, if there is one.
        private bool SpawnOne()
        {
            var cat = session.Waiting[0];
            return BeltLayout.Default.EntrySlots.Any(slot => session.SpawnWaiting(cat.Id, slot));
        }

        [Test]
        public void Tap_EmptyColumn()
        {
            for (var i = 0; i < 3; i++)
            {
                // Lets the funnel empty enough for the next crate.
                for (var t = 0; t < 50 && session.PendingCount + Crate.CatCount > GameSession.FunnelCapacity; t++) session.Tick();
                Assert.That(session.TapCrate(4), Is.EqualTo(TapResult.Opened));
            }

            Assert.That(session.TapCrate(4), Is.EqualTo(TapResult.Empty));
        }
    }
}
