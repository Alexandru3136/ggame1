using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class BoosterTests
    {
        [Test]
        public void AddSlots_IsCappedBySlotCount()
        {
            var session = new GameSession(TestLevels.JamLevel(10), TestLevels.SmallLayout());

            Assert.That(session.AddSlots(), Is.True);
            Assert.That(session.Capacity, Is.EqualTo(12));
            Assert.That(session.AddSlots(), Is.False);
        }

        [Test]
        public void Magnet_PullsMatchingCatsFromAnySlot()
        {
            var level = LevelData.Parse(8, new[] { new[] { "R" } }, new[] { TestLevels.Fill("R") });
            var session = new GameSession(level, TestLevels.SmallLayout());
            session.TapCrate(0);
            for (var i = 0; i < 4; i++) session.Tick(); // One cat falls on the tap, one per tick after.
            Assert.That(session.Belt.Count, Is.EqualTo(5));

            Assert.That(session.Magnet(), Is.EqualTo(5));
            Assert.That(session.Belt.Count, Is.Zero);
            Assert.That(session.BasketColumn(0).Count, Is.EqualTo(2));
            Assert.That(session.ActiveBasket(0).Count, Is.EqualTo(5 - Basket.Size));
            TestLevels.TickUntil(session, () => session.Status != GameStatus.Playing);
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void Shuffle_BringsForwardBasketMatchingBeltCats()
        {
            var session = new GameSession(TestLevels.JamLevel(8), TestLevels.SmallLayout());
            session.TapCrate(0);

            Assert.That(session.Shuffle(), Is.True);
            Assert.That(session.ActiveBasket(0).Coat, Is.EqualTo(Coat.Red));
        }

        [Test]
        public void Shuffle_LeavesStartedBasketsAlone()
        {
            var level = LevelData.Parse(8, new[] { new[] { "R", "B" } }, new[] { TestLevels.Fill("B", "R") });
            var session = new GameSession(level, TestLevels.SmallLayout());
            session.TapCrate(0);
            for (var i = 0; i < 7; i++) session.Tick();
            Assert.That(session.ActiveBasket(0).Count, Is.GreaterThan(0));

            Assert.That(session.Shuffle(), Is.False);
            Assert.That(session.ActiveBasket(0).Coat, Is.EqualTo(Coat.Blue));
        }
    }
}
