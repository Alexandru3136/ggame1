using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class IconArtTests
    {
        private const int Size = 64;

        [Test]
        public void EveryIconDrawsSomethingAndLeavesTheCornersClear([Values] HudIcon icon)
        {
            var pixels = IconArt.Pixels(icon, Size);
            Assert.That(pixels.Length, Is.EqualTo(Size * Size));
            Assert.That(pixels.Count(p => Alpha(p) == 255), Is.GreaterThan(Size * Size / 10), "mostly empty");
            Assert.That(Alpha(pixels[0]), Is.Zero);
            Assert.That(Alpha(pixels[Size - 1]), Is.Zero);
        }

        [Test]
        public void MagnetIsRedOnTheLeftAndBlueOnTheRight()
        {
            var pixels = IconArt.Pixels(HudIcon.Magnet, Size);
            var row = Size * 3 / 8; // Through both arms.
            Assert.That(Rgb(pixels[row * Size + Size * 13 / 40]), Is.EqualTo(0xe8384f));
            Assert.That(Rgb(pixels[row * Size + Size * 27 / 40]), Is.EqualTo(0x3a6df0));
        }

        [Test]
        public void GearHasAHoleInTheMiddle()
        {
            var pixels = IconArt.Pixels(HudIcon.Gear, Size);
            Assert.That(Alpha(pixels[Size / 2 * Size + Size / 2]), Is.Zero);
        }

        [Test]
        public void TinySizesAreRefused()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => IconArt.Pixels(HudIcon.Coin, 4));
        }

        private static uint Alpha(uint p) => p & 255;
        private static uint Rgb(uint p) => p >> 8;
    }
}
