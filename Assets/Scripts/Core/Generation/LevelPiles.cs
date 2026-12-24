using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Deals the crates of a level with piles: a pile stands in a column's back place, so its column shows at
    /// most <see cref="LevelGenerator.MaxDepth"/> - 1 crates in front of it, and all columns share the crates outside the piles evenly.
    /// </summary>
    public static class LevelPiles
    {
        /// <summary>
        /// The columns, each back to front with its piled crates first; <paramref name="piled"/> gets each
        /// column's pile size. Piles hold <see cref="LevelGenerator.MinPile"/> crates or one more, and more when the
        /// board is full without it.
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
            if (shown > room || shown < columns) throw new ArgumentException("The crates do not fit the piles.");

            // One more to each column in turn, the piles' last, until all are out.
            var depths = new int[columns];
            var turn = others.Concat(pileColumns).ToList();
            for (var i = 0; shown > 0; i = (i + 1) % columns)
            {
                if (depths[turn[i]] == (i < others.Count ? depth : depth - 1)) continue;
                depths[turn[i]]++;
                shown--;
            }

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
