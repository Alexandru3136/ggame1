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
        Locks
    }

    public static class LevelPatterns
    {
        private static readonly LevelPattern[] Rotating = { LevelPattern.Fog, LevelPattern.Sleepers, LevelPattern.TightBelt, LevelPattern.Locks };

        /// <summary>
        /// Generated normal levels at x2, x3, x8 and x9 of each block of ten take one pattern each, in
        /// an order that rotates every block; the other levels stay plain, so spikes and relief keep
        /// their calibration and every block shows each of the four patterns once.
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
                default: return LevelPattern.Plain;
            }
            return Rotating[(slot + level / 10) % Rotating.Length];
        }
    }
}
