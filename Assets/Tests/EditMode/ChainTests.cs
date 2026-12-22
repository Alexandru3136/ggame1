using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class ChainTests
    {
        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        // Plays the level to its end, opening every crate it can; returns the events.
        private static List<GameEvent> Play(GameSession session, Action check = null)
        {
            var events = new List<GameEvent>();
            for (var t = 0; t < 20000 && session.Status == GameStatus.Playing; t++)
            {
                for (var c = 0; c < session.CrateColumnCount && session.PendingCount == 0; c++) session.TapCrate(c);
                session.Tick();
                events.AddRange(session.DrainEvents());
                check?.Invoke();
            }
            return events;
        }

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, "R|G|B|Y", "R R R|G B=2 B|G2 B|Y Y Y");
            Assert.That(level.Chained[1], Is.EqualTo(new[] { 0, 2, 0 }));
            Assert.That(level.Doubled[2], Is.EqualTo(new[] { true, false }));
            Assert.That(LevelText.FormatBaskets(level), Is.EqualTo("R R R|G B=2 B|G2 B|Y Y Y"));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "R|G|B|Y", "R=2 R R|G B B|G G B|Y Y Y"), "never the active basket");
            Assert.Throws<FormatException>(() => LevelText.Parse(20, "R|G|B|Y", "R R R|G B=0 B|G G B|Y Y Y"));
        }

        [Test]
        public void AChainedBasketAtTheFrontTakesNoCatsUntilOtherBasketsFill()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B|Y", "R R G|R B=2 B|G G B|Y Y Y"), BeltLayout.Default);
            var chains = new List<int>();
            var events = Play(session, () =>
            {
                var active = session.ActiveBasket(1);
                if (active != null && (chains.Count == 0 || chains[chains.Count - 1] != active.Chain)) chains.Add(active.Chain);
                if (active != null && active.Chain > 0) Assert.That(active.Count, Is.Zero, "a chained basket takes no cats");
            });
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(chains, Is.EqualTo(new[] { 0, 2, 1, 0 }));
            Assert.That(events.Count(e => e.Type == GameEventType.BasketChainChanged && e.Column == 1), Is.EqualTo(2));
        }

        [Test]
        public void TheChainsFallOffWhenNoOtherBasketCanFill()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B|Y", "R R R|B B=9 B|G G G|Y Y Y"), BeltLayout.Default);
            var chains = new List<int>();
            Play(session, () =>
            {
                var active = session.ActiveBasket(1);
                if (active != null && (chains.Count == 0 || chains[chains.Count - 1] != active.Chain)) chains.Add(active.Chain);
            });
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(chains, Does.Contain(9));
            Assert.That(chains.Zip(chains.Skip(1), (a, b) => a > 1 && b == 0).Any(x => x), Is.True, "the chain fell off at once");
        }

        [Test]
        public void ALevelOfThePatternChainsTwoBasketsInSight()
        {
            for (var n = LevelPatterns.FirstChains; n < LevelPatterns.FirstChains + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Chains) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var chained = level.Chained.SelectMany((col, c) => col.Select((x, k) => (x, k)).Where(b => b.x > 0)).ToList();
                Assert.That(chained.Count, Is.EqualTo(DifficultyCurve.PatternChains), $"level {n}");
                Assert.That(chained.All(b => b.x == DifficultyCurve.ChainLength && b.k >= 1 && b.k <= 2), Is.True, $"level {n}");
                Assert.That(level.Chained.Count(col => col.Any(x => x > 0)), Is.EqualTo(chained.Count), $"one a column, level {n}");
            }
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B|Y", "R R R|G B=2 B|G G B|Y Y Y"), BeltLayout.Default) { AutoSpawn = false };
            var hint = Tutorials.Due(session, LevelPatterns.FirstChains, Tutorials.All.Where(t => t != Tutorial.ChainedBasket).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.ChainedBasket));
            Assert.That(hint.Value.Column, Is.EqualTo(1));
            Assert.That(Tutorials.Key(Tutorial.ChainedBasket), Is.EqualTo("chained_basket"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.ChainedBasket), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.FullBelt)));
                Assert.That(Texts.TutorialBody(Tutorial.ChainedBasket), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.FullBelt)));
            }
        }
    }
}
