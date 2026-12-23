namespace CatConveyor.Core
{
    /// <summary>
    /// The puppy on the belt (<see cref="LevelData.Puppy"/>): it sits in one pocket and rides along, so that pocket takes no
    /// cat, and gets off once enough baskets cleared. It is no cat: no basket, magnet or shuffle ever sees it.
    /// </summary>
    public sealed partial class GameSession
    {
        private int puppyPocket;

        /// <summary>Baskets still to clear before the puppy gets off; 0 when there is none on the belt.</summary>
        public int PuppyStay { get; private set; }

        /// <summary>The belt slot the puppy is at now, -1 for none.</summary>
        public int PuppySlot => PuppyStay > 0 ? Belt.SlotOf(puppyPocket) : -1;

        /// <summary>The places taken on the belt: its cats, and the puppy.</summary>
        public int Load => Belt.Count + (PuppyStay > 0 ? 1 : 0);

        // The last open pocket at the start, away from the neck, where the first cats come in.
        private void Seat(LevelData level)
        {
            PuppyStay = level.Puppy;
            puppyPocket = Capacity - 1;
        }

        // A basket cleared; with the last one it waited for, the puppy gets off and its pocket is free.
        private void CountPuppy()
        {
            if (PuppyStay == 0) return;
            var slot = PuppySlot;
            if (--PuppyStay == 0) events.Add(new GameEvent(GameEventType.PuppyLeft, slot: slot));
        }
    }
}
