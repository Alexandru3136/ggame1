using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class ReminderIconArtTests
    {
        private const int Size = 64;

        private static uint At(uint[] pixels, double x, double y) => pixels[(int)(y * Size) * Size + (int)(x * Size)];

        [Test]
        public void TheIconIsWhiteOnTransparentAsAndroidWantsIt()
        {
            var pixels = ReminderIconArt.Pixels(Size);
            Assert.That(pixels, Has.Length.EqualTo(Size * Size));
            Assert.That(pixels.All(p => p >> 8 == 0xFFFFFF), "only the alpha draws the icon");
            Assert.That(At(pixels, 0, 0) & 0xFF, Is.Zero, "the corners are clear");
            Assert.That(At(pixels, .5, .1) & 0xFF, Is.Zero, "between the ears is clear");
            Assert.That(At(pixels, .2, .12) & 0xFF, Is.EqualTo(0xFF), "an ear");
            Assert.That(At(pixels, .5, .5) & 0xFF, Is.EqualTo(0xFF), "the forehead");
            Assert.That(At(pixels, .35, .53) & 0xFF, Is.Zero, "an eye is cut out");
        }

        [Test]
        public void TheHeadIsMirrored()
        {
            var pixels = ReminderIconArt.Pixels(Size);
            for (var row = 0; row < Size; row++)
            for (var col = 0; col < Size / 2; col++)
                Assert.That(pixels[row * Size + col], Is.EqualTo(pixels[row * Size + Size - 1 - col]), $"row {row}, column {col}");
        }
    }
}
