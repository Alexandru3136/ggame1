using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary>The belt turns against the clock, so cats drop into the baskets from left to right.</summary>
    public class BeltDirectionTests
    {
        [Test]
        public void CatsPassTheBasketsFromLeftToRight()
        {
            var layout = BeltLayout.Default;
            var entry = layout.EntrySlots.Max();
            var order = Enumerable.Range(0, layout.DropSlots.Count).OrderBy(c => (layout.DropSlots[c] - entry + layout.SlotCount) % layout.SlotCount);
            Assert.That(order.Select(c => MachineGeometry.BasketPoint(c, 0).X), Is.Ordered);
        }

        [Test]
        public void TheBeltGoesLeftUnderTheNeckAndRightOverTheBaskets()
        {
            var layout = BeltLayout.Default;
            foreach (var slot in layout.EntrySlots)
                Assert.That(MachineGeometry.BeltPoint(slot + 1).X, Is.LessThan(MachineGeometry.BeltPoint(slot).X));
            foreach (var slot in layout.DropSlots)
                Assert.That(MachineGeometry.BeltPoint(slot + .5f).X, Is.GreaterThan(MachineGeometry.BeltPoint(slot - .5f).X));
        }

        [Test]
        public void CrateAndBasketColumnsRunTheSameWay()
        {
            for (var c = 1; c < 5; c++)
                Assert.That((MachineGeometry.CratePoint(c, 0, 1, 1).X - MachineGeometry.CratePoint(c - 1, 0, 1, 1).X) * MachineGeometry.Side, Is.GreaterThan(0));
            for (var c = 1; c < 4; c++)
                Assert.That((MachineGeometry.BasketX[c] - MachineGeometry.BasketX[c - 1]) * MachineGeometry.Side, Is.GreaterThan(0));
        }
    }
}
