using CatConveyor.Core;

namespace CatConveyor.Core.Tests
{
    internal static class TestLevels
    {
        /// <summary>Level 12 from the mockup and docs/GDD.md.</summary>
        public static LevelData Level12() => LevelData.Parse(12,
            new[]
            {
                new[] { "S", "P", "G" },
                new[] { "G?", "W?", "S" },
                new[] { "W", "B", "P*" },
                new[] { "P", "G?", "W" },
                new[] { "B", "S", "B" }
            },
            new[]
            {
                new[] { "G", "P", "S", "B" },
                new[] { "S", "W", "G", "P" },
                new[] { "W", "B", "G", "S" },
                new[] { "B", "P", "W" }
            });

        /// <summary>8-slot belt, one basket column dropping at slot 4.</summary>
        public static BeltLayout SmallLayout() => new BeltLayout(8, 0, new[] { 4 });

        /// <summary>One column: Smoke crate behind a Ginger crate; baskets want Smoke first.</summary>
        public static LevelData JamLevel(int capacity) => LevelData.Parse(capacity,
            new[] { new[] { "S", "G" } },
            new[] { new[] { "S", "G" } });

        public static void TickUntil(GameSession session, System.Func<bool> done, int maxTicks = 500)
        {
            for (var i = 0; i < maxTicks && !done(); i++) session.Tick();
        }
    }
}
