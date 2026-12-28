using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Puts a sign on plain crates in sight (a turn sign, <see cref="CrateSpec.Turn"/>, glass, <see cref="CrateSpec.Glass"/>, or a portal, <see cref="CrateSpec.Portal"/>): each at the front of its column or
    /// right behind it, one a column, so the player sees it coming.
    /// </summary>
    public static class LevelMarks
    {
        public static IReadOnlyList<IReadOnlyList<CrateSpec>> Mark(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int wanted, Rng rng,
            Func<CrateSpec, CrateSpec> mark) => Mark(crates, wanted, rng, (s, c) => mark(s));

        /// <summary>As above, the sign made knowing the column of the crate it goes on.</summary>
        public static IReadOnlyList<IReadOnlyList<CrateSpec>> Mark(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int wanted, Rng rng,
            Func<CrateSpec, int, CrateSpec> mark)
        {
            var spots = crates.SelectMany((col, c) => col.Select((s, k) => (s, c, k)).Where(x => x.k >= col.Count - 2 && Plain(x.s))).ToList();
            rng.Shuffle(spots);
            var marked = new HashSet<(int, int)>();
            var used = new HashSet<int>();
            foreach (var x in spots)
            {
                if (marked.Count == wanted) break;
                if (!used.Add(x.c)) continue;
                marked.Add((x.c, x.k));
            }
            return crates.Select((col, c) => (IReadOnlyList<CrateSpec>)col.Select((s, k) => marked.Contains((c, k)) ? mark(s, c) : s).ToList()).ToList();
        }

        /// <summary>The signs a level's pattern puts on crates in sight, if any: one pattern a level.</summary>
        public static IReadOnlyList<IReadOnlyList<CrateSpec>> ForPattern(LevelParams p, IReadOnlyList<IReadOnlyList<CrateSpec>> crates, Rng rng)
        {
            if (p.Turns > 0) return Mark(crates, p.Turns, rng, s => new CrateSpec(s.Coat, turn: true));
            if (p.Glass > 0) return Mark(crates, p.Glass, rng, s => new CrateSpec(s.Coat, glass: true));
            if (p.TwoColor > 0) return TwoColor(crates, p.TwoColor, rng);
            if (p.Layers > 0) return LevelLayers.Make(crates, p.Layers, rng);
            if (p.Masks > 0) return Mark(crates, p.Masks, rng, s => new CrateSpec(s.Coat, masked: true));
            if (p.Clocks > 0) return Mark(crates, p.Clocks, rng, s => new CrateSpec(s.Coat, clock: 3 + rng.Next(3)));
            if (p.Portals > 0 && crates.Count > 1)
                return Mark(crates, p.Portals, rng, (s, c) => new CrateSpec(s.Coat, portal: 1 + (c + 1 + rng.Next(crates.Count - 1)) % crates.Count));
            return crates;
        }

        /// <summary>
        /// Makes <paramref name="pairs"/> pairs of two-color crates (<see cref="CrateSpec.Second"/>) out of plain crates in
        /// sight, in two columns and of two colors: one takes a row of the other's color and the other a row of the first's,
        /// so each color keeps as many cats as it had.
        /// </summary>
        public static IReadOnlyList<IReadOnlyList<CrateSpec>> TwoColor(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int pairs, Rng rng)
        {
            var spots = crates.SelectMany((col, c) => col.Select((s, k) => (s, c, k)).Where(x => x.k >= col.Count - 2 && Plain(x.s))).ToList();
            rng.Shuffle(spots);
            var second = new Dictionary<(int, int), Coat>();
            var used = new HashSet<int>();
            for (var p = 0; p < pairs; p++)
            {
                var a = spots.FindIndex(x => !used.Contains(x.c));
                if (a < 0) break;
                var b = spots.FindIndex(x => !used.Contains(x.c) && x.c != spots[a].c && x.s.Coat != spots[a].s.Coat);
                if (b < 0) break;
                second[(spots[a].c, spots[a].k)] = spots[b].s.Coat;
                second[(spots[b].c, spots[b].k)] = spots[a].s.Coat;
                used.Add(spots[a].c);
                used.Add(spots[b].c);
            }
            return crates.Select((col, c) => (IReadOnlyList<CrateSpec>)col.Select((s, k) =>
                second.TryGetValue((c, k), out var coat) ? new CrateSpec(s.Coat, second: coat) : s).ToList()).ToList();
        }

        internal static bool Plain(CrateSpec s) =>
            !s.Hidden && !s.Sleepy && s.Lock == 0 && !s.Piled && !s.Tied && !s.Frozen && s.Fuse == 0 && !s.Chameleon && !s.Key && s.Twin == 0 && !s.Turn && !s.Glass && s.Portal == 0 && s.Second == null && s.Clock == 0 && s.Under == null && !s.Masked && !s.Piece;
    }
}
