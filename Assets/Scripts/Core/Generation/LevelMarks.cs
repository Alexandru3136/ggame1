using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Puts a sign on plain crates in sight (a turn sign, <see cref="CrateSpec.Turn"/>, or glass, <see cref="CrateSpec.Glass"/>): each at the front of its column or
    /// right behind it, one a column, so the player sees it coming.
    /// </summary>
    public static class LevelMarks
    {
        public static IReadOnlyList<IReadOnlyList<CrateSpec>> Mark(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int wanted, Rng rng,
            Func<CrateSpec, CrateSpec> mark)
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
            return crates.Select((col, c) => (IReadOnlyList<CrateSpec>)col.Select((s, k) => marked.Contains((c, k)) ? mark(s) : s).ToList()).ToList();
        }

        private static bool Plain(CrateSpec s) =>
            !s.Hidden && !s.Sleepy && s.Lock == 0 && !s.Piled && !s.Tied && !s.Frozen && s.Fuse == 0 && !s.Chameleon && !s.Key && s.Twin == 0 && !s.Turn && !s.Glass;
    }
}
