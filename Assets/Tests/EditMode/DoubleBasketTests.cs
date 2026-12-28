using System.Collections.Generic;
using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class DoubleBasketTests
    {
        // Red's two crates, 18 cats, fill one double basket and four plain ones; the double is the only red one in front.
        private const string Crates = "R|G|B R|Y";
        private const string Baskets = "R2 G B Y|G R R|B R Y|Y R G B";

        private static GameSession Start() =>
            new GameSession(LevelText.Parse(20, Crates, Baskets), BeltLayout.Default);

        [Test]
        public void ADoubleBasketTakesSixCatsAndCountsAsTwo()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That(level.Doubled[0][0], Is.True);
            Assert.That(LevelText.FormatBaskets(level), Is.EqualTo(Baskets));
            var basket = Start().ActiveBasket(0);
            Assert.That(basket.Double && basket.Holes == 2 * Basket.Size, Is.True);
            Assert.That(() => LevelText.Parse(20, Crates, "R G B Y|G R R|B R Y|Y R G B"), Throws.ArgumentException, "a double counts as two baskets");
        }

        [Test]
        public void ItClearsOnlyOnceItsSixHolesAreFull()
        {
            var session = Start();
            session.TapCrate(0);
            var holes = new System.Collections.Generic.List<int>();
            for (var t = 0; t < 400 && session.BasketColumn(0)[0].Double; t++)
            {
                session.Tick();
                foreach (var e in session.DrainEvents())
                {
                    if (e.Type == GameEventType.CatDropped && e.Column == 0) holes.Add(e.Hole);
                    if (e.Type == GameEventType.BasketCleared && e.Column == 0) Assert.That(e.Holes, Is.EqualTo(6));
                }
            }
            Assert.That(holes.Take(6), Is.EqualTo(Enumerable.Range(0, 6)), "the cats fill holes 0 to 5, then it goes");
            Assert.That(session.BasketColumn(0)[0].Double, Is.False);
        }

        [Test]
        public void ADoubleBasketPaysForTwo()
        {
            var plain = Economy.Reward(new GameEvent(GameEventType.BasketCleared, 0, combo: 2, holes: Basket.Size), LevelTier.Hard);
            Assert.That(plain, Is.EqualTo(Economy.BasketReward(2)));
            Assert.That(Economy.Reward(new GameEvent(GameEventType.BasketCleared, 0, combo: 2, holes: 2 * Basket.Size), LevelTier.Hard), Is.EqualTo(2 * plain));
        }

        [Test]
        public void ADoubleBasketIsNeverCovered()
        {
            Assert.That(() => new LevelData(20, new[] { new[] { new CrateSpec(Coat.Red) } }, new[] { new[] { Coat.Red, Coat.Red } },
                new[] { new[] { false, true } }, new[] { new[] { false, true } }), Throws.ArgumentException);
            Assert.That(() => LevelText.Parse(20, "R", "R R2?"), Throws.Exception);
        }

        [Test]
        public void TheBotAndTheFunnelWinALevelWithADoubleBasket()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That(LevelBot.Play(level, BeltLayout.Default, 1, 0).Won, Is.True);
            var driver = new MachineDriver(level, 1);
            for (var i = 0; i < 20000 && driver.Session.Status == GameStatus.Playing; i++)
            {
                if (driver.Session.PendingCount == 0)
                    for (var c = 0; c < driver.Session.CrateColumnCount; c++)
                        if (driver.Tap(c) == TapResult.Opened) break;
                driver.Advance(1 / 60f);
            }
            Assert.That(driver.Session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void HardLevelsFromSeventyFiveHaveDoubleBaskets()
        {
            for (var level = 21; level <= 400; level++)
            {
                var p = DifficultyCurve.For(level);
                var data = LevelGenerator.Generate(p, Rng.Seed(level, 0)); // LevelData checks the counts.
                var doubles = data.Doubled.Sum(col => col.Count(d => d));
                Assert.That(p.Doubles > 0, Is.EqualTo(level >= LevelPatterns.FirstDoubles && level % 10 == 5 && p.Pattern != LevelPattern.Pieces), $"level {level}");
                Assert.That(doubles, p.Doubles > 0 ? Is.InRange(1, p.Doubles) : Is.Zero, $"level {level}");
            }
            Assert.That(DifficultyCurve.For(75, LevelTier.Normal).Doubles, Is.Zero, "a level that falls back to another tier is plain");
        }

        [Test]
        public void TheBasketTutorialsPointAtTheBasketNearestTheFront()
        {
            var (shown, inSight) = (0, 0);
            var levels = Enumerable.Range(0, 401).AsParallel().AsOrdered().Select(n => n < 21 ? null : LevelCatalog.Get(n).Data).ToList();
            for (var level = 21; level <= 400; level++)
                foreach (var tutorial in new[] { Tutorial.CoveredBasket, Tutorial.DoubleBasket })
                {
                    var session = new GameSession(levels[level], BeltLayout.Default);
                    var hint = Tutorials.Due(session, level, new HashSet<Tutorial>(Tutorials.All.Where(t => t != tutorial)));
                    if (hint == null) continue;
                    shown++;
                    // The rows down to the first such basket of each column, a double one taking two, as on the screen.
                    var rows = Enumerable.Range(0, session.BasketColumnCount).Select(c => session.BasketColumn(c))
                        .Select(col => col.Any(b => Such(b, tutorial))
                            ? col.TakeWhile(b => !Such(b, tutorial)).Sum(b => b.Double ? 2 : 1) + (tutorial == Tutorial.DoubleBasket ? 2 : 1)
                            : int.MaxValue).ToList();
                    Assert.That(rows[hint.Value.Column], Is.EqualTo(rows.Min()), $"level {level}, {tutorial}");
                    if (rows.Min() <= MachineGeometry.BasketRowZ.Length) inSight++;
                }
            Assert.That(shown, Is.GreaterThan(20));
            Assert.That(inSight, Is.GreaterThan(20));
        }

        private static bool Such(Basket basket, Tutorial tutorial) => tutorial == Tutorial.DoubleBasket ? basket.Double : basket.Covered;
    }
}
