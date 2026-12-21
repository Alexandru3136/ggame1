namespace CatConveyor.Core
{
    /// <summary>
    /// The shape of a generated level, on top of its tier: variety comes from how the level is
    /// built, never from new ball kinds.
    /// </summary>
    public enum LevelPattern
    {
        /// <summary>The tier's own mix.</summary>
        Plain,
        /// <summary>Every crate behind the front is hidden.</summary>
        Fog,
        /// <summary>As many sleepy front crates as the placement rules allow.</summary>
        Sleepers,
        /// <summary>A smaller belt, but nothing hidden or sleepy and baskets in the order crates are met.</summary>
        TightBelt,
        /// <summary>Padlocked front crates (<see cref="DifficultyCurve.PatternLocks"/>), first met on level 23.</summary>
        Locks,
        /// <summary>Piles of crates behind some columns (<see cref="DifficultyCurve.PatternPiles"/>), on every x7 level from 27 on.</summary>
        Piles,
        /// <summary>Tied pairs of front crates (<see cref="DifficultyCurve.PatternTies"/>), on every x4 level from 34 on.</summary>
        Ties,
        /// <summary>Baskets under a lid (<see cref="DifficultyCurve.CoveredShare"/>), on every x1 level from 41 on.</summary>
        Covered
    }

    public static class LevelPatterns
    {
        private static readonly LevelPattern[] Rotating = { LevelPattern.Fog, LevelPattern.Sleepers, LevelPattern.TightBelt, LevelPattern.Locks };
        /// <summary>The first level with piles.</summary>
        public const int FirstPiles = 27;
        /// <summary>The first level with tied crates.</summary>
        public const int FirstTies = 34;
        /// <summary>The first level with covered baskets.</summary>
        public const int FirstCovered = 41;

        /// <summary>
        /// Generated normal levels at x2, x3, x8 and x9 of each block of ten take one pattern each, in
        /// an order that rotates every block; the other levels stay plain, so spikes and relief keep
        /// their calibration and every block shows each of the four patterns once. Every x7 level from
        /// <see cref="FirstPiles"/> on has piles, every x4 level from <see cref="FirstTies"/> on tied crates and every
        /// x1 level from <see cref="FirstCovered"/> on covered baskets, outside the rotation, so the other levels stayed as they were.
        /// </summary>
        public static LevelPattern Of(int level, LevelTier tier)
        {
            if (tier != LevelTier.Normal || level <= HandcraftedLevels.Count) return LevelPattern.Plain;
            int slot;
            switch (level % 10)
            {
                case 2: slot = 0; break;
                case 3: slot = 1; break;
                case 8: slot = 2; break;
                case 9: slot = 3; break;
                case 7: return level >= FirstPiles ? LevelPattern.Piles : LevelPattern.Plain;
                case 4: return level >= FirstTies ? LevelPattern.Ties : LevelPattern.Plain;
                case 1: return level >= FirstCovered ? LevelPattern.Covered : LevelPattern.Plain;
                default: return LevelPattern.Plain;
            }
            return Rotating[(slot + level / 10) % Rotating.Length];
        }
    }
}
