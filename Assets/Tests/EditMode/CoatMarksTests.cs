using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class CoatMarksTests
    {
        private const int Size = 48;
        private static readonly IReadOnlyList<Coat> Coats = Collection.AllCoats;

        // The white inside of a shape, without its rim.
        private static bool[] Mask(Coat coat) => CoatMarks.Pixels(coat, Size).Select(p => (p & 255) > 127 && (p >> 24) > 200).ToArray();

        [Test]
        public void EveryShapeFillsItsSpaceAndStaysInside()
        {
            foreach (var coat in Coats)
            {
                var pixels = CoatMarks.Pixels(coat, Size);
                var covered = pixels.Count(p => (p & 255) > 127) / (double)pixels.Length;
                Assert.That(covered, Is.InRange(.2, .75), $"{coat} covers {covered:P0}");
                var edge = Enumerable.Range(0, Size).SelectMany(i => new[] { i, (Size - 1) * Size + i, i * Size, i * Size + Size - 1 });
                Assert.That(edge.All(i => (pixels[i] & 255) < 128), Is.True, $"{coat} touches the edge");
                Assert.That(pixels[Size / 2 * Size + Size / 2], Is.EqualTo(0xffffffffu), $"{coat} is white in the middle");
            }
        }

        [Test]
        public void NoTwoShapesLookAlike()
        {
            for (var i = 0; i < Coats.Count; i++)
            for (var j = i + 1; j < Coats.Count; j++)
            {
                var a = Mask(Coats[i]);
                var b = Mask(Coats[j]);
                var both = a.Zip(b, (x, y) => x && y).Count(v => v);
                var either = a.Zip(b, (x, y) => x || y).Count(v => v);
                Assert.That(both / (double)either, Is.LessThan(.8), $"{Coats[i]} and {Coats[j]} overlap too much");
            }
        }

        [Test]
        public void TheRimIsDark()
        {
            var pixels = CoatMarks.Pixels(Coat.Blue, Size);
            Assert.That(pixels, Has.Member(0x2a1f6bffu), "a solid dark rim");
        }

        [Test]
        public void TooSmallIsRefused() => Assert.Throws<System.ArgumentOutOfRangeException>(() => CoatMarks.Pixels(Coat.Red, 4));
    }
}
