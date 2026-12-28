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
        /// <summary>An active basket's chain counted down or fell off (<see cref="Basket.Chain"/>).</summary>
        BasketChainChanged,
        /// <summary>A moving basket swapped places with the active basket of <see cref="GameEvent.Slot"/>'s column (<see cref="Basket.Way"/>).</summary>
        BasketMoved,
        /// <summary>A key crate opened the padlock of a basket in <see cref="GameEvent.Column"/> (<see cref="Basket.Locked"/>).</summary>
        BasketUnlocked,
        /// <summary>Blinking baskets shut or opened (<see cref="Basket.Shut"/>).</summary>
        BasketBlinked,
        /// <summary>A turn crate opened: the belt runs the other way round (<see cref="Belt.Reversed"/>).</summary>
        BeltReversed,
        /// <summary>An empty color basket took the next color (<see cref="Basket.Shift"/>).</summary>
        BasketShifted,
        /// <summary>The glass on a front crate broke (<see cref="CrateSpec.Glass"/>): a tap opens it now.</summary>
        GlassBroken,
        /// <summary>A front clock crate counted down (<see cref="CrateSpec.Clock"/>).</summary>
        ClockChanged,
        /// <summary>An impatient basket (<see cref="Basket.Patience"/>) lost a step of its patience, went to the back or got its first cat.</summary>
        BasketWaited,
        /// <summary>The puppy got off the belt at <see cref="GameEvent.Slot"/> (<see cref="GameSession.PuppyStay"/>).</summary>
        PuppyLeft,
        /// <summary>A tap cracked a frozen front crate's ice; the next tap opens it.</summary>
        CrateThawed,
        /// <summary>A front crate's fuse burned a step, or a Continue lit it again (<see cref="GameSession.FuseRelight"/>).</summary>
        FuseChanged,
        /// <summary>A front chameleon crate took the color of the next one (<see cref="CrateSpec.Chameleon"/>).</summary>
        CrateRecolored,
        /// <summary>A crate opened beside a wooden crate (<see cref="CrateSpec.Box"/>), number <see cref="GameEvent.Column"/>, which has <see cref="GameEvent.Slot"/> left to take; at 0 it bursts.</summary>
        BoxHit,
        Won,
        Lost
    }

    /// <summary>Something the presentation layer should animate. Unused fields are -1 or null.</summary>
    public readonly struct GameEvent
    {
        public GameEvent(GameEventType type, int column = -1, int slot = -1, Cat cat = null, int combo = 0, int hole = -1, int holes = 0,
            Coat? color = null, bool special = false, Basket basket = null, bool sack = false)
        {
            Sack = sack;
            Basket = basket;
            Color = color;
            Special = special;
            Hole = hole;
            Holes = holes;
            Type = type;
            Column = column;
            Slot = slot;
            Cat = cat;
            Combo = combo;
        }

        public GameEventType Type { get; }
        public int Column { get; }
        /// <summary>The belt slot; BasketMoved: the other column.</summary>
        public int Slot { get; }
        public Cat Cat { get; }
        public int Combo { get; }
        /// <summary>CatDropped: the hole of the basket the cat lands in, from 0.</summary>
        public int Hole { get; }
        /// <summary>CatDropped: the basket it went into, not always the active one; BasketCleared: the one that left.</summary>
        public Basket Basket { get; }
        /// <summary>BasketCleared: the cats the cleared basket held (6 for a full double one).</summary>
        public int Holes { get; }
        /// <summary>BasketCleared: the cleared basket's color; null for a rainbow one.</summary>
        public Coat? Color { get; }
        /// <summary>CrateOpened: the crate was special: sleepy, padlocked, frozen, tied, a chameleon or with a fuse (<see cref="Crate.Special"/>).</summary>
        public bool Special { get; }
        /// <summary>CrateOpened: the crate was in a sack (<see cref="Crate.Sack"/>).</summary>
        public bool Sack { get; }
    }
}
