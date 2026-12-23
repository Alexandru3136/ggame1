using System.Collections.Generic;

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
        /// <summary>
        /// The colors of a mixed basket's holes, one each: it takes a cat only in a free hole of its color, and its
        /// <see cref="Coat"/> is just the first hole's. Null for any other basket.
        /// </summary>
        public IReadOnlyList<Coat> Mix { get; internal set; }
        /// <summary>
        /// The basket a linked one is tied to, in the next column: full, it stays until the other is full too, and both
        /// leave together (GameSession.Ready). Null for any other basket.
        /// </summary>
        public Basket Partner { get; internal set; }
        /// <summary>Where a linked basket's partner is: 1 in the next column to the right, -1 to the left; 0 for any other.</summary>
        public int PartnerSide { get; internal set; }
        public int Holes => Double ? 2 * Size : Size;
        public int Count { get; internal set; }
        public bool IsFull => Count >= Holes;

        private int filled; // A mixed basket's filled holes, a bit each.

        /// <summary>The color of a hole (<see cref="Mix"/>).</summary>
        public Coat CoatOf(int hole) => Mix != null ? Mix[hole] : Coat;

        /// <summary>Whether a hole of that color is free. Never for a rainbow basket, which has no color (GameSession.Takes).</summary>
        public bool Wants(Coat coat) => Mix != null ? FreeHole(coat) >= 0 : !Rainbow && !IsFull && Coat == coat;

        /// <summary>Puts a cat of that color in and returns its hole: a mixed basket's first free one of the color, else the next.</summary>
        internal int Fill(Coat coat)
        {
            var hole = Mix != null ? FreeHole(coat) : Count;
            filled |= 1 << hole;
            Count++;
            return hole;
        }

        private int FreeHole(Coat coat)
        {
            for (var i = 0; i < Mix.Count; i++)
                if (Mix[i] == coat && (filled & 1 << i) == 0) return i;
            return -1;
        }
    }
}
