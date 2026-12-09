using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    // SmallLayout: 12 slots, cats enter at slot 0 and drop at slot 6.
    public class LockedPocketTests
    {
        [Test]
        public void APocketTravelsWithTheBelt()
        {
            var belt = new Belt(12);
            Assert.That(belt.PocketAt(3), Is.EqualTo(3));
            for (var i = 0; i < 5; i++) belt.Rotate();
            Assert.That(belt.PocketAt(8), Is.EqualTo(3));
            Assert.That(belt.PocketAt(0), Is.EqualTo(7));
            for (var i = 0; i < 7; i++) belt.Rotate();
            Assert.That(belt.PocketAt(3), Is.EqualTo(3), "a full turn brings every pocket back");
        }

        [Test]
        public void ExactlyCapacityPocketsAreOpenAtAnyTurn()
        {
            var session = new GameSession(TestLevels.JamLevel(8), TestLevels.SmallLayout());
            for (var tick = 0; tick < 12; tick++)
            {
                Assert.That(Enumerable.Range(0, 12).Count(session.IsOpen), Is.EqualTo(8));
                session.Tick();
            }
        }

        [Test]
        public void NoCatEntersALockedPocket()
        {
            var session = new GameSession(TestLevels.JamLevel(8), TestLevels.SmallLayout());
            session.TapCrate(0); // Pocket 0 is under the neck: one cat enters.
            Assert.That(session.Belt.Count, Is.EqualTo(1));
            for (var tick = 1; tick <= 4; tick++)
            {
                session.Tick(); // Pockets 11, 10, 9 and 8 pass under the neck: all locked.
                Assert.That(session.IsOpen(0), Is.False);
                Assert.That(session.Belt.Count, Is.EqualTo(1));
            }
            session.Tick(); // Pocket 7 is open.
            Assert.That(session.Belt.Count, Is.EqualTo(2));
            for (var slot = 0; slot < 12; slot++)
                if (session.Belt[slot] != null) Assert.That(session.IsOpen(slot), Is.True);
        }

        [Test]
        public void AddSlotsUnlocksTheNextPockets()
        {
            var session = new GameSession(TestLevels.JamLevel(8), TestLevels.SmallLayout());
            session.TapCrate(0);
            session.Tick(); // Pocket 11 is under the neck.
            Assert.That(session.Free(0), Is.False);

            Assert.That(session.AddSlots(), Is.True);
            Assert.That(session.Capacity, Is.EqualTo(12));
            Assert.That(Enumerable.Range(0, 12).All(session.IsOpen), Is.True);
            Assert.That(session.Free(0), Is.True);
        }
    }
}
