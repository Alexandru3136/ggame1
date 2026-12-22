using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class PadlockTests
    {
        [Test]
        public void APadlockOpensAfterItsCratesAreOpenedElsewhere()
        {
            var session = new GameSession(LevelText.Parse(20, "R2|B|G|Y", "R R R|B B B|G G G|Y Y Y"), BeltLayout.Default);
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Locked));
            Assert.That(session.PendingCount, Is.Zero);

            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Opened));
            Assert.That(session.FrontCrate(0).Lock, Is.EqualTo(1));
            Assert.That(session.DrainEvents().Any(e => e.Type == GameEventType.CrateUnlocked), Is.False);
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Locked));

            Drain(session);
            Assert.That(session.TapCrate(2), Is.EqualTo(TapResult.Opened));
            Assert.That(session.FrontCrate(0).Lock, Is.Zero);
            Assert.That(session.DrainEvents().Count(e => e.Type == GameEventType.CrateUnlocked && e.Column == 0), Is.EqualTo(1));
            Drain(session);
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
        }

        [Test]
        public void TheBotWaitsForAPadlock()
        {
            var level = LevelText.Parse(20, "R2|B|G|Y", "R R R|B B B|G G G|Y Y Y");
            Assert.That(LevelBot.Play(level, BeltLayout.Default, 1, 0).Won, Is.True);
        }

        [Test]
        public void GeneratedPadlocksCanAlwaysOpen()
        {
            var locked = 0;
            for (var level = 21; level <= 400; level++)
            {
                var p = DifficultyCurve.For(level);
                var cols = LevelGenerator.Generate(p, Rng.Seed(level, 0)).Crates;
                var sleepy = cols.Select(c => c.Count > 0 && c[c.Count - 1].Sleepy).ToArray();
                var free = Enumerable.Range(0, cols.Count).Where(c => cols[c].Count == 0 || cols[c][cols[c].Count - 1].Lock == 0).Sum(c => cols[c].Count);
                for (var c = 0; c < cols.Count; c++)
                    for (var k = 0; k < cols[c].Count; k++)
                    {
                        var spec = cols[c][k];
                        if (spec.Lock == 0) continue;
                        locked++;
                        Assert.That(k, Is.EqualTo(cols[c].Count - 1), $"level {level}: a padlock behind the front");
                        Assert.That(spec.Lock, Is.InRange(LevelGenerator.MinLock, LevelGenerator.MaxLock), $"level {level}");
                        Assert.That(spec.Lock, Is.LessThanOrEqualTo(free), $"level {level}: more than the other columns can open");
                        Assert.That(spec.Sleepy || spec.Hidden, Is.False, $"level {level}");
                        Assert.That((c > 0 && sleepy[c - 1]) || (c + 1 < cols.Count && sleepy[c + 1]), Is.False, $"level {level}: next to a sleepy crate");
                    }
                Assert.That(cols.SelectMany(col => col).Any(s => s.Lock > 0), Is.EqualTo(p.Pattern == LevelPattern.Locks), $"level {level}");
            }
            // Padlocks rotate with the other patterns, rarer as more join: most of those asked for are placed.
            var asked = Enumerable.Range(21, 380).Count(n => DifficultyCurve.For(n).Pattern == LevelPattern.Locks) * DifficultyCurve.PatternLocks;
            Assert.That(locked, Is.GreaterThan(asked * 3 / 4), $"{locked} padlocks of {asked} asked");
        }

        [Test]
        public void APadlockIsWrittenAsItsDigit()
        {
            var level = LevelText.Parse(20, "R3|B|G|Y", "R R R|B B B|G G G|Y Y Y");
            Assert.That(level.Crates[0][0].Lock, Is.EqualTo(3));
            Assert.That(LevelText.FormatCrates(level), Is.EqualTo("R3|B|G|Y"));
            Assert.That(() => LevelText.Parse(20, "R0|B|G|Y", "R R R|B B B|G G G|Y Y Y"), Throws.InstanceOf<System.FormatException>());
        }

        private static void Drain(GameSession session)
        {
            for (var i = 0; i < 500 && session.PendingCount > 0; i++) session.Tick();
        }
    }
}
