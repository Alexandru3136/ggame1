using System;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary>The machine stays whole between the HUD's buttons and the bottom of the screen on real phones.</summary>
    public class BoardFramingTests
    {
        private const float Buttons = 150, Margin = 7; // The HUD's row under the top bar, as HudView places it.

        // Width, height, top and bottom insets, in points; the last is a banner's height.
        [TestCase(402, 874, 62, 34, 0, TestName = "iPhone 16 Pro")]
        [TestCase(440, 956, 62, 34, 0, TestName = "iPhone 16 Pro Max")]
        [TestCase(402, 874, 62, 34, 60, TestName = "iPhone 16 Pro with a banner")]
        [TestCase(393, 852, 59, 34, 0, TestName = "iPhone 15")]
        [TestCase(390, 844, 47, 34, 0, TestName = "iPhone 14")]
        [TestCase(375, 812, 50, 34, 60, TestName = "iPhone 13 mini with a banner")]
        [TestCase(375, 667, 20, 0, 0, TestName = "iPhone SE")]
        [TestCase(375, 667, 20, 0, 50, TestName = "iPhone SE with a banner")]
        [TestCase(1032, 1376, 24, 20, 0, TestName = "iPad 13 inch")]
        [TestCase(412, 915, 52, 48, 60, TestName = "Android with buttons and a banner")]
        [TestCase(360, 740, 0, 0, 0, TestName = "The mockup")]
        public void TheMachineFitsUnderTheButtons(float width, float height, float top, float bottom, float banner)
        {
            var units = width * 740 > height * 360 ? 740 / height : 360 / width; // As UiPanel.
            var tall = height * units;
            var above = (top * units + Buttons + Margin) / tall;
            var below = ((bottom + banner) * units + Margin) / tall;
            var view = BoardFraming.Fit(width / height, above, below);

            Assert.That(BoardFraming.Height(BoardFraming.Top, view), Is.LessThanOrEqualTo(1 - above + 1e-4f), "over the buttons");
            Assert.That(BoardFraming.Height(BoardFraming.Bottom, view), Is.GreaterThanOrEqualTo(below - 1e-4f), "under the bottom edge");
            var belt = MachineGeometry.BeltStraight / 2 + MachineGeometry.BeltRadius + MachineGeometry.BeltHalfWidth;
            Assert.That(belt / BoardFraming.Side(MachineGeometry.BeltZ, width / height, view), Is.LessThan(.985f), "the belt touches the screen's sides");
            var size = BoardFraming.Height(BoardFraming.Top, view) - BoardFraming.Height(BoardFraming.Bottom, view);
            TestContext.WriteLine($"board {size * tall:0} of {tall:0} units, {size * tall / 534:P0} of its full size");
            Assert.That(size * tall, Is.GreaterThan(534 * .6f), "too small to play");
        }

        [Test]
        public void WithRoomToSpareTheMachineKeepsTheMockupsWidth()
        {
            var view = BoardFraming.Fit(360f / 860, .1f, .01f);
            Assert.That(view.Tan * 360 / 860, Is.EqualTo(Math.Tan(13.6 * Math.PI / 180) * 360 / 740).Within(1e-4));
        }
    }
}
