using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class BoosterInventoryTests
    {
        [Test]
        public void ANewInventoryHoldsNothing()
        {
            var boosters = new BoosterInventory();
            Assert.That(BoosterInventory.All.Select(boosters.Count), Is.All.Zero);
            Assert.That(boosters.TryTake(Booster.Magnet), Is.False);
        }

        [Test]
        public void TakingUsesUpWhatIsHeld()
        {
            var boosters = new BoosterInventory();
            boosters.Add(Booster.Shuffle, 2);

            Assert.That(boosters.TryTake(Booster.Shuffle), Is.True);
            Assert.That(boosters.TryTake(Booster.Shuffle), Is.True);
            Assert.That(boosters.TryTake(Booster.Shuffle), Is.False);
            Assert.That(boosters.Count(Booster.Shuffle), Is.Zero);
        }

        [Test]
        public void SavedCountsBelowZeroReadAsZero()
        {
            var boosters = new BoosterInventory(new Dictionary<Booster, int> { [Booster.AddSlots] = -3, [Booster.Magnet] = 4 });
            Assert.That(boosters.Count(Booster.AddSlots), Is.Zero);
            Assert.That(boosters.Snapshot()[Booster.Magnet], Is.EqualTo(4));
        }

        [Test]
        public void EveryThirdWinInARowGivesABooster()
        {
            var rng = new Rng(9);
            var given = Enumerable.Range(0, 10).Select(wins => WinStreak.Reward(wins, rng).HasValue).ToList();
            Assert.That(given, Is.EqualTo(new[] { false, false, false, true, false, false, true, false, false, true }));
        }

        [Test]
        public void StreakRewardsCoverEveryBooster()
        {
            var rng = new Rng(4);
            var seen = Enumerable.Range(0, 60).Select(_ => WinStreak.Reward(WinStreak.Every, rng).Value).Distinct();
            Assert.That(seen, Is.EquivalentTo(BoosterInventory.All));
        }
    }
}
