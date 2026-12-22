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
        Covered,
        /// <summary>Crates under ice (<see cref="DifficultyCurve.FrozenShare"/>), a fifth pattern in the rotation from level 52 on.</summary>
        Frozen,
        /// <summary>Double baskets (<see cref="DifficultyCurve.PatternDoubles"/>), on every hard x5 level from 75 on.</summary>
        Doubles,
        /// <summary>Front crates with a lit fuse (<see cref="DifficultyCurve.PatternFuses"/>), a sixth pattern in the rotation from level 92 on.</summary>
        Fuses
    }

    public static class LevelPatterns
    {
        private static readonly LevelPattern[] Rotating = { LevelPattern.Fog, LevelPattern.Sleepers, LevelPattern.TightBelt, LevelPattern.Locks };
        private static readonly LevelPattern[] RotatingWithIce =
            { LevelPattern.Fog, LevelPattern.Sleepers, LevelPattern.TightBelt, LevelPattern.Locks, LevelPattern.Frozen };
        private static readonly LevelPattern[] RotatingWithFuses =
            { LevelPattern.Fog, LevelPattern.Sleepers, LevelPattern.TightBelt, LevelPattern.Locks, LevelPattern.Frozen, LevelPattern.Fuses };
        /// <summary>The first level with piles.</summary>
        public const int FirstPiles = 27;
        /// <summary>The first level with tied crates.</summary>
        public const int FirstTies = 34;
        /// <summary>The first level with covered baskets.</summary>
        public const int FirstCovered = 41;
        /// <summary>The first level with frozen crates: the first rotating slot of its block.</summary>
        public const int FirstFrozen = 52;
        /// <summary>The first level with double baskets: a hard one.</summary>
        public const int FirstDoubles = 75;
        /// <summary>The first level with fuse crates: the first rotating slot of its block.</summary>
        public const int FirstFuses = 92;

        /// <summary>
        /// Generated normal levels at x2, x3, x8 and x9 of each block of ten take one pattern each, in
        /// an order that rotates every block; the other levels stay plain, so spikes and relief keep
        /// their calibration and every block shows each of the four patterns once. Every x7 level from
        /// <see cref="FirstPiles"/> on has piles, every x4 level from <see cref="FirstTies"/> on tied crates and every
        /// x1 level from <see cref="FirstCovered"/> on covered baskets, outside the rotation, so the other levels stayed as they were.
        /// From <see cref="FirstFrozen"/> on, frozen crates join the rotation as a fifth pattern: each block then shows four of
        /// the five, and the levels before it keep theirs; from <see cref="FirstFuses"/> on, fuse crates join as a sixth. The hard x5 levels from <see cref="FirstDoubles"/> on have double
        /// baskets; a level that falls back to another tier is plain.
        /// </summary>
        public static LevelPattern Of(int level, LevelTier tier)
        {
            if (tier == LevelTier.Hard && level % 10 == 5 && level >= FirstDoubles) return LevelPattern.Doubles;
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
            if (level < FirstFrozen) return Rotating[(slot + level / 10) % Rotating.Length];
            // Shifted so the first block with ice opens with it, on FirstFrozen; and the same for fuses.
            if (level < FirstFuses) return RotatingWithIce[(slot + RotatingWithIce.Length - 1 + level / 10 - FirstFrozen / 10) % RotatingWithIce.Length];
            return RotatingWithFuses[(slot + RotatingWithFuses.Length - 1 + level / 10 - FirstFuses / 10) % RotatingWithFuses.Length];
        }
    }
}
