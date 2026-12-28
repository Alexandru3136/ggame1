using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary>
    /// The GDD quality check "Color blindness": no two gameplay colors may be confused with
    /// deuteranopia or protanopia. A CIEDE2000 difference of 10 is already plain side by side;
    /// 19 leaves room for small balls moving on the belt.
    /// </summary>
    public class ColorBlindnessTests
    {
        private const double MinDifference = 19;

        [Test]
        public void EveryPairOfCoatColorsStaysApart([Values(Vision.Normal, Vision.Deuteranopia, Vision.Protanopia)] Vision vision)
        {
            var (difference, pair) = Closest(Collection.AllCoats, CoatColors.Rgb, vision);
            Assert.That(difference, Is.GreaterThanOrEqualTo(MinDifference), $"{pair} look alike with {vision}");
        }

        [Test]
        public void TheCheckCatchesThePaletteItReplaced()
        {
            var before = new[] { 0xff3b4e, 0x2f7bff, 0x22c55e, 0xffc81f, 0xa052ff };
            var (difference, pair) = Closest(Collection.AllCoats.Take(before.Length), c => before[(int)c], Vision.Deuteranopia);
            Assert.That(difference, Is.LessThan(5));
            Assert.That(pair, Is.EqualTo("Blue/Purple"));
            Assert.That(ColorVision.Difference(before[0], before[2], Vision.Deuteranopia), Is.LessThan(MinDifference), "red and green");
        }

        [TestCase(50, 2.6772, -79.7751, 50, 0, -82.7485, 2.0425)]
        [TestCase(50, 0, 0, 50, -1, 2, 2.3669)]
        [TestCase(50, 2.49, -0.001, 50, -2.49, 0.0011, 7.2195)]
        [TestCase(50, 2.5, 0, 73, 25, -18, 27.1492)]
        [TestCase(50, 2.5, 0, 50, 3.1736, 0.5854, 1.0000)]
        [TestCase(60.2574, -34.0099, 36.2677, 60.4626, -34.1751, 39.4387, 1.2644)]
        public void DeltaE2000MatchesSharmasReferenceData(double l1, double a1, double b1, double l2, double a2, double b2, double expected)
        {
            Assert.That(ColorVision.DeltaE2000(new[] { l1, a1, b1 }, new[] { l2, a2, b2 }), Is.EqualTo(expected).Within(1e-4));
        }

        [Test]
        public void GraysLookTheSameWithEveryVision([Values] Vision vision)
        {
            foreach (var gray in new[] { 0x000000, 0x404040, 0x9a9a9a, 0xffffff })
                Assert.That(Distance(gray, vision), Is.LessThan(.5), $"{gray:x6}");
            Assert.That(ColorVision.Lab(ColorVision.Seen(0xffffff, Vision.Normal)), Is.EqualTo(new[] { 100.0, 0, 0 }).Within(.01));
        }

        // How far a color moves when seen with the vision, compared with normal vision.
        private static double Distance(int rgb, Vision vision) =>
            ColorVision.DeltaE2000(ColorVision.Lab(ColorVision.Seen(rgb, Vision.Normal)), ColorVision.Lab(ColorVision.Seen(rgb, vision)));

        private static (double, string) Closest(IEnumerable<Coat> coats, System.Func<Coat, int> rgb, Vision vision) =>
            coats.SelectMany((a, i) => coats.Skip(i + 1).Select(b => (ColorVision.Difference(rgb(a), rgb(b), vision), $"{a}/{b}")))
                .OrderBy(p => p.Item1).First();
    }
}
