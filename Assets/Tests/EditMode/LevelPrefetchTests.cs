using System;
using System.Collections.Concurrent;
using System.Threading;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class LevelPrefetchTests
    {
        // Counts the levels it built; each test has its own, as background builds may outlive a test.
        private sealed class Builder
        {
            private readonly ConcurrentDictionary<int, int> builds = new ConcurrentDictionary<int, int>();

            public CatalogLevel Build(int number)
            {
                builds.AddOrUpdate(number, 1, (_, n) => n + 1);
                return new CatalogLevel(number, LevelTier.Normal, null, 0, number);
            }

            public int Built(int number) => builds.TryGetValue(number, out var n) ? n : 0;
        }

        private static void WaitReady(LevelPrefetch levels, int number) =>
            Assert.That(SpinWait.SpinUntil(() => levels.Ready(number), 5000), $"level {number} never got ready");

        [Test]
        public void GivesTheCatalogsLevel()
        {
            var levels = new LevelPrefetch();
            Assert.That(levels.Take(25).Attempt, Is.EqualTo(LevelCatalog.Get(25).Attempt));
            WaitReady(levels, 26);
            var next = levels.Take(26);
            var direct = LevelCatalog.Get(26);
            Assert.That((next.Number, next.Tier, next.Attempt, next.WinRate), Is.EqualTo((direct.Number, direct.Tier, direct.Attempt, direct.WinRate)));
        }

        [Test]
        public void TakingALevelBuildsTheNextOneAhead()
        {
            var builder = new Builder();
            var levels = new LevelPrefetch(builder.Build);
            levels.Take(5);
            WaitReady(levels, 6);
            Assert.That(levels.Take(6).Number, Is.EqualTo(6));
            Assert.That(builder.Built(6), Is.EqualTo(1));
            WaitReady(levels, 7);
        }

        [Test]
        public void ARetryTakesTheLevelItHolds()
        {
            var builder = new Builder();
            var levels = new LevelPrefetch(builder.Build);
            var first = levels.Take(5);
            Assert.That(levels.Take(5), Is.EqualTo(first));
            Assert.That(builder.Built(5), Is.EqualTo(1));
        }

        [Test]
        public void TheLaunchLevelCanBeWarmedFirst()
        {
            var builder = new Builder();
            var levels = new LevelPrefetch(builder.Build);
            levels.Warm(30);
            WaitReady(levels, 30);
            Assert.That(levels.Take(30).Number, Is.EqualTo(30));
            Assert.That(builder.Built(30), Is.EqualTo(1));
        }

        [Test]
        public void ALevelNotWarmedIsBuiltOnTheSpot()
        {
            var builder = new Builder();
            var levels = new LevelPrefetch(builder.Build);
            levels.Take(5);
            Assert.That(levels.Take(9).Number, Is.EqualTo(9));
            Assert.That(builder.Built(9), Is.EqualTo(1));
        }

        [Test]
        public void AFailedBackgroundBuildIsBuiltAgain()
        {
            var failed = 0;
            var builder = new Builder();
            var levels = new LevelPrefetch(n =>
            {
                if (n == 8 && Interlocked.Increment(ref failed) == 1) throw new InvalidOperationException("first try");
                return builder.Build(n);
            });
            levels.Warm(8);
            SpinWait.SpinUntil(() => levels.Ready(8), 5000);
            Assert.That(levels.Take(8).Number, Is.EqualTo(8));
            Assert.That(failed, Is.EqualTo(2));
        }
    }
}
