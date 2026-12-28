using System;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// The piles of a level: each stands under the back crate of its column, on the same place, and gives the next crate each
    /// time that place empties, so nothing gets past it until it is used up.
    /// </summary>
    public static class LevelPiles
    {
        /// <summary>The size of each column's pile, <see cref="LevelGenerator.MinPile"/> to <see cref="LevelGenerator.MaxPile"/> crates in <paramref name="piles"/> of them.</summary>
        public static int[] Pick(int crates, int piles, Rng rng)
        {
            if (piles <= 0) return new int[LevelBoards.Across(crates)]; // No draw without piles.
            var sizes = Enumerable.Range(0, piles).Select(_ => LevelGenerator.MinPile + rng.Next(LevelGenerator.MaxPile - LevelGenerator.MinPile + 1)).ToArray();
            var room = LevelGenerator.CrateColumns * LevelGenerator.MaxDepth;
            for (var i = 0; i < piles; i++)
                while (crates - sizes.Sum() > room && sizes[i] < LevelGenerator.MaxPile) sizes[i]++;
            var shown = crates - sizes.Sum();
            var across = LevelBoards.Across(shown);
            if (shown > room || shown < across || piles > across) throw new ArgumentException("The crates do not fit the piles.");
            var piled = new int[across];
            var order = Enumerable.Range(0, across).ToList();
            rng.Shuffle(order);
            for (var i = 0; i < piles; i++) piled[order[i]] = sizes[i];
            return piled;
        }
    }
}
