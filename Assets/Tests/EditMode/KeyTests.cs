using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class KeyTests
    {
        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        private static GameSession Start(string crates, string baskets) => new GameSession(LevelText.Parse(20, crates, baskets), BeltLayout.Default);

        private static void Play(GameSession session)
        {
            for (var t = 0; t < 20000 && session.Status == GameStatus.Playing; t++)
            {
                for (var c = 0; c < session.CrateColumnCount && session.PendingCount == 0; c++) session.TapCrate(c);
                session.Tick();
                session.DrainEvents();
            }
        }

        [Test]
        public void TheTokensReadAndWriteBack()
        {
            var level = LevelText.Parse(20, "R%|G|B|Y", "R R R|G G% G|B B B|Y Y Y");
            Assert.That(level.Crates[0][0].Key, Is.True);
            Assert.That(level.Locked[1], Is.EqualTo(new[] { false, true, false }));
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo("R%|G|B|Y"));
            Assert.That(LevelText.FormatBaskets(level), Is.EqualTo("R R R|G G% G|B B B|Y Y Y"));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "R%|G|B|Y", "R R R|G G G|B B B|Y Y Y"));
        }

        [Test]
        public void ALockedBasketTakesNoCatUntilItsKeyCrateOpens()
        {
            var session = Start("R%|G|B|Y", "R R R|G% G G|B B B|Y Y Y");
            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Opened));
            for (var t = 0; t < 200; t++) session.Tick();
            Assert.That(session.ActiveBasket(1).Count, Is.Zero);
            session.DrainEvents();
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.DrainEvents().Where(e => e.Type == GameEventType.BasketUnlocked).Select(e => e.Column), Is.EqualTo(new[] { 1 }));
            Assert.That(session.ActiveBasket(1).Locked, Is.False);
            Play(session);
            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void AKeyOpensThePadlockNearestTheFront()
        {
            var session = Start("R%|G%|B|Y", "R R R%|G G% G|B B B|Y Y Y");
            session.TapCrate(0);
            Assert.That(session.BasketColumn(1)[1].Locked, Is.False);
            Assert.That(session.BasketColumn(0)[2].Locked, Is.True);
        }

        [Test]
        public void WithEveryActiveBasketLockedThePadlocksFallOff()
        {
            var session = Start("R%|G%|B%|Y%", "R% R R|G% G G|B% B B|Y% Y Y");
            session.Tick();
            Assert.That(Enumerable.Range(0, 4).All(c => !session.ActiveBasket(c).Locked), Is.True);
            Assert.That(session.DrainEvents().Count(e => e.Type == GameEventType.BasketUnlocked), Is.EqualTo(4));
        }

        [Test]
        public void ALevelOfThePatternHasTwoKeysAndTwoPadlocksInSight()
        {
            for (var n = LevelPatterns.FirstKeys; n < LevelPatterns.FirstKeys + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Keys) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var keys = level.Crates.Select(TestLevels.Shown).SelectMany(col => col.Select((s, k) => (s, k, col.Count)).Where(x => x.s.Key)).ToList();
                var locked = level.Locked.SelectMany((col, c) => col.Select((l, k) => (l, c, k)).Where(b => b.l)).ToList();
                Assert.That(keys.Count, Is.EqualTo(DifficultyCurve.PatternKeys), $"level {n}");
                Assert.That(keys.All(x => x.k >= x.Count - 2 && !x.s.Hidden), Is.True, $"level {n}");
                Assert.That(locked.Count, Is.EqualTo(keys.Count), $"level {n}");
                Assert.That(locked.All(b => b.k >= 1 && b.k <= 2), Is.True, $"level {n}");
                Assert.That(locked.Select(b => b.c).Distinct().Count(), Is.EqualTo(locked.Count), $"one a column, level {n}");
            }
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G%|B|Y", "R R R|G G% G|B B B|Y Y Y"), BeltLayout.Default) { AutoSpawn = false };
            var hint = Tutorials.Due(session, LevelPatterns.FirstKeys, Tutorials.All.Where(t => t != Tutorial.KeyCrate).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.KeyCrate));
            Assert.That(hint.Value.Column, Is.EqualTo(1));
            Assert.That(Tutorials.Key(Tutorial.KeyCrate), Is.EqualTo("key_crate"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.KeyCrate), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.RainbowBasket)));
                Assert.That(Texts.TutorialBody(Tutorial.KeyCrate), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.RainbowBasket)));
            }
        }
    }
}
