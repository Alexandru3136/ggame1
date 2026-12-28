using System.Linq;
using CatConveyor.Core;

namespace CatConveyor.Core.Tests
{
    internal static class TestLevels
    {
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, System.Lazy<LevelData>> Built =
            new System.Collections.Concurrent.ConcurrentDictionary<int, System.Lazy<LevelData>>();

        /// <summary>A catalog level, built once for all the tests of a run: building takes nearly all their time.</summary>
        public static LevelData Catalog(int number) => Built.GetOrAdd(number, n => new System.Lazy<LevelData>(() => LevelCatalog.Get(n).Data)).Value;

        /// <summary>A crate column without the gaps of the board.</summary>
        public static System.Collections.Generic.List<CrateSpec> Shown(System.Collections.Generic.IReadOnlyList<CrateSpec> column) =>
            System.Linq.Enumerable.ToList(System.Linq.Enumerable.Where(column, s => !s.Wall));

        /// <summary>Level 12 from the mockup and docs/GDD.md.</summary>
        public static LevelData Level12() => LevelData.Parse(18,
            new[]
            {
                new[] { "B", "P", "R" },
                new[] { "R?", "Y?", "B" },
                new[] { "Y", "G", "P*" },
                new[] { "P", "R?", "Y" },
                new[] { "G", "B", "G" }
            },
            new[]
            {
                Fill("R", "P", "B", "G"),
                Fill("B", "Y", "R", "P"),
                Fill("Y", "G", "R", "B"),
                Fill("G", "P", "Y")
            });

        /// <summary>12-slot belt, one basket column dropping at slot 6.</summary>
        public static BeltLayout SmallLayout() => new BeltLayout(12, 0, new[] { 6 });

        /// <summary>One column: Blue crate behind a Red crate; baskets want Blue first.</summary>
        public static LevelData JamLevel(int capacity) => LevelData.Parse(capacity,
            new[] { new[] { "B", "R" } },
            new[] { Fill("B", "R") });

        /// <summary>Expands each coat into the baskets one crate of it fills.</summary>
        public static string[] Fill(params string[] coats) =>
            coats.SelectMany(c => Enumerable.Repeat(c, Basket.PerCrate)).ToArray();

        public static void TickUntil(GameSession session, System.Func<bool> done, int maxTicks = 500)
        {
            for (var i = 0; i < maxTicks && !done(); i++) session.Tick();
        }
    }
}
