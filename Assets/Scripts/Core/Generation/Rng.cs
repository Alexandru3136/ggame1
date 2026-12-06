namespace CatConveyor.Core
{
    /// <summary>
    /// Small seeded PRNG (SplitMix64). Used instead of System.Random so a seed gives the same
    /// level on every runtime (Unity's Mono, IL2CPP and .NET).
    /// </summary>
    public sealed class Rng
    {
        private ulong state;

        public Rng(ulong seed)
        {
            state = seed;
        }

        public ulong NextULong()
        {
            var z = state += 0x9E3779B97F4A7C15UL;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }

        /// <summary>Uniform integer in [0, maxExclusive).</summary>
        public int Next(int maxExclusive) => maxExclusive <= 1 ? 0 : (int)(NextULong() % (ulong)maxExclusive);

        /// <summary>Uniform double in [0, 1).</summary>
        public double NextDouble() => (NextULong() >> 11) * (1.0 / (1UL << 53));

        public void Shuffle<T>(System.Collections.Generic.IList<T> list)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        /// <summary>Mixes a level number and an attempt index into one seed.</summary>
        public static ulong Seed(int level, int attempt) => ((ulong)(uint)level << 32) ^ (uint)attempt ^ 0xC47C0FEEUL;
    }
}
