using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class SpawnWaitingTests
    {
        private static GameSession Manual()
        {
            var session = new GameSession(TestLevels.Level12(), BeltLayout.Default) { AutoSpawn = false };
            session.TapCrate(0);
            session.TapCrate(4);
            return session;
        }

        [Test]
        public void TapQueuesCatsWithIdsWithoutSpawning()
        {
            var session = Manual();
            Assert.That(session.Belt.Count, Is.Zero);
            Assert.That(session.Waiting.Count, Is.EqualTo(2 * Crate.CatCount));
            Assert.That(session.Waiting.Select(c => c.Id).Distinct().Count(), Is.EqualTo(2 * Crate.CatCount));
            Assert.That(session.Waiting.Last().Coat, Is.EqualTo(Coat.Green), "the second crate's cats queue behind the first's");
        }

        [Test]
        public void SpawnsTheChosenCatNotTheOldest()
        {
            var session = Manual();
            session.DrainEvents();
            var chosen = session.Waiting.Last();

            Assert.That(session.SpawnWaiting(chosen.Id, BeltLayout.Default.EntrySlots[1]), Is.True);

            Assert.That(session.Belt[BeltLayout.Default.EntrySlots[1]], Is.SameAs(chosen));
            Assert.That(session.Waiting, Has.No.Member(chosen));
            Assert.That(session.Waiting.Count, Is.EqualTo(2 * Crate.CatCount - 1));
            var spawned = session.DrainEvents().Single();
            Assert.That(spawned.Type, Is.EqualTo(GameEventType.CatSpawned));
            Assert.That(spawned.Cat, Is.SameAs(chosen));
        }

        [Test]
        public void RejectsInvalidRequestsWithoutChangingAnything()
        {
            var session = Manual();
            var entry = BeltLayout.Default.EntrySlots[0];
            var first = session.Waiting[0].Id;

            Assert.That(session.SpawnWaiting(first, 10), Is.False, "slot not under the neck");
            Assert.That(session.SpawnWaiting(-1, entry), Is.False, "cat not waiting");
            Assert.That(session.SpawnWaiting(first, entry), Is.True);
            Assert.That(session.SpawnWaiting(first, BeltLayout.Default.EntrySlots[1]), Is.False, "cat already on the belt");
            Assert.That(session.SpawnWaiting(session.Waiting[0].Id, entry), Is.False, "slot taken");
            Assert.That(session.Belt.Count, Is.EqualTo(1));
        }

        [Test]
        public void RejectsSpawnAtCapacity()
        {
            var session = new GameSession(TestLevels.JamLevel(1), TestLevels.SmallLayout()) { AutoSpawn = false };
            session.TapCrate(0);
            Assert.That(session.SpawnWaiting(session.Waiting[0].Id, 0), Is.True);
            session.Tick();
            Assert.That(session.SpawnWaiting(session.Waiting[0].Id, 0), Is.False);
        }

        [Test]
        public void ManualModeNeverSpawnsOnTick()
        {
            var session = Manual();
            for (var i = 0; i < 5; i++) session.Tick();
            Assert.That(session.Belt.Count, Is.Zero);
            Assert.That(session.Waiting.Count, Is.EqualTo(2 * Crate.CatCount));
        }

        [Test]
        public void AutoSpawnKeepsOldestFirstOrder()
        {
            var session = new GameSession(TestLevels.Level12(), BeltLayout.Default);
            session.TapCrate(0);
            var ids = BeltLayout.Default.EntrySlots.Select(s => session.Belt[s].Id).ToArray();
            Assert.That(ids, Is.EqualTo(new[] { 0, 1, 2 }));
            Assert.That(session.Waiting[0].Id, Is.EqualTo(3));
        }
    }
}
