using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class LinkedTests
    {
        private const string Crates = "R|G|B|Y";
        private const string Baskets = "R&1 R R|G&1 G G|B B B|Y Y Y";

        private static GameSession Session(string baskets = Baskets) => new GameSession(LevelText.Parse(20, Crates, baskets), BeltLayout.Default);

        private static List<GameEvent> Run(GameSession session, int ticks)
        {
            var events = new List<GameEvent>();
            for (var t = 0; t < ticks && session.Status == GameStatus.Playing; t++)
            {
                session.Tick();
                events.AddRange(session.DrainEvents());
            }
            return events;
        }

        [Test]
        public void TheTokenReadsAndWritesBackAndThePairKnowEachOther()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            Assert.That(level.Linked.Select(col => col[0]), Is.EqualTo(new[] { 1, 1, 0, 0 }));
            Assert.That(level.Chained.SelectMany(col => col), Is.All.Zero);
            Assert.That(LevelText.FormatBaskets(level), Is.EqualTo(Baskets));
            var session = Session();
            var (left, right) = (session.BasketColumn(0)[0], session.BasketColumn(1)[0]);
            Assert.That((left.Partner, left.PartnerSide, right.Partner, right.PartnerSide), Is.EqualTo((right, 1, left, -1)));
        }

        [TestCase("R&1 R R|G G G|B B B|Y Y Y", "alone")]
        [TestCase("R&1 R R|G G G|B&1 B B|Y Y Y", "not neighbors")]
        [TestCase("R&1 R&1 R|G G G|B B B|Y Y Y", "in one column")]
        [TestCase("R&1 R R|G&1 G&2 G|B B&2 B|Y Y Y", "two pairs in a column")]
        public void ABrokenPairIsRefused(string baskets, string why) =>
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, Crates, baskets), why);

        [Test]
        public void AFullOneWaitsForItsPartnerAndTheyLeaveTogether()
        {
            var session = Session();
            var (left, right) = (session.BasketColumn(0)[0], session.BasketColumn(1)[0]);
            session.TapCrate(0);
            var before = Run(session, 300);
            Assert.That(left.IsFull, Is.True);
            Assert.That(session.ActiveBasket(0), Is.SameAs(left), "it waits, and takes no fourth cat");
            Assert.That(before.Any(e => e.Type == GameEventType.BasketCleared), Is.False);
            Assert.That(session.Belt.Count, Is.EqualTo(6), "the other red cats go round");

            session.TapCrate(1);
            var together = new List<int>();
            for (var t = 0; t < 300 && together.Count == 0; t++)
            {
                session.Tick();
                together = session.DrainEvents().Where(e => e.Type == GameEventType.BasketCleared).Select(e => e.Column).ToList();
            }
            Assert.That(right.IsFull, Is.True);
            Assert.That(together, Is.EqualTo(new[] { 0, 1 }), "in the same tick");
            Assert.That(session.BasketColumn(0).Contains(left) || session.BasketColumn(1).Contains(right), Is.False);
        }

        [Test]
        public void OneWaitsForAPartnerStillBehind()
        {
            var session = Session("R&1 R R|G G&1 G|B B B|Y Y Y");
            session.TapCrate(0);
            Run(session, 300);
            session.TapCrate(1);
            var cleared = Run(session, 600).Where(e => e.Type == GameEventType.BasketCleared).Select(e => e.Column).Take(3);
            Assert.That(cleared, Is.EqualTo(new[] { 1, 0, 1 }), "the plain green one first, then the pair");
        }

        [Test]
        public void TheMagnetFillsBothAndNeverAFullOne()
        {
            var session = Session();
            session.TapCrate(0);
            for (var t = 0; t < 40 && session.PendingCount > 0; t++) session.Tick();
            session.Magnet();
            Assert.That(session.BasketColumn(0)[0].Count, Is.EqualTo(3));
            Assert.That(session.CanMagnet, Is.False, "the full one wants no more");
            Assert.That(session.Magnet(), Is.Zero);
        }

        [Test]
        public void TheLevelIsWonWithTwoPairs()
        {
            var session = Session("R R&1 R|G G&1 G|B B B&2|Y Y Y&2");
            for (var c = 0; c < 4; c++)
            {
                session.TapCrate(c);
                Run(session, 400);
            }
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void ThePatternLinksOnePairSideBySide()
        {
            for (ulong seed = 1; seed <= 60; seed++)
            {
                var level = LevelGenerator.Generate(DifficultyCurve.For(LevelPatterns.FirstLinked), seed);
                var pair = level.Linked.SelectMany((col, c) => col.Select((n, k) => (n, c, k)).Where(x => x.n > 0)).ToList();
                Assert.That(pair.Count, Is.EqualTo(2 * DifficultyCurve.PatternLinked), $"seed {seed}");
                Assert.That(pair[1].c - pair[0].c, Is.EqualTo(1));
                Assert.That(pair[0].k, Is.EqualTo(pair[1].k).And.InRange(1, 2), "in sight, in one row");
            }
        }
    }
}
