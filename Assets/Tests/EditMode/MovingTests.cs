using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class MovingTests
    {
        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        private static GameSession Start(string baskets) => new GameSession(LevelText.Parse(20, "R|G|B|Y", baskets), BeltLayout.Default);

        // Ticks, opening crates in order, until the first basket clears; returns the events of that tick.
        private static IReadOnlyList<GameEvent> FirstClear(GameSession session)
        {
            for (var t = 0; t < 20000 && session.Status == GameStatus.Playing; t++)
            {
                for (var c = 0; c < session.CrateColumnCount && session.PendingCount == 0; c++) session.TapCrate(c);
                session.Tick();
                var events = session.DrainEvents().ToList();
                if (events.Any(e => e.Type == GameEventType.BasketCleared)) return events;
            }
            return new List<GameEvent>();
        }

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, "R|G|B|Y", "R R R|G B> B|G B< G|Y Y Y");
            Assert.That(level.Moving[1], Is.EqualTo(new[] { 0, 1, 0 }));
            Assert.That(level.Moving[2], Is.EqualTo(new[] { 0, -1, 0 }));
            Assert.That(LevelText.FormatBaskets(level), Is.EqualTo("R R R|G B> B|G B< G|Y Y Y"));
            Assert.Throws<FormatException>(() => LevelText.Parse(20, "R|G|B|Y", "R R R|G B~ B|G B G|Y Y Y"));
        }

        [Test]
        public void ABasketClearedElsewhereMovesItOneColumnItsWay()
        {
            var session = Start("R R R|B> G G|G B B|Y Y Y");
            var mover = session.ActiveBasket(1);
            var events = FirstClear(session);
            Assert.That(events.First(e => e.Type == GameEventType.BasketCleared).Column, Is.EqualTo(0));
            Assert.That(events.Where(e => e.Type == GameEventType.BasketMoved).Select(e => (e.Column, e.Slot)), Is.EqualTo(new[] { (1, 2) }));
            Assert.That(session.ActiveBasket(2), Is.SameAs(mover));
            Assert.That(session.ActiveBasket(1).Coat, Is.EqualTo(Coat.Green));
            for (var t = 0; t < 20000 && session.Status == GameStatus.Playing; t++)
            {
                for (var c = 0; c < session.CrateColumnCount && session.PendingCount == 0; c++) session.TapCrate(c);
                session.Tick();
            }
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void AtTheEdgeItTurnsBack()
        {
            var session = Start("R R R|G G G|B B B|Y> Y Y");
            var mover = session.ActiveBasket(3);
            FirstClear(session);
            Assert.That(session.ActiveBasket(2), Is.SameAs(mover));
            Assert.That(mover.Way, Is.EqualTo(-1));
        }

        [Test]
        public void ALevelOfThePatternHasTwoMovingBasketsInSight()
        {
            for (var n = LevelPatterns.FirstMovers; n < LevelPatterns.FirstMovers + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Movers) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var moving = level.Moving.SelectMany((col, c) => col.Select((w, k) => (w, c, k)).Where(b => b.w != 0)).ToList();
                Assert.That(moving.Count, Is.EqualTo(DifficultyCurve.PatternMovers), $"level {n}");
                Assert.That(moving.All(b => b.k >= 1 && b.k <= 2), Is.True, $"level {n}");
                Assert.That(moving.Select(b => b.c).Distinct().Count(), Is.EqualTo(moving.Count), $"one a column, level {n}");
                Assert.That(moving.All(b => (b.c > 0 || b.w == 1) && (b.c < level.Baskets.Count - 1 || b.w == -1)), Is.True, $"inwards, level {n}");
            }
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B|Y", "R R R|G B> B|G G B|Y Y Y"), BeltLayout.Default) { AutoSpawn = false };
            var hint = Tutorials.Due(session, LevelPatterns.FirstMovers, Tutorials.All.Where(t => t != Tutorial.MovingBasket).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.MovingBasket));
            Assert.That(hint.Value.Column, Is.EqualTo(1));
            Assert.That(Tutorials.Key(Tutorial.MovingBasket), Is.EqualTo("moving_basket"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.MovingBasket), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.FullBelt)));
                Assert.That(Texts.TutorialBody(Tutorial.MovingBasket), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.FullBelt)));
            }
        }
    }
}
