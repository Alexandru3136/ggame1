using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class BoosterTipsTests
    {
        private static readonly HashSet<Tutorial> None = new HashSet<Tutorial>();

        private static GameSession Start(int number) => new GameSession(LevelCatalog.Get(number).Data, BeltLayout.Default);

        // A careless player opens crates nobody wants, so the belt fills, until the condition holds.
        private static GameSession PlayCarelessly(int number, System.Func<GameSession, bool> until)
        {
            var session = Start(number);
            for (var tick = 0; tick < 3000 && session.Status == GameStatus.Playing && !until(session); tick++)
            {
                var wanted = Enumerable.Range(0, session.BasketColumnCount).Select(session.ActiveBasket)
                    .Where(b => b != null).Select(b => b.Coat).ToList();
                var crate = Enumerable.Range(0, session.CrateColumnCount).Where(c => session.FrontCrate(c) != null)
                    .OrderBy(c => wanted.Contains(session.FrontCrate(c).Coat)).FirstOrDefault();
                if (session.FrontCrate(crate) != null) session.TapCrate(crate);
                session.Tick();
            }
            return session;
        }

        [Test]
        public void NoBoosterIsDueOnAFreshLevel()
        {
            for (var number = 1; number <= 30; number++) Assert.That(Tutorials.BoosterDue(Start(number), None), Is.Null);
        }

        [Test]
        public void SendingHomeComesFirstOnceACrateNoLongerFits()
        {
            var session = PlayCarelessly(20, s => s.Load > s.Capacity - Crate.CatCount && s.CanSendHome);
            Assert.That(session.Status, Is.EqualTo(GameStatus.Playing), "the belt filled first");

            Assert.That(Tutorials.BoosterDue(session, None), Is.EqualTo(Booster.AddSlots));
            var next = session.CanMagnet ? Booster.Magnet : session.HasIdleBasket ? Booster.Shuffle : (Booster?)null;
            Assert.That(Tutorials.BoosterDue(session, new HashSet<Tutorial> { Tutorial.AddSlots }), Is.EqualTo(next));
            Assert.That(Tutorials.BoosterDue(session, new HashSet<Tutorial>(Tutorials.All)), Is.Null, "each booster once");
        }

        [Test]
        public void TheMagnetAndTheShuffleWaitForHalfTheBelt()
        {
            var session = PlayCarelessly(12, s => s.Belt.Count * 2 >= s.Capacity);
            Assert.That(session.Belt.Count * 2, Is.GreaterThanOrEqualTo(session.Capacity), "the belt filled");
            var due = Tutorials.BoosterDue(session, None);

            Assert.That(session.Belt.Count, Is.LessThan(session.Capacity - Crate.CatCount), "sending home is not due yet");
            Assert.That(due, Is.EqualTo(session.CanMagnet ? Booster.Magnet : session.HasIdleBasket ? Booster.Shuffle : (Booster?)null));
            if (due == Booster.Magnet) Assert.That(session.Magnet(), Is.GreaterThan(0), "the magnet pulls a cat");
        }

        [Test]
        public void AnIdleBasketIsOneTheShuffleWouldSwap()
        {
            Assert.That(Start(12).HasIdleBasket, Is.False, "no cats yet, so no basket waits for nothing");
            var idle = 0;
            for (var number = 5; number <= 40; number++)
            {
                var session = PlayCarelessly(number, s => s.Belt.Count * 2 >= s.Capacity);
                if (!session.HasIdleBasket) continue;
                idle++;
                Assert.That(session.Shuffle(), Is.True, $"level {number}");
            }
            Assert.That(idle, Is.GreaterThan(0), "some level leaves a basket waiting");
        }

        [Test]
        public void EachBoosterEndsItsOwnLesson()
        {
            var lessons = BoosterInventory.All.Select(Tutorials.Of).ToList();
            Assert.That(lessons, Is.Unique);
            Assert.That(Tutorials.All, Is.SupersetOf(lessons));
        }
    }
}
