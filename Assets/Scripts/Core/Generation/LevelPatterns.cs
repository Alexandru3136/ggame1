using System.Linq;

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
        /// <summary>More crates, but nothing hidden or sleepy and baskets in the order crates are met.</summary>
        Crowd,
        /// <summary>Padlocked front crates (<see cref="DifficultyCurve.PatternLocks"/>), first met on level 23.</summary>
        Locks,
        /// <summary>Piles of crates behind some columns (<see cref="DifficultyCurve.PatternPiles"/>), on every x7 level from 27 on.</summary>
        Piles,
        /// <summary>Tied pairs of front crates (<see cref="DifficultyCurve.PatternTies"/>), on every x4 level from 34 on.</summary>
        Ties,
        /// <summary>Baskets under a lid (<see cref="DifficultyCurve.CoveredShare"/>), on every x1 level from 41 on.</summary>
        Covered,
        /// <summary>Crates under ice (<see cref="DifficultyCurve.FrozenShare"/>), in the rotation from level 52 on.</summary>
        Frozen,
        /// <summary>Double baskets (<see cref="DifficultyCurve.PatternDoubles"/>), on every hard x5 level from 75 on.</summary>
        Doubles,
        /// <summary>Front crates with a lit fuse (<see cref="DifficultyCurve.PatternFuses"/>), in the rotation from level 92 on.</summary>
        Fuses,
        /// <summary>Chameleon crates at the front, passing their colors along as crates open.</summary>
        Chameleons,
        /// <summary>Chained baskets waiting behind the active ones (<see cref="Basket.Chain"/>).</summary>
        Chains,
        /// <summary>Moving baskets, passing from column to column as other baskets clear (<see cref="Basket.Way"/>).</summary>
        Movers,
        /// <summary>A rainbow basket, taking the cats no other active basket takes (<see cref="Basket.Rainbow"/>).</summary>
        Rainbows,
        /// <summary>Key crates, each unlocking a locked basket (<see cref="Basket.Locked"/>).</summary>
        Keys,
        /// <summary>Pairs of twin crates, opening together (<see cref="CrateSpec.Twin"/>).</summary>
        Twins,
        /// <summary>Blinking baskets, shut every other tap (<see cref="Basket.Blink"/>).</summary>
        Blinkers,
        /// <summary>Turn crates, turning the belt the other way round (<see cref="CrateSpec.Turn"/>).</summary>
        Turns,
        /// <summary>Color baskets, whose color moves on while empty (<see cref="Basket.Shift"/>).</summary>
        Shifters,
        /// <summary>Glass crates, broken by a crate opened next to them (<see cref="CrateSpec.Glass"/>).</summary>
        Glass,
        /// <summary>Portal crates, each opening the front crate of another column (<see cref="CrateSpec.Portal"/>).</summary>
        Portals,
        /// <summary>Two-color crates, a row of their cats in a second color (<see cref="CrateSpec.Second"/>).</summary>
        TwoColor,
        /// <summary>Clock crates, opening themselves once enough crates opened elsewhere (<see cref="CrateSpec.Clock"/>).</summary>
        Clocks,
        /// <summary>Impatient baskets, going to the back of their column when no cat comes (<see cref="Basket.Patience"/>).</summary>
        Impatient,
        /// <summary>Mixed baskets, each hole of its own color (<see cref="Basket.Mix"/>).</summary>
        Mixed,
        /// <summary>Linked baskets, two that leave only together (<see cref="Basket.Partner"/>).</summary>
        Linked,
        /// <summary>Two-layer crates, opened twice (<see cref="CrateSpec.Under"/>).</summary>
        Layers,
        /// <summary>A puppy taking a place on the belt for a while (<see cref="LevelData.Puppy"/>).</summary>
        Puppy,
        /// <summary>Crates of masked cats, their color unseen until the belt (<see cref="CrateSpec.Masked"/>).</summary>
        Masks,
        /// <summary>Crates with an arrow, opening once the crate it points at is gone (<see cref="CrateSpec.Way"/>).</summary>
        Arrows,
        /// <summary>A wooden crate over four crates (<see cref="CrateSpec.Box"/>).</summary>
        Boxes,
        /// <summary>Crates in a sack (<see cref="CrateSpec.Sack"/>).</summary>
        Sacks,
        /// <summary>A gate that doubles the cats of the crates behind it (<see cref="CrateSpec.Gate"/>).</summary>
        Gates,
        /// <summary>All four pieces of the board at once, on every other hard x5 level from <see cref="LevelPatterns.FirstPieces"/> on.</summary>
        Pieces
    }

    public static class LevelPatterns
    {
        // The rotating patterns, each with the first level it can show on.
        private static readonly (int From, LevelPattern Pattern)[] Rotation =
        {
            (0, LevelPattern.Fog), (0, LevelPattern.Sleepers), (0, LevelPattern.Crowd), (0, LevelPattern.Locks),
            (FirstArrows, LevelPattern.Arrows), (FirstBoxes, LevelPattern.Boxes), (FirstFrozen, LevelPattern.Frozen),
            (FirstSacks, LevelPattern.Sacks), (FirstGates, LevelPattern.Gates), (FirstFuses, LevelPattern.Fuses), (FirstChameleons, LevelPattern.Chameleons),
            (FirstChains, LevelPattern.Chains), (FirstMovers, LevelPattern.Movers),
            (FirstRainbows, LevelPattern.Rainbows), (FirstKeys, LevelPattern.Keys), (FirstTwins, LevelPattern.Twins),
            (FirstBlinkers, LevelPattern.Blinkers), (FirstTurns, LevelPattern.Turns),
            (FirstShifters, LevelPattern.Shifters),
            (FirstGlass, LevelPattern.Glass),
            (FirstPortals, LevelPattern.Portals),
            (FirstTwoColor, LevelPattern.TwoColor),
            (FirstClocks, LevelPattern.Clocks),
            (FirstImpatient, LevelPattern.Impatient),
            (FirstMixed, LevelPattern.Mixed),
            (FirstLinked, LevelPattern.Linked),
            (FirstLayers, LevelPattern.Layers),
            (FirstPuppy, LevelPattern.Puppy),
            (FirstMasks, LevelPattern.Masks)
        };
        // The blocks a pattern opens when it joins.
        private const int NewBlocks = 2;
        /// <summary>The first level with piles.</summary>
        public const int FirstPiles = 27;
        /// <summary>The first level with tied crates.</summary>
        public const int FirstTies = 34;
        /// <summary>The first level with covered baskets.</summary>
        public const int FirstCovered = 41;
        /// <summary>The first levels with arrows, a wooden crate, sacks and a gate: each the first rotating slot of its block.</summary>
        public const int FirstArrows = 32, FirstBoxes = 42, FirstSacks = 62, FirstGates = 72;
        /// <summary>The first hard level with all four.</summary>
        public const int FirstPieces = 85;
        /// <summary>The first level with frozen crates: the first rotating slot of its block.</summary>
        public const int FirstFrozen = 52;
        /// <summary>The first level with double baskets: a hard one.</summary>
        public const int FirstDoubles = 75;
        /// <summary>The first level with fuse crates: the first rotating slot of its block.</summary>
        public const int FirstFuses = 92;
        /// <summary>The first level with chameleon crates: the first rotating slot of its block.</summary>
        public const int FirstChameleons = 112;
        /// <summary>The first level with chained baskets: the first rotating slot of its block.</summary>
        public const int FirstChains = 132;
        /// <summary>The first level with moving baskets: the first rotating slot of its block.</summary>
        public const int FirstMovers = 152;
        /// <summary>The first level with a rainbow basket: the first rotating slot of its block.</summary>
        public const int FirstRainbows = 172;
        /// <summary>The first level with key crates and locked baskets: the first rotating slot of its block.</summary>
        public const int FirstKeys = 192;
        /// <summary>The first level with twin crates: the first rotating slot of its block.</summary>
        public const int FirstTwins = 212;
        /// <summary>The first level with blinking baskets: the first rotating slot of its block.</summary>
        public const int FirstBlinkers = 232;
        /// <summary>The first level with turn crates: the first rotating slot of its block.</summary>
        public const int FirstTurns = 252;
        /// <summary>The first level with color baskets: the first rotating slot of its block.</summary>
        public const int FirstShifters = 272;
        /// <summary>The first level with glass crates: the first rotating slot of its block.</summary>
        public const int FirstGlass = 292;
        /// <summary>The first level with portal crates: the first rotating slot of its block.</summary>
        public const int FirstPortals = 312;
        /// <summary>The first level with two-color crates: the first rotating slot of its block.</summary>
        public const int FirstTwoColor = 332;
        /// <summary>The first level with clock crates: the first rotating slot of its block.</summary>
        public const int FirstClocks = 352;
        /// <summary>The first level with impatient baskets: the first rotating slot of its block.</summary>
        public const int FirstImpatient = 372;
        /// <summary>The first level with mixed baskets: the first rotating slot of its block.</summary>
        public const int FirstMixed = 392;
        /// <summary>The first level with linked baskets: the first rotating slot of its block.</summary>
        public const int FirstLinked = 412;
        /// <summary>The first level with two-layer crates: the first rotating slot of its block.</summary>
        public const int FirstLayers = 432;
        /// <summary>The first level with a puppy on the belt: the first rotating slot of its block.</summary>
        public const int FirstPuppy = 452;
        /// <summary>The first level with masked cats: the first rotating slot of its block.</summary>
        public const int FirstMasks = 472;

        /// <summary>
        /// Generated normal levels at x2, x3, x8 and x9 of each block of ten take one pattern of the rotation each; the other
        /// levels stay plain, so spikes and relief keep their calibration. A pattern that joins opens its first two blocks, so
        /// a player meets it and then uses it (when another joins right after it, the second time is one slot later), and the other places of every block go round all the older ones. Outside the
        /// rotation, every x7 level from <see cref="FirstPiles"/> on has piles, every x4 level from <see cref="FirstTies"/> on
        /// tied crates, every x1 level from <see cref="FirstCovered"/> on covered baskets and every hard x5 level from
        /// <see cref="FirstDoubles"/> on double baskets, or from <see cref="FirstPieces"/> on, every other time, the four pieces of the board; a level that falls back to another tier is plain.
        /// </summary>
        public static LevelPattern Of(int level, LevelTier tier)
        {
            if (tier == LevelTier.Hard && level % 10 == 5 && level >= FirstDoubles) return level >= FirstPieces && level / 10 % 2 == 0 ? LevelPattern.Pieces : LevelPattern.Doubles;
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
            var patterns = Rotation.Where(p => level >= p.From).ToList();
            var count = patterns.Count;
            var block = level / 10;
            var joined = patterns[count - 1].From / 10;
            if (joined == 0) return patterns[(slot + block) % count].Pattern;
            if (block - joined >= NewBlocks) return patterns[(slot + block * 4) % count].Pattern;
            // The newest at x2; the one before it too, at x3, if it joined only a block ago.
            var fresh = joined - patterns[count - 2].From / 10 < NewBlocks && block == joined && count > 2 && patterns[count - 2].From > 0 ? 2 : 1;
            if (slot < fresh) return patterns[count - 1 - slot].Pattern;
            return patterns[(slot - fresh + block * (4 - fresh)) % (count - fresh)].Pattern;
        }
    }
}
