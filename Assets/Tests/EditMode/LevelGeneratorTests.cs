using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class LevelGeneratorTests
    {
        private static LevelData Make(int level, int attempt = 0) =>
            LevelGenerator.Generate(DifficultyCurve.For(level), Rng.Seed(level, attempt));

        [Test]
        public void SameSeedSameLevel()
        {
            Assert.That(LevelText.FormatCrates(Make(77)), Is.EqualTo(LevelText.FormatCrates(Make(77))));
            Assert.That(LevelText.FormatBaskets(Make(77)), Is.EqualTo(LevelText.FormatBaskets(Make(77))));
            Assert.That(LevelText.FormatBaskets(Make(77, 1)), Is.Not.EqualTo(LevelText.FormatBaskets(Make(77))));
        }

        [Test]
        public void LevelsMatchTheirParams()
        {
            for (var level = 1; level <= 400; level++)
            {
                var p = DifficultyCurve.For(level);
                var data = Make(level); // LevelData's constructor already checks baskets = 3 x crates per coat.
                var specs = data.Crates.SelectMany(TestLevels.Shown).ToList();
                var gate = data.Crates.Select(col => col.Select((s, k) => s.Gate ? k : -1).Max()).ToList();
                var twice = data.Crates.SelectMany((col, c) => col.Take(Math.Max(0, gate[c]))).ToList(); // Behind a gate a crate counts as two.
                Assert.That(specs.Count + twice.Count, Is.EqualTo(p.Crates));
                Assert.That(specs.Select(s => s.Coat).Distinct().Count(), Is.EqualTo(p.Colors));
                Assert.That(data.Capacity, Is.EqualTo(p.Capacity));
                Assert.That(data.Board, Is.True);
                Assert.That(data.Crates.Count, Is.EqualTo(LevelBoards.Across(specs.Count(s => !s.Piled) + data.Crates.Sum(col => col.Count(s => s.Gate)))), $"level {level}");
                Assert.That(data.Baskets.Count, Is.EqualTo(BeltLayout.Default.DropSlots.Count));
                Assert.That(data.Crates.Max(c => c.Count(s => !s.Piled)), Is.LessThanOrEqualTo(LevelGenerator.MaxDepth), $"level {level}");
                Assert.That(data.Crates.Count(c => !c[c.Count - 1].Wall), Is.GreaterThanOrEqualTo(LevelBoards.LeastFront), $"level {level}");
                var counts = specs.Concat(twice).GroupBy(s => s.Coat).Select(g => g.Count()).ToList();
                Assert.That(counts.Max() - counts.Min(), Is.LessThanOrEqualTo(1), $"level {level} colors unbalanced");
            }
        }

        [Test]
        public void BoardsComeInManyShapes()
        {
            var shapes = Enumerable.Range(21, 200).Select(level => string.Join("|", Make(level).Crates.Select(col =>
                string.Concat(col.Where(s => !s.Piled).Select(s => s.Wall ? '.' : 'x'))))).ToList();
            Assert.That(shapes.Distinct().Count(), Is.GreaterThan(120));
            Assert.That(shapes.Count(s => s.Contains('.')), Is.GreaterThan(80), "with gaps");
        }

        [Test]
        public void ModifiersFollowPlacementRules()
        {
            for (var level = 1; level <= 400; level++)
            {
                var cols = Make(level).Crates; // The front of a column may be a gap.
                var sleepy = cols.Select(c => c.Count > 0 && c[c.Count - 1].Sleepy).ToArray();
                bool IsAwake(int c) => c >= 0 && c < cols.Count && cols[c].Count > 0 && !cols[c][cols[c].Count - 1].Wall && !sleepy[c];
                for (var c = 0; c < cols.Count; c++)
                {
                    for (var k = 0; k < cols[c].Count; k++)
                    {
                        var front = k == cols[c].Count - 1;
                        if (front) Assert.That(cols[c][k].Hidden, Is.False, $"level {level}: hidden front crate");
                        else Assert.That(cols[c][k].Sleepy, Is.False, $"level {level}: sleepy back crate");
                    }
                    if (sleepy[c] && c + 1 < cols.Count) Assert.That(sleepy[c + 1], Is.False, $"level {level}: sleepy neighbors");
                    if (sleepy[c]) Assert.That(IsAwake(c - 1) || IsAwake(c + 1) || cols[c].Count > 1 || cols.Any(x => x[x.Count - 1].Wall), Is.True, $"level {level}: no awake neighbor to wake column {c}");
                }
                Assert.That(Enumerable.Range(0, cols.Count).Count(IsAwake), Is.GreaterThan(0), $"level {level}: every column asleep");
            }
        }

        [Test]
        public void ZeroSpreadDealsEachCrateAcrossColumns()
        {
            var p = new LevelParams(LevelTier.Normal, 3, 9, 18, 0, 0, 0, 0.8, 1);
            var data = LevelGenerator.Generate(p, 5);
            var sequence = Enumerable.Range(0, data.Baskets.Max(b => b.Count))
                .SelectMany(row => data.Baskets.Where(b => row < b.Count).Select(b => b[row])).ToList();
            for (var i = 0; i < sequence.Count; i += Basket.PerCrate)
                Assert.That(sequence.Skip(i).Take(Basket.PerCrate).Distinct().Count(), Is.EqualTo(1));
        }
    }
}
