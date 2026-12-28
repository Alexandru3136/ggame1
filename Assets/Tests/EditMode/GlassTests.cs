using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class GlassTests
    {
        private const string Baskets = "R R R|G G G|B B B|Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        // Lets the funnel empty before the next tap.
        private static TapResult Tap(GameSession session, int column)
        {
            for (var t = 0; t < 500 && session.PendingCount > 0; t++) session.Tick();
            return session.TapCrate(column);
        }

        [Test]
        public void TheTokenReadsAndWritesBack()
        {
            var level = LevelText.Parse(20, "R$|G|B|Y", Baskets);
            Assert.That(level.Crates[0][0].Glass, Is.True);
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo("R$|G|B|Y"));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, "R$ R", "R R R R R R"), "it needs a column beside it");
        }

        [Test]
        public void ATapDoesNothingUntilACrateOpensNextToIt()
        {
            var session = new GameSession(LevelText.Parse(20, "R$|G|B|Y", Baskets), BeltLayout.Default);
            Assert.That(Tap(session, 0), Is.EqualTo(TapResult.Locked));
            Assert.That(Tap(session, 2), Is.EqualTo(TapResult.Opened));
            Assert.That(session.FrontCrate(0).Glass, Is.True, "column 2 is not next to it");
            session.DrainEvents();
            Assert.That(Tap(session, 1), Is.EqualTo(TapResult.Opened));
            Assert.That(session.FrontCrate(0).Glass, Is.False);
            Assert.That(session.DrainEvents().Any(e => e.Type == GameEventType.GlassBroken && e.Column == 0), Is.True);
            Assert.That(Tap(session, 0), Is.EqualTo(TapResult.Opened));
        }

        [Test]
        public void ItBreaksWhenNoCrateIsLeftNextToIt()
        {
            var session = new GameSession(LevelText.Parse(20, "R$ R|G", "R R|R R|R R|G G G"), BeltLayout.Default);
            Assert.That(Tap(session, 1), Is.EqualTo(TapResult.Opened));
            Assert.That(Tap(session, 0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.FrontCrate(0).Glass, Is.False, "no crate is left beside it to break it");
            Assert.That(Tap(session, 0), Is.EqualTo(TapResult.Opened));
        }

        [Test]
        public void GeneratedLevelsPutItInSight()
        {
            var seen = 0;
            for (var n = LevelPatterns.FirstGlass; n < LevelPatterns.FirstGlass + 100; n++)
            {
                var p = DifficultyCurve.For(n);
                if (p.Pattern != LevelPattern.Glass) continue;
                var level = LevelGenerator.Generate(p, (ulong)n);
                var spots = level.Crates.Select(TestLevels.Shown).SelectMany(col => col.Select((s, k) => (s, k, col.Count)).Where(x => x.s.Glass)).ToList();
                Assert.That(spots.Count, Is.EqualTo(DifficultyCurve.PatternGlass), $"level {n}");
                Assert.That(spots.All(x => x.k >= x.Count - 2), Is.True, $"level {n}");
                seen++;
            }
            Assert.That(seen, Is.GreaterThan(0));
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var session = new GameSession(LevelText.Parse(20, "R|G$|B|Y", Baskets), BeltLayout.Default);
            var hint = Tutorials.Due(session, LevelPatterns.FirstGlass, Tutorials.All.Where(t => t != Tutorial.GlassCrate).ToHashSet());
            Assert.That(hint?.Tutorial, Is.EqualTo(Tutorial.GlassCrate));
            Assert.That(hint.Value.Column, Is.EqualTo(1));
            Assert.That(Tutorials.Key(Tutorial.GlassCrate), Is.EqualTo("glass_crate"));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.GlassCrate), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.FrozenCrate)));
                Assert.That(Texts.TutorialBody(Tutorial.GlassCrate), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.FrozenCrate)));
            }
        }
    }
}
