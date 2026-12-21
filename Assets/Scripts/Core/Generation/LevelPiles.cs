using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Deals the crates of a level with piles: a pile stands in a column's back place, so its column shows
    /// <see cref="LevelGenerator.MaxDepth"/> - 1 crates in front of it, and the other columns share the rest.
    /// </summary>
    public static class LevelPiles
    {
        /// <summary>
        /// The columns, each back to front with its piled crates first; <paramref name="piled"/> gets each
        /// column's pile size. Piles hold <see cref="LevelGenerator.MinPile"/> crates or one more: more when the
        /// board is full without it, fewer when the other columns would be shallower than the pile's.
        /// </summary>
        public static List<List<Coat>> Deal(List<Coat> crateCoats, int piles, int[] piled, Rng rng)
        {
            const int columns = LevelGenerator.CrateColumns, depth = LevelGenerator.MaxDepth;
            var order = Enumerable.Range(0, columns).ToList();
            rng.Shuffle(order);
            var pileColumns = order.Take(piles).ToList();
            var others = order.Skip(piles).ToList();
            foreach (var c in pileColumns) piled[c] = LevelGenerator.MinPile + rng.Next(LevelGenerator.MaxPile - LevelGenerator.MinPile + 1);

            // The board holds MaxDepth - 1 in front of each pile and MaxDepth in each other column.
            var shown = crateCoats.Count - piled.Sum();
            var room = piles * (depth - 1) + others.Count * depth;
            for (var i = 0; shown > room && i < pileColumns.Count; i++)
                while (shown > room && piled[pileColumns[i]] < LevelGenerator.MaxPile) { piled[pileColumns[i]]++; shown--; }
            // Smaller piles when the other columns would show fewer than MaxDepth - 1, so the board stays even.
            for (var i = 0; shown < columns * (depth - 1) && i < pileColumns.Count; i++)
                while (shown < columns * (depth - 1) && piled[pileColumns[i]] > 1) { piled[pileColumns[i]]--; shown++; }
            if (shown > room || shown < piles * (depth - 1)) throw new ArgumentException("The crates do not fit the piles.");

            var depths = new int[columns];
            foreach (var c in pileColumns) depths[c] = depth - 1;
            var rest = shown - piles * (depth - 1);
            for (var i = 0; i < others.Count; i++) depths[others[i]] = rest / others.Count + (i < rest % others.Count ? 1 : 0);

            var dealt = new List<List<Coat>>();
            var next = 0;
            for (var c = 0; c < columns; c++)
            {
                dealt.Add(crateCoats.GetRange(next, piled[c] + depths[c]));
                next += piled[c] + depths[c];
            }
            return dealt;
        }
    }
}
