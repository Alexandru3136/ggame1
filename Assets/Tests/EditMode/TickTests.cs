using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TickTests
    {
        [Test]
        public void Belt_RotateWrapsAround()
        {
            var session = new GameSession(TestLevels.JamLevel(8), TestLevels.SmallLayout());
            session.TapCrate(0);
            Assert.That(session.Belt[0], Is.Not.Null);

            for (var i = 0; i < session.Belt.SlotCount; i++) session.Belt.Rotate();

            Assert.That(session.Belt[0], Is.Not.Null);
            Assert.That(session.Belt.Count, Is.EqualTo(1));
        }

        [Test]
        public void Spawn_FallsAtOnceThenOneCatPerTickIntoFreeEntry()
        {
            var session = new GameSession(TestLevels.JamLevel(12), TestLevels.SmallLayout()); // Every pocket open.
            session.TapCrate(0);
            Assert.That(session.Belt.Count, Is.EqualTo(1));

            session.Tick();
            Assert.That(session.Belt.Count, Is.EqualTo(2));
            Assert.That(session.PendingCount, Is.EqualTo(Crate.CatCount - 2));
        }

        [Test]
        public void Spawn_FillsEveryFreeSlotUnderTheNeck()
        {
            var session = new GameSession(TestLevels.Level12(), BeltLayout.Default);
            session.TapCrate(0);
            Assert.That(session.Belt.Count, Is.EqualTo(3), "three slots under the neck fill on the tap");

            session.Tick();
            Assert.That(session.Belt.Count, Is.EqualTo(4), "then one new free slot passes under the neck per tick");
            foreach (var slot in BeltLayout.Default.EntrySlots) Assert.That(session.Belt[slot], Is.Not.Null);
        }

        [Test]
        public void Spawn_StopsAtCapacity()
        {
            var session = new GameSession(TestLevels.JamLevel(2), TestLevels.SmallLayout());
            session.TapCrate(0);

            for (var i = 0; i < 12; i++) session.Tick(); // A full turn: both open pockets pass the neck.

            Assert.That(session.Belt.Count, Is.EqualTo(2));
            Assert.That(session.PendingCount, Is.EqualTo(Crate.CatCount - 2));
        }

        [Test]
        public void MatchingCatsDropAndFullBasketClears()
        {
            var level = LevelData.Parse(8, new[] { new[] { "R" } }, new[] { TestLevels.Fill("R") });
            var session = new GameSession(level, TestLevels.SmallLayout());
            session.TapCrate(0);

            TestLevels.TickUntil(session, () => session.Status != GameStatus.Playing);

            var events = session.DrainEvents();
            Assert.That(events.Count(e => e.Type == GameEventType.CatDropped), Is.EqualTo(Crate.CatCount));
            Assert.That(events.Count(e => e.Type == GameEventType.BasketCleared), Is.EqualTo(Basket.PerCrate));
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void NonMatchingCatsStayOnBelt()
        {
            var session = new GameSession(TestLevels.JamLevel(8), TestLevels.SmallLayout());
            session.TapCrate(0);

            for (var i = 0; i < 12; i++) session.Tick();

            Assert.That(session.Belt.Count, Is.EqualTo(8));
            Assert.That(session.ActiveBasket(0).Count, Is.Zero);
        }

        [Test]
        public void JammedBeltLoses()
        {
            var session = new GameSession(TestLevels.JamLevel(3), TestLevels.SmallLayout());
            session.TapCrate(0);

            TestLevels.TickUntil(session, () => session.Status != GameStatus.Playing);

            Assert.That(session.Status, Is.EqualTo(GameStatus.Lost));
            Assert.That(session.DrainEvents().Last().Type, Is.EqualTo(GameEventType.Lost));
        }

        [Test]
        public void ContinueAfterLossCanStillWin()
        {
            var session = new GameSession(TestLevels.JamLevel(8), TestLevels.SmallLayout());
            session.TapCrate(0);
            TestLevels.TickUntil(session, () => session.Status != GameStatus.Playing);

            Assert.That(session.Continue(), Is.True);
            Assert.That(session.Belt.Count, Is.Zero, "the eight stuck cats went to their baskets");
            session.TapCrate(0);
            TestLevels.TickUntil(session, () => session.Status != GameStatus.Playing);

            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void QuickConsecutiveClearsBuildCombo()
        {
            var level = LevelData.Parse(8, new[] { new[] { "R", "R" } }, new[] { TestLevels.Fill("R", "R") });
            var session = new GameSession(level, TestLevels.SmallLayout());
            session.TapCrate(0);
            session.TapCrate(0);

            TestLevels.TickUntil(session, () => session.Status != GameStatus.Playing);

            var combos = session.DrainEvents().Where(e => e.Type == GameEventType.BasketCleared).Select(e => e.Combo).ToArray();
            Assert.That(combos, Is.EqualTo(new[] { 1, 2, 3, 4, 5, 6 }));
        }
    }
}
