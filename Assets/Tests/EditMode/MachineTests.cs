using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class MachineTests
    {
        [Test]
        public void CoreLayoutMatchesTheMachineGeometry()
        {
            Assert.That(BeltLayout.Default.SlotCount, Is.EqualTo(MachineGeometry.Slots));
            Assert.That(BeltLayout.Default.EntrySlots, Is.EqualTo(MachineGeometry.EntrySlots()));
            Assert.That(BeltLayout.Default.DropSlots, Is.EqualTo(MachineGeometry.DropSlots()));
        }

        [Test]
        public void PouredBallsReachTheNeckAndEnterTheBelt()
        {
            var driver = new MachineDriver(LevelCatalog.Get(12).Data, 7);
            driver.Tap(0);
            Assert.That(driver.Funnel.Balls.Count, Is.EqualTo(Crate.CatCount));
            Assert.That(driver.Session.Belt.Count, Is.Zero, "balls fly and roll before they reach the belt");

            for (var i = 0; i < 300 && driver.Session.Waiting.Count > 0; i++) driver.Advance(1 / 60f);

            Assert.That(driver.Session.Waiting, Is.Empty);
            Assert.That(driver.Funnel.Balls, Is.Empty);
            Assert.That(driver.Session.Belt.Count + driver.Session.DrainEvents().Count(e => e.Type == GameEventType.CatDropped), Is.EqualTo(Crate.CatCount));
        }

        [TestCase(1), TestCase(5), TestCase(12), TestCase(21), TestCase(25)]
        public void APlayerWinsThroughTheFunnelUsingContinues(int number)
        {
            var driver = new MachineDriver(LevelCatalog.Get(number).Data, number);
            var s = driver.Session;
            var idle = 0;
            for (var frame = 0; frame < 60 * 600 && s.Status != GameStatus.Won; frame++)
            {
                if (s.Status == GameStatus.Lost && !s.Continue()) break; // Hard levels may need the ad continue.
                // Like the difficulty bot: open a crate when its cats fit, or after a whole belt turn of waiting.
                var fits = s.Capacity - s.Belt.Count >= Crate.CatCount;
                if (s.Waiting.Count == 0 && (fits || ++idle > 60 * MachineDriver.TickSeconds * s.Belt.SlotCount)) { TapWanted(driver); idle = 0; }
                driver.Advance(1 / 60f);
                AssertNoBallWaitsBesideAFreeSlot(driver);
            }
            Assert.That(s.Status, Is.EqualTo(GameStatus.Won), $"level {number}");
        }

        private static void TapWanted(MachineDriver driver)
        {
            var s = driver.Session;
            var wanted = Enumerable.Range(0, s.BasketColumnCount).Select(s.ActiveBasket).Where(b => b != null).Select(b => b.Coat).ToList();
            var open = Enumerable.Range(0, s.CrateColumnCount).Where(c => s.FrontCrate(c) != null && !s.FrontCrate(c).Sleepy).ToList();
            if (open.Count == 0) return;
            driver.Tap(open.OrderByDescending(c => wanted.Count(w => w == s.FrontCrate(c).Coat)).First());
        }

        // The bug the funnel rule fixes: a ball resting at the gate while a slot under the neck is free.
        private static void AssertNoBallWaitsBesideAFreeSlot(MachineDriver driver)
        {
            var s = driver.Session;
            if (s.Status != GameStatus.Playing || s.Belt.Count >= s.Capacity) return;
            if (!s.Layout.EntrySlots.Any(slot => s.Belt[slot] == null)) return;
            Assert.That(driver.Funnel.Balls.Any(FunnelSim.AtGate), Is.False, "a ball waits at the gate beside a free slot");
        }
    }
}
