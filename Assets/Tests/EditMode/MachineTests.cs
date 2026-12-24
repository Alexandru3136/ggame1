using System.Collections.Generic;
using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    [Parallelizable(ParallelScope.Children)] // Each level plays on its own; there are hundreds.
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

        public const int Tries = 3;

        private static IEnumerable<int> Levels => Enumerable.Range(1, 480);

        // Super hard levels are lost often even by the careful bot, so a player gets a few tries,
        // each with its own funnel and tie-break seed.
        [TestCaseSource(nameof(Levels))]
        public void APlayerWinsThroughTheFunnelUsingContinues(int number)
        {
            var level = LevelCatalog.Get(number).Data;
            var won = Enumerable.Range(0, Tries).Any(t => FunnelPlayer.Play(level, number * Tries + t, AssertNoBallWaitsBesideAFreeSlot) == GameStatus.Won);
            Assert.That(won, Is.True, $"level {number} lost {Tries} times");
        }

        // The bug the funnel rule fixes: a ball resting at the gate while a slot under the neck is free.
        private static void AssertNoBallWaitsBesideAFreeSlot(MachineDriver driver)
        {
            var s = driver.Session;
            if (s.Status != GameStatus.Playing || !s.Layout.EntrySlots.Any(s.Free)) return;
            Assert.That(driver.Funnel.Balls.Any(FunnelSim.AtGate), Is.False, "a ball waits at the gate beside a free slot");
        }
    }
}
