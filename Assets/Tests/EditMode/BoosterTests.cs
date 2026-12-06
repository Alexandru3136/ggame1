using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class BoosterTests
    {
        [Test]
        public void AddSlots_IsCappedBySlotCount()
        {
            var session = new GameSession(TestLevels.JamLevel(6), TestLevels.SmallLayout());

            Assert.That(session.AddSlots(), Is.True);
            Assert.That(session.Capacity, Is.EqualTo(8));
            Assert.That(session.AddSlots(), Is.False);
        }

        [Test]
        public void Magnet_PullsMatchingCatsFromAnySlot()
        {
            var level = LevelData.Parse(8, new[] { new[] { "G" } }, new[] { new[] { "G" } });
            var session = new GameSession(level, TestLevels.SmallLayout());
            session.TapCrate(0);
            for (var i = 0; i < 3; i++) session.Tick();
            Assert.That(session.Belt.Count, Is.EqualTo(3));

            Assert.That(session.Magnet(), Is.EqualTo(3));
            Assert.That(session.Belt.Count, Is.Zero);
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void Shuffle_BringsForwardBasketMatchingBeltCats()
        {
            var session = new GameSession(TestLevels.JamLevel(8), TestLevels.SmallLayout());
            session.TapCrate(0);

            Assert.That(session.Shuffle(), Is.True);
            Assert.That(session.ActiveBasket(0).Coat, Is.EqualTo(Coat.Ginger));
        }

        [Test]
        public void Shuffle_LeavesStartedBasketsAlone()
        {
            var level = LevelData.Parse(8, new[] { new[] { "G", "S" } }, new[] { new[] { "S", "G" } });
            var session = new GameSession(level, TestLevels.SmallLayout());
            session.TapCrate(0);
            for (var i = 0; i < 5; i++) session.Tick();
            Assert.That(session.ActiveBasket(0).Count, Is.GreaterThan(0));

            Assert.That(session.Shuffle(), Is.False);
            Assert.That(session.ActiveBasket(0).Coat, Is.EqualTo(Coat.Smoke));
        }
    }
}
