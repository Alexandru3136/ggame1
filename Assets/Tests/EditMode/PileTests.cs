using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class PileTests
    {
        private const string Baskets = "R R R B B B|G G G R R R|Y Y Y G G G|B B B Y Y Y";

        [Test]
        public void EachCrateOpenedInAColumnBringsTheNextOneOutOfItsPile()
        {
            var session = new GameSession(LevelText.Parse(20, "R+ G+ B Y|R|G|B Y", Baskets), BeltLayout.Default);
            Assert.That(session.PileCount(0), Is.EqualTo(2));
            Assert.That(session.CrateColumn(0).Select(c => c.Coat), Is.EqualTo(new[] { Coat.Blue, Coat.Yellow }), "the pile is not on the board");

            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.PileCount(0), Is.EqualTo(1));
            Assert.That(session.CrateColumn(0).Select(c => c.Coat), Is.EqualTo(new[] { Coat.Green, Coat.Blue }), "out at the back");
            Assert.That(session.DrainEvents().Count(e => e.Type == GameEventType.CrateReleased && e.Column == 0), Is.EqualTo(1));

            Drain(session);
            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Opened));
            Assert.That(session.PileCount(0), Is.EqualTo(1), "a crate opened in another column leaves the pile");
            Assert.That(session.DrainEvents().Any(e => e.Type == GameEventType.CrateReleased), Is.False);
        }

        [Test]
        public void AnEmptiedColumnTakesItsNextCrateAtTheFront()
        {
            var session = new GameSession(LevelText.Parse(20, "R+ G+ B|R Y|G|B Y", Baskets), BeltLayout.Default);
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.FrontCrate(0).Coat, Is.EqualTo(Coat.Green));
            Assert.That(session.FrontCrate(0).Hidden, Is.False);
        }

        [Test]
        public void ThePileIsWrittenWithAPlus()
        {
            var level = LevelText.Parse(20, "R+ G+ B Y|R|G|B Y", Baskets);
            Assert.That(level.Crates[0].Take(2).All(c => c.Piled), Is.True);
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo("R+ G+ B Y|R|G|B Y"));
            Assert.That(() => LevelText.Parse(20, "B R+ G+ Y|R|G|B Y", Baskets), Throws.ArgumentException, "piled crates come first");
            Assert.That(() => LevelText.Parse(20, "R+ G+|B Y R|G|B Y", Baskets), Throws.ArgumentException, "a pile needs a crate in front");
        }

        [Test]
        public void TheBotWinsALevelWithPiles()
        {
            var level = LevelText.Parse(20, "R+ G+ B Y|R|G|B Y", Baskets);
            Assert.That(LevelBot.Play(level, BeltLayout.Default, 1, 0).Won, Is.True);
        }

        [Test]
        public void GeneratedPilesStandBehindColumnsAsDeepAsTheOthers()
        {
            var piled = 0;
            for (var level = 21; level <= 400; level++)
            {
                var p = DifficultyCurve.For(level);
                var cols = LevelGenerator.Generate(p, Rng.Seed(level, 0)).Crates;
                var piles = cols.Where(col => col.Any(s => s.Piled)).ToList();
                Assert.That(piles.Count, Is.EqualTo(p.Piles), $"level {level}");
                Assert.That(p.Piles > 0, Is.EqualTo(p.Pattern == LevelPattern.Piles), $"level {level}");
                foreach (var col in piles)
                {
                    var size = col.Count(s => s.Piled);
                    piled += size;
                    Assert.That(size, Is.InRange(1, LevelGenerator.MaxPile), $"level {level}");
                    Assert.That(col.Count - size, Is.InRange(cols.Except(piles).Min(c => c.Count) - 1, LevelGenerator.MaxDepth - 1), $"level {level}: no gap in front of the pile");
                    Assert.That(col.Where(s => s.Piled).Any(s => s.Hidden || s.Sleepy || s.Lock > 0), Is.False, $"level {level}");
                }
                Assert.That(cols.All(col => col.Count(s => !s.Piled) <= LevelGenerator.MaxDepth), Is.True, $"level {level}");
            }
            Assert.That(piled, Is.GreaterThanOrEqualTo(38 * DifficultyCurve.PatternPiles), "every pile holds a crate");
        }

        private static void Drain(GameSession session)
        {
            for (var i = 0; i < 500 && session.PendingCount > 0; i++) session.Tick();
        }
    }
}
