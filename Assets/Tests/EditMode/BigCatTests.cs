using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class BigCatTests
    {
        // 12 slots, the neck over slots 1 and 0 (a big cat's head on 1, its tail on 0), one drop at 6.
        private static BeltLayout TwoEntryLayout() => new BeltLayout(12, new[] { 1, 0 }, new[] { 6 });

        // The default belt and neck (slots 6, 5, 4), with one basket column.
        private static BeltLayout NeckLayout() => new BeltLayout(26, BeltLayout.Default.EntrySlots, new[] { 22 });

        private static GameSession Manual(int capacity, string crates, string baskets, BeltLayout layout)
        {
            var session = new GameSession(LevelText.Parse(capacity, crates, baskets), layout) { AutoSpawn = false };
            session.TapCrate(0);
            return session;
        }

        private static Cat FirstBig(GameSession session) => session.Waiting.First(c => c.Big);

        [Test]
        public void CrateTokensRoundTrip()
        {
            const string crates = "R+ B+?|G+* Y";
            var level = LevelText.Parse(6, crates, string.Join(" ", TestLevels.Fill("R", "B", "G", "Y")));
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo(crates));
            Assert.That(level.Crates[0].Select(c => (c.Big, c.Hidden, c.Sleepy)), Is.EqualTo(new[] { (true, false, false), (true, true, false) }));
            Assert.That(level.Crates[1][0].Sleepy, Is.True);
            Assert.That(level.Crates[1][1].Big, Is.False);

            foreach (var bad in new[] { "R?+", "R++", "R+?*", "R+x" })
                Assert.Throws<FormatException>(() => CrateSpec.Parse(bad), bad);
        }

        [Test]
        public void ABigCrateHoldsThreeBigCatsEveryThirdOne()
        {
            var session = Manual(6, "R+", "R R R", TwoEntryLayout());
            Assert.That(session.Waiting.Select(c => c.Big), Is.EqualTo(new[] { false, false, true, false, false, true, false, false, true }));
            Assert.That(session.Waiting.All(c => c.Coat == Coat.Red), Is.True);
        }

        [Test]
        public void ABigCatTakesTwoSlotsAndMovesAcrossTheWrap()
        {
            var session = Manual(6, "R+", "R R R", TwoEntryLayout());
            var big = FirstBig(session);

            Assert.That(session.SpawnWaiting(big.Id, 1), Is.True);
            Assert.That((session.Belt[1], session.Belt[0]), Is.EqualTo((big, big)));
            Assert.That((session.Belt.IsTail(1), session.Belt.IsTail(0)), Is.EqualTo((false, true)));
            Assert.That(session.Belt.Count, Is.EqualTo(2));

            session.Tick();
            Assert.That((session.Belt[2], session.Belt[1], session.Belt[0]), Is.EqualTo((big, big, (Cat)null)));
            Assert.That(big.Age, Is.EqualTo(1), "a big cat ages once per tick, not once per slot");
        }

        [Test]
        public void ABigCatNeedsTwoFreeSlotsUnderTheNeck()
        {
            var session = Manual(26, "R+", "R R R", NeckLayout());
            var big = FirstBig(session);

            Assert.That(session.Fits(big, 4), Is.False, "slot 3 behind is not under the neck");
            Assert.That(session.SpawnWaiting(session.Waiting[0].Id, 5), Is.True);
            Assert.That(session.Fits(big, 6), Is.False, "the tail slot 5 is taken");
            Assert.That(session.SpawnWaiting(big.Id, 6), Is.False);
            session.Tick(); // The small cat moves on to 6; 5 and 4 are free.
            Assert.That(session.SpawnWaiting(big.Id, 5), Is.True);
            Assert.That(session.Belt[4], Is.SameAs(big));
        }

        [Test]
        public void ABigCatDoesNotFitWithOnePlaceLeft()
        {
            var session = Manual(2, "R+", "R R R", TwoEntryLayout());
            var big = FirstBig(session);
            Assert.That(session.SpawnWaiting(session.Waiting[0].Id, 1), Is.True);
            session.Tick();
            Assert.That(session.Fits(big, 1), Is.False, "both slots are free, but only one place is left");
            Assert.That(session.Fits(session.Waiting[0], 1), Is.True);
        }

        [Test]
        public void AutoSpawnHoldsTheQueueUntilTheBigCatFits()
        {
            var session = new GameSession(LevelText.Parse(26, "R+", "R R R"), NeckLayout());
            session.TapCrate(0);
            Assert.That((session.Belt[6].Big, session.Belt[5].Big, session.Belt[4]), Is.EqualTo((false, false, (Cat)null)),
                "the big cat cannot enter on 4, and the small ones behind it wait");
            Assert.That(session.Waiting[0].Big, Is.True);

            session.Tick();
            Assert.That(session.Belt[5], Is.SameAs(session.Belt[4]));
            Assert.That(session.Belt[5].Big, Is.True);
            Assert.That(session.Belt.Count, Is.EqualTo(4));
        }

        [Test]
        public void ADroppedBigCatFreesTwoSlotsAndFillsOneBasketPlace()
        {
            var session = Manual(6, "R+", "R R R", TwoEntryLayout());
            session.SpawnWaiting(FirstBig(session).Id, 1);
            TestLevels.TickUntil(session, () => session.Belt.Count == 0, 20);

            Assert.That(session.Belt.Count, Is.Zero);
            Assert.That(session.ActiveBasket(0).Count, Is.EqualTo(1));
        }

        [Test]
        public void TheLevelIsLostWhenOnlyABigCatWaitsAndOnePlaceIsLeft()
        {
            // The front crate pours red cats; the baskets want blue first, so nothing ever drops.
            var session = new GameSession(LevelText.Parse(3, "B R+", string.Join(" ", TestLevels.Fill("B", "R"))), TwoEntryLayout());
            session.TapCrate(0);
            Assert.That(session.Belt.Count, Is.EqualTo(2));
            Assert.That(session.Waiting[0].Big, Is.True);

            TestLevels.TickUntil(session, () => session.Status != GameStatus.Playing, 100);
            Assert.That(session.Status, Is.EqualTo(GameStatus.Lost));
        }

        [Test]
        public void MagnetPullsABigCatWhole()
        {
            var session = Manual(6, "R+", "R R R", TwoEntryLayout());
            session.SpawnWaiting(FirstBig(session).Id, 1);
            Assert.That(session.Magnet(), Is.EqualTo(1));
            Assert.That(session.Belt.Count, Is.Zero);
            Assert.That(session.ActiveBasket(0).Count, Is.EqualTo(1));
        }

        [Test]
        public void ShuffleCountsABigCatOnce()
        {
            // Nine red and nine blue cats: a tie, so the blue basket stays active.
            var session = new GameSession(LevelText.Parse(26, "R+|B", "B R R R B B"), NeckLayout()) { AutoSpawn = false };
            session.TapCrate(0);
            session.TapCrate(1);
            session.SpawnWaiting(FirstBig(session).Id, 6);

            Assert.That(session.Shuffle(), Is.False);
            Assert.That(session.ActiveBasket(0).Coat, Is.EqualTo(Coat.Blue));
        }
    }
}
