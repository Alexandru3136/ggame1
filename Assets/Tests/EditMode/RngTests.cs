using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class RngTests
    {
        [Test]
        public void SameSeedSameSequence()
        {
            var a = new Rng(42);
            var b = new Rng(42);
            Assert.That(Enumerable.Range(0, 100).Select(_ => a.NextULong()), Is.EqualTo(Enumerable.Range(0, 100).Select(_ => b.NextULong())));
        }

        [Test]
        public void MatchesSplitMix64ReferenceValue()
        {
            // Reference output of SplitMix64 for seed 0; pins the algorithm across runtimes.
            Assert.That(new Rng(0).NextULong(), Is.EqualTo(0xE220A8397B1DCDAFUL));
        }

        [Test]
        public void NextStaysInRange()
        {
            var rng = new Rng(7);
            for (var i = 0; i < 1000; i++)
            {
                Assert.That(rng.Next(5), Is.InRange(0, 4));
                Assert.That(rng.NextDouble(), Is.GreaterThanOrEqualTo(0).And.LessThan(1));
            }
        }
    }
}
