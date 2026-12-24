using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class EconomyTests
    {
        [Test]
        public void AContinueCostsMoreEachTimeInALevel()
        {
            Assert.That(Enumerable.Range(0, 5).Select(Economy.ContinueCost), Is.EqualTo(new[] { 250, 500, 1000, 1000, 1000 }));
            Assert.That(Economy.ContinueCost(-1), Is.EqualTo(250));
            Assert.That(Economy.ContinueCost(0), Is.GreaterThan(Economy.AddSlotsCost), "saving a lost level costs more than the same slots in play");
            Assert.That(Economy.ContinueCost(0), Is.LessThanOrEqualTo(Economy.WinReward(LevelTier.Normal) * 3), "a normal level's pay comes close to the first one");
        }

        [Test]
        public void WalletNeverGoesNegative()
        {
            var wallet = new Wallet(100);
            Assert.That(wallet.TrySpend(150), Is.False);
            Assert.That(wallet.Coins, Is.EqualTo(100));
            Assert.That(wallet.TrySpend(100), Is.True);
            Assert.That(wallet.Coins, Is.Zero);
            Assert.That(new Wallet(-5).Coins, Is.Zero);
            Assert.That(new Wallet().Coins, Is.EqualTo(Economy.StartCoins));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => wallet.Add(-1));
        }

        [Test]
        public void BoostersHaveTheAgreedPricesAndAnalyticsNames()
        {
            Assert.That(Economy.Cost(Booster.AddSlots), Is.EqualTo(150));
            Assert.That(Economy.Cost(Booster.Magnet), Is.EqualTo(200));
            Assert.That(Economy.Cost(Booster.Shuffle), Is.EqualTo(100));
            Assert.That(new[] { Booster.AddSlots, Booster.Magnet, Booster.Shuffle }.Select(Economy.Name),
                Is.EqualTo(new[] { "add_slots", "magnet", "shuffle" }));
        }

        [Test]
        public void BasketPaysMoreWithTheComboUpToACap()
        {
            Assert.That(new[] { 1, 2, 3, 4, 5, 20 }.Select(Economy.BasketReward), Is.EqualTo(new[] { 2, 3, 3, 3, 3, 3 }));
        }

        [Test]
        public void WinPaysMoreOnSpikes()
        {
            Assert.That(Economy.WinReward(LevelTier.Normal), Is.EqualTo(100));
            Assert.That(Economy.WinReward(LevelTier.Relief), Is.EqualTo(100));
            Assert.That(Economy.WinReward(LevelTier.Hard), Is.EqualTo(200));
            Assert.That(Economy.WinReward(LevelTier.SuperHard), Is.EqualTo(300));
        }

        [Test]
        public void AWonLevelPaysEveryBasketByItsComboPlusTheWin()
        {
            var events = PlayLevel12();
            var cleared = events.Where(e => e.Type == GameEventType.BasketCleared).ToList();
            Assert.That(events.Any(e => e.Type == GameEventType.Won), Is.True);
            Assert.That(cleared.Count, Is.EqualTo(45));

            var paid = events.Sum(e => Economy.Reward(e, LevelTier.Normal));

            Assert.That(paid, Is.EqualTo(cleared.Sum(e => System.Math.Min(3, 1 + e.Combo)) + 100));
            Assert.That(paid, Is.InRange(200, 250), "15 crates pay about 230 coins; the 20 to 26 of later normal levels 280-330");
            Assert.That(events.Where(e => e.Type != GameEventType.BasketCleared && e.Type != GameEventType.Won)
                .All(e => Economy.Reward(e, LevelTier.Normal) == 0), Is.True);
        }

        [Test]
        public void PurseHoldsBasketCoinsUntilTheWinThenPaysThemAll()
        {
            var events = PlayLevel12();
            var purse = new LevelPurse(LevelTier.Hard);
            var paid = events.Select(purse.Take).ToList();
            var won = events.FindIndex(e => e.Type == GameEventType.Won);

            Assert.That(paid.Take(won).All(c => c == 0), Is.True, "nothing is paid before the win");
            Assert.That(paid[won], Is.EqualTo(events.Sum(e => Economy.Reward(e, LevelTier.Hard))));
            Assert.That(purse.Pending, Is.Zero);
        }

        [Test]
        public void LostLevelPaysNothing()
        {
            var session = ClearRedThenJamOnGreen();
            var purse = new LevelPurse(LevelTier.Normal);
            var events = session.DrainEvents();

            Assert.That(session.Status, Is.EqualTo(GameStatus.Lost));
            Assert.That(events.Any(e => e.Type == GameEventType.BasketCleared), Is.True, "baskets cleared before the jam");
            Assert.That(events.Sum(purse.Take), Is.Zero);
            Assert.That(purse.Pending, Is.Positive, "the purse waits for a Continue");
        }

        [Test]
        public void ContinueThatWinsPaysTheBasketsFromBeforeTheLoss()
        {
            var session = ClearRedThenJamOnGreen();
            var purse = new LevelPurse(LevelTier.Normal);
            var beforeLoss = session.DrainEvents();
            Assert.That(beforeLoss.Sum(purse.Take), Is.Zero);
            var held = purse.Pending;
            Assert.That(held, Is.Positive);

            session.Continue();
            session.TapCrate(0);
            TestLevels.TickUntil(session, () => session.Status != GameStatus.Playing);
            var afterContinue = session.DrainEvents();

            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(afterContinue.Sum(purse.Take),
                Is.EqualTo(held + afterContinue.Sum(e => Economy.Reward(e, LevelTier.Normal))));
        }

        [Test]
        public void CapsulePurchaseSpendsAndRefundsDuplicates()
        {
            var collection = new Collection();
            var poor = new Wallet(100000, Capsule.Cost - 1);
            Assert.That(Capsule.Buy(poor, collection, new Rng(1)), Is.Null, "coins do not count");
            Assert.That((poor.Coins, poor.Yarn), Is.EqualTo((100000, Capsule.Cost - 1)));
            Assert.That(collection.Owned.Count, Is.EqualTo(5));

            var wallet = new Wallet(0, 40 * Capsule.Cost);
            var rng = new Rng(7);
            for (var i = 0; i < 40; i++)
            {
                var (coins, yarn) = (wallet.Coins, wallet.Yarn);
                var result = Capsule.Buy(wallet, collection, rng).Value;
                Assert.That((wallet.Coins, wallet.Yarn), Is.EqualTo((coins + result.Coins, yarn - Capsule.Cost)));
                Assert.That(result.Coins, Is.EqualTo(result.IsNew ? 0 : Breeds.DuplicateCoins(result.Breed.Rarity)));
            }
            Assert.That(wallet.Yarn, Is.Zero);
        }

        [Test]
        public void WonLevelsGiveYarnAndTheFirstOneCompletesACapsule()
        {
            var wallet = new Wallet();
            Assert.That(wallet.Yarn, Is.LessThan(Capsule.Cost));
            Assert.That(wallet.WinYarn(LevelTier.Normal), Is.EqualTo(1));
            Assert.That(wallet.Yarn, Is.EqualTo(Capsule.Cost));
            Assert.That(new[] { LevelTier.Hard, LevelTier.SuperHard }.Select(wallet.WinYarn), Is.EqualTo(new[] { 2, 3 }));
            Assert.That(wallet.TrySpendYarn(-1), Is.False);
        }

        [Test]
        public void FreeCapsuleCostsNothingAndRefundsDuplicates()
        {
            var collection = new Collection();
            var wallet = new Wallet(0);
            var rng = new Rng(11);
            for (var i = 0; i < 40; i++)
            {
                var before = wallet.Coins;
                var result = Capsule.OpenFree(wallet, collection, rng);
                Assert.That(wallet.Coins, Is.EqualTo(before + result.Coins));
            }
            Assert.That(wallet.Coins, Is.Positive, "40 capsules bring duplicates");
        }

        // Red baskets clear, then the green crate jams a 6-slot belt while the baskets want blue.
        private static GameSession ClearRedThenJamOnGreen()
        {
            var level = LevelData.Parse(6, new[] { new[] { "B", "G", "R" } }, new[] { TestLevels.Fill("R", "B", "G") });
            var session = new GameSession(level, TestLevels.SmallLayout());
            session.TapCrate(0);
            TestLevels.TickUntil(session, () => session.PendingCount == 0 && session.Belt.Count == 0);
            session.TapCrate(0);
            TestLevels.TickUntil(session, () => session.Status != GameStatus.Playing);
            return session;
        }

        // Level 12 with a greedy player, keeping every event the session produced.
        private static List<GameEvent> PlayLevel12()
        {
            var session = new GameSession(TestLevels.Level12(), BeltLayout.Default);
            var events = new List<GameEvent>();
            for (var tick = 0; tick < 3000 && session.Status == GameStatus.Playing; tick++)
            {
                if (session.PendingCount == 0 && session.Belt.Count + Crate.CatCount <= session.Capacity)
                {
                    var wanted = Enumerable.Range(0, session.BasketColumnCount).Select(session.ActiveBasket)
                        .Where(b => b != null).Select(b => b.Coat).ToList();
                    var crate = Enumerable.Range(0, session.CrateColumnCount)
                        .Where(c => session.FrontCrate(c) != null && !session.FrontCrate(c).Sleepy)
                        .OrderByDescending(c => wanted.Contains(session.FrontCrate(c).Coat)).Cast<int?>().FirstOrDefault() ?? -1;
                    if (crate >= 0) session.TapCrate(crate);
                }
                session.Tick();
                events.AddRange(session.DrainEvents());
            }
            return events;
        }
    }
}
