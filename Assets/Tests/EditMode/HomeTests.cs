using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary>Cats sent from the belt straight to their baskets: the first booster, and what a Continue does.</summary>
    public class HomeTests
    {
        // Six red cats ride a belt whose active basket wants blue; the red baskets wait behind the three blue ones.
        private static GameSession Jammed()
        {
            var session = new GameSession(TestLevels.JamLevel(8), TestLevels.SmallLayout());
            session.TapCrate(0);
            for (var i = 0; i < 5; i++) session.Tick();
            session.DrainEvents();
            return session;
        }

        [Test]
        public void CatsGoToBasketsStillWaiting()
        {
            var session = Jammed();
            var riding = session.Belt.Count;
            Assert.That(riding, Is.GreaterThan(1));
            Assert.That(session.CanMagnet, Is.False, "no active basket takes them");

            Assert.That(session.CanSendHome, Is.True);
            Assert.That(session.SendHome(), Is.EqualTo(riding));
            Assert.That(session.Belt.Count, Is.Zero);
            Assert.That(session.BasketColumn(0).Where(b => b.Coat == Coat.Red).Sum(b => b.Count), Is.EqualTo(riding));
            Assert.That(session.ActiveBasket(0).Count, Is.Zero);
            var drops = session.DrainEvents().Where(e => e.Type == GameEventType.CatDropped).ToList();
            Assert.That(drops.Select(e => e.Basket.Coat), Is.All.EqualTo(Coat.Red));
            Assert.That(session.CanSendHome, Is.False);
            Assert.That(session.SendHome(), Is.Zero);
        }

        [Test]
        public void ABasketFilledWhileItWaitsClearsWhenItsTurnComes()
        {
            var session = Jammed();
            session.SendHome();
            TestLevels.TickUntil(session, () => session.Waiting.Count == 0 && session.Belt.Count > 0, 20);
            session.SendHome();
            session.TapCrate(0);
            TestLevels.TickUntil(session, () => session.Status != GameStatus.Playing);
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void ACratesWorthGoesHomeAtMost()
        {
            var session = new GameSession(LevelData.Parse(12, new[] { new[] { "B", "R", "R" } }, new[] { TestLevels.Fill("B", "R", "R") }), new BeltLayout(12, new[] { 2, 1, 0 }, new[] { 6 }));
            session.TapCrate(0);
            session.TapCrate(0);
            TestLevels.TickUntil(session, () => session.Belt.Count == 12, 30);
            Assert.That(session.Belt.Count, Is.EqualTo(12));
            Assert.That(session.SendHome(), Is.EqualTo(GameSession.HomeCats));
            Assert.That(session.Belt.Count, Is.EqualTo(3));
        }

        [Test]
        public void AStuckLevelGoesOnWithRoomOnTheBelt()
        {
            var session = Jammed();
            Assert.That(session.Continue(), Is.False, "nothing to continue yet");
            TestLevels.TickUntil(session, () => session.Status != GameStatus.Playing);
            Assert.That(session.Status, Is.EqualTo(GameStatus.Lost));
            Assert.That(session.CanGoOn, Is.True);
            Assert.That(session.Continue(), Is.True);
            Assert.That(session.Status, Is.EqualTo(GameStatus.Playing));
            Assert.That(session.Load, Is.LessThan(session.Capacity));
        }
    }
}
