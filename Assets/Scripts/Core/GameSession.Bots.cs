using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>What keeps the thousands of games a level's making plays (<see cref="LevelBot"/>) from leaving garbage.</summary>
    public sealed partial class GameSession
    {
        /// <summary>Clears the events without a copy, for games played by bots by the thousand; true if a cat had dropped.</summary>
        internal bool ForgetEvents()
        {
            var dropped = false;
            foreach (var e in events) dropped |= e.Type == GameEventType.CatDropped;
            events.Clear();
            return dropped;
        }

        // A loop, as it runs on every tick, and a level's making plays thousands of games beside the one on screen.
        private static bool AllEmpty<T>(List<List<T>> columns)
        {
            foreach (var column in columns)
                if (column.Count > 0) return false;
            return true;
        }
    }
}
