using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Makes chameleon crates (<see cref="CrateSpec.Chameleon"/>): plain front crates of different colors, picked at
    /// random, so passing the colors around changes what each one holds.
    /// </summary>
    public static class LevelChameleons
    {
        /// <summary>The crates with up to <paramref name="wanted"/> chameleons, or none if fewer than two colors are at the front.</summary>
        public static IReadOnlyList<IReadOnlyList<CrateSpec>> Make(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int wanted, Rng rng)
        {
            var plain = Enumerable.Range(0, crates.Count).Where(c => crates[c].Count > 0 && Plain(crates[c][crates[c].Count - 1])).ToList();
            rng.Shuffle(plain);
            var picked = new List<int>();
            foreach (var c in plain)
                if (picked.Count < wanted && picked.All(p => Front(crates, p).Coat != Front(crates, c).Coat)) picked.Add(c);
            if (picked.Count < 2) return crates;
            return crates.Select((col, c) => (IReadOnlyList<CrateSpec>)col.Select((s, k) =>
                picked.Contains(c) && k == col.Count - 1 ? new CrateSpec(s.Coat, chameleon: true) : s).ToList()).ToList();
        }

        private static CrateSpec Front(IReadOnlyList<IReadOnlyList<CrateSpec>> crates, int column) => crates[column][crates[column].Count - 1];

        private static bool Plain(CrateSpec s) => !s.Hidden && !s.Sleepy && s.Lock == 0 && !s.Piled && !s.Tied && !s.Frozen && s.Fuse == 0;
    }
}
