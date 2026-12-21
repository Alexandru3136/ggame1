namespace CatConveyor.Core
{
    public enum GameEventType
    {
        CrateOpened,
        CrateRevealed,
        CrateWoke,
        CrateUnlocked,
        /// <summary>A crate came out of its column's pile, at the back.</summary>
        CrateReleased,
        CatSpawned,
        CatDropped,
        BasketCleared,
        /// <summary>A covered basket became the active one and shows its color.</summary>
        BasketUncovered,
        /// <summary>A tap cracked a frozen front crate's ice; the next tap opens it.</summary>
        CrateThawed,
        Won,
        Lost
    }

    /// <summary>Something the presentation layer should animate. Unused fields are -1 or null.</summary>
    public readonly struct GameEvent
    {
        public GameEvent(GameEventType type, int column = -1, int slot = -1, Cat cat = null, int combo = 0)
        {
            Type = type;
            Column = column;
            Slot = slot;
            Cat = cat;
            Combo = combo;
        }

        public GameEventType Type { get; }
        public int Column { get; }
        public int Slot { get; }
        public Cat Cat { get; }
        public int Combo { get; }
    }
}
