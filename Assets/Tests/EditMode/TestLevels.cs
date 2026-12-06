using System.Linq;
using CatConveyor.Core;

namespace CatConveyor.Core.Tests
{
    internal static class TestLevels
    {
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
