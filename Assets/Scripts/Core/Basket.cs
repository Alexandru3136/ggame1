namespace CatConveyor.Core
{
    public sealed class Basket
    {
        /// <summary>The holes of a basket; a double one has twice as many.</summary>
        public const int Size = 3;

        /// <summary>Baskets one crate fills.</summary>
        public const int PerCrate = Crate.CatCount / Size;

        public Basket(Coat coat, bool isDouble = false, bool rainbow = false)
        {
            Coat = coat;
            Double = isDouble || rainbow;
            Rainbow = rainbow;
        }

        /// <summary>Its color; a color basket's (<see cref="Shift"/>) moves on while it is empty.</summary>
        public Coat Coat { get; internal set; }
        /// <summary>Under a lid: its color stays unseen until it becomes the active basket.</summary>
        public bool Covered { get; internal set; }
        /// <summary>Two baskets in one: twice the holes, two rows of the column.</summary>
        public bool Double { get; }
        /// <summary>
        /// Baskets still to fill in other columns before this one takes cats, counted while it is the active one; 0 when it
        /// has no chain. When no active basket is left without a chain, the chains fall off (GameSession.Unchain).
        /// </summary>
        public int Chain { get; internal set; }
        /// <summary>
        /// Where a moving basket goes next, 1 right or -1 left; 0 for one that stays. While it is the active basket, each basket
        /// cleared in another column swaps it with the active basket of the next column that way (GameSession.MoveBaskets).
        /// </summary>
        public int Way { get; internal set; }
        /// <summary>
        /// A rainbow basket, as big as a double one: it takes a cat of any color that no active basket of its own color
        /// takes now; its <see cref="Coat"/> means nothing. A level with one ends a basket short of cats as it is (GameSession.Done).
        /// </summary>
        public bool Rainbow { get; }
        /// <summary>Under a padlock: it takes no cat until a key crate opens (GameSession.Unlock).</summary>
        public bool Locked { get; internal set; }
        /// <summary>A blinking basket: each tap that opens crates shuts it if open and opens it if shut (GameSession.Blink).</summary>
        public bool Blink { get; internal set; }
        /// <summary>A blinking basket, shut for now: it takes no cat until the next tap that opens crates.</summary>
        public bool Shut { get; internal set; }
        /// <summary>
        /// A color basket: while it is empty, each crate opened gives it the next color of its level (GameSession.Shift); its
        /// first cat fixes the color. A level with one ends a basket short of cats as it is, as with a rainbow one.
        /// </summary>
        public bool Shift { get; internal set; }
        /// <summary>
        /// An impatient basket: the taps that open crates it still waits for its first cat as the active one, before it goes
        /// to the back of its column (GameSession.Hurry); 0 for any other basket.
        /// </summary>
        public int Patience { get; internal set; }
        public int Holes => Double ? 2 * Size : Size;
        public int Count { get; internal set; }
        public bool IsFull => Count >= Holes;
    }
}
