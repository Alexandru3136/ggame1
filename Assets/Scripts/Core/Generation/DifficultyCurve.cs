using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// Sawtooth difficulty: a slow ramp over levels, with a hard level at every x5, a super hard one at
    /// every x0 and a relief level right after the hard one.
    /// </summary>
    public static class DifficultyCurve
    {
        public const int MaxColors = 9, MaxCrates = LevelGenerator.CrateColumns * LevelGenerator.MaxDepth;
        /// <summary>The belt's places, open on every level: how hard one is comes from its crates and colors.</summary>
        public const int Capacity = 36;
        /// <summary>Crates a <see cref="LevelPattern.Crowd"/> level adds.</summary>
        public const int CrowdCrates = 4;
        /// <summary>Padlocked front crates a <see cref="LevelPattern.Locks"/> level asks for.</summary>
        public const int PatternLocks = 2;
        /// <summary>Piles a <see cref="LevelPattern.Piles"/> level has, and the crates they add to its plain count.</summary>
        public const int PatternPiles = 2, PileCrates = 2;
        /// <summary>Pairs of tied crates a <see cref="LevelPattern.Ties"/> level asks for.</summary>
        public const int PatternTies = 2;
        /// <summary>Share of the waiting baskets a <see cref="LevelPattern.Covered"/> level puts under a lid.</summary>
        public const double CoveredShare = 0.4;
        /// <summary>Share of the plain, visible crates a <see cref="LevelPattern.Frozen"/> level puts under ice.</summary>
        public const double FrozenShare = 0.35;
        /// <summary>Double baskets a <see cref="LevelPattern.Doubles"/> level asks for.</summary>
        public const int PatternDoubles = 3;
        /// <summary>Fuse crates a <see cref="LevelPattern.Fuses"/> level asks for, and the steps each fuse starts with.</summary>
        public const int PatternFuses = 2, FuseLength = 5;
        /// <summary>Chameleon crates on a level of that pattern: three colors passed around.</summary>
        public const int PatternChameleons = 3;
        /// <summary>Chained baskets a <see cref="LevelPattern.Chains"/> level asks for, and the baskets each chain waits for.</summary>
        public const int PatternChains = 2, ChainLength = 3;
        /// <summary>Moving baskets a <see cref="LevelPattern.Movers"/> level asks for.</summary>
        public const int PatternMovers = 2;
        /// <summary>Key crates, and locked baskets, a <see cref="LevelPattern.Keys"/> level asks for.</summary>
        public const int PatternKeys = 2;
        /// <summary>Pairs of twin crates a <see cref="LevelPattern.Twins"/> level asks for.</summary>
        public const int PatternTwins = 2;
        /// <summary>Blinking baskets a <see cref="LevelPattern.Blinkers"/> level asks for.</summary>
        public const int PatternBlinkers = 2;
        /// <summary>Turn crates a <see cref="LevelPattern.Turns"/> level asks for.</summary>
        public const int PatternTurns = 2;
        /// <summary>Color baskets a <see cref="LevelPattern.Shifters"/> level adds.</summary>
        public const int PatternShifters = 1;
        /// <summary>Glass crates a <see cref="LevelPattern.Glass"/> level adds.</summary>
        public const int PatternGlass = 2;
        /// <summary>Portal crates a <see cref="LevelPattern.Portals"/> level adds.</summary>
        public const int PatternPortals = 2;
        /// <summary>Pairs of two-color crates a <see cref="LevelPattern.TwoColor"/> level adds.</summary>
        public const int PatternTwoColor = 1;
        /// <summary>Clock crates a <see cref="LevelPattern.Clocks"/> level adds.</summary>
        public const int PatternClocks = 2;
        /// <summary>Impatient baskets a <see cref="LevelPattern.Impatient"/> level asks for.</summary>
        public const int PatternImpatient = 2;
        /// <summary>Pairs of mixed baskets a <see cref="LevelPattern.Mixed"/> level asks for.</summary>
        public const int PatternMixed = 1;
        /// <summary>Pairs of linked baskets a <see cref="LevelPattern.Linked"/> level asks for.</summary>
        public const int PatternLinked = 1;
        /// <summary>Two-layer crates a <see cref="LevelPattern.Layers"/> level asks for.</summary>
        public const int PatternLayers = 2;
        /// <summary>Baskets the puppy of a <see cref="LevelPattern.Puppy"/> level stays on the belt for.</summary>
        public const int PuppyStay = 6;
        /// <summary>Crates of masked cats a <see cref="LevelPattern.Masks"/> level asks for.</summary>
        public const int PatternMasks = 2;
        /// <summary>Arrows, wooden crates, sacks and gates on a level of the pattern of each; one wooden crate until the ramp ends.</summary>
        public const int PatternArrows = 6, PatternBoxes = 2, PatternSacks = 4, PatternGates = 1;
        /// <summary>The crates a gate, or sacks, take off their level: eighteen cats at once, or colors unseen, fill the belt sooner.</summary>
        public const int GateEase = 2, SackEase = 4;

        public static LevelTier TierOf(int level)
        {
            if (level < 1) throw new ArgumentOutOfRangeException(nameof(level));
            switch (level % 10)
            {
                case 0: return LevelTier.SuperHard;
                case 5: return LevelTier.Hard;
                case 6: return LevelTier.Relief;
                default: return LevelTier.Normal;
            }
        }

        public static LevelParams For(int level) => For(level, TierOf(level));

        /// <summary>The next tier down, for a level whose own tier found no winnable seed; relief is the floor.</summary>
        public static LevelTier Easier(LevelTier tier)
        {
            switch (tier)
            {
                case LevelTier.SuperHard: return LevelTier.Hard;
                case LevelTier.Hard: return LevelTier.Normal;
                default: return LevelTier.Relief;
            }
        }

        /// <summary>Params for <paramref name="level"/> as if it were a <paramref name="tier"/> level.</summary>
        public static LevelParams For(int level, LevelTier tier)
        {
            if (level < 1) throw new ArgumentOutOfRangeException(nameof(level));
            // Ramp 0..1 over the first 100 levels, then flat: later variety comes from seeds and tiers.
            // The ramp moves once per block of ten, so a spike is always measured against its own neighbors.
            var ramp = Math.Min(1.0, (level - 1) / 10 * 10 / 100.0);
            // Calibrated with the casual bot: every crate more, every color more and a basket order further from the
            // crates' makes the belt fuller, so a normal level grows from 20 crates to 26, and the hardest fills the board with two piles under it.
            var colors = ramp < 0.3 ? 5 : 6;
            var crates = 20 + (int)Math.Round(6 * ramp);
            var spread = 0.15;
            var hidden = 0.15 + 0.2 * ramp;
            var sleepy = 0.05 + 0.1 * ramp;
            var locks = 0;
            var piles = 0;
            var ties = 0;
            var covered = 0.0;
            var frozen = 0.0;
            var doubles = 0;
            var fuses = 0;
            var chameleons = 0;
            var chains = 0;
            int movers = 0, rainbows = 0, keys = 0, twins = 0, blinkers = 0, turns = 0, shifters = 0, glass = 0, portals = 0, twoColor = 0, clocks = 0, impatient = 0, mixed = 0, linked = 0, layers = 0, puppy = 0, masks = 0, arrows = 0, boxes = 0, sacks = 0, gates = 0;
            switch (tier)
            {
                case LevelTier.Hard: colors = 7; crates = 30 + (int)Math.Round(2 * ramp); hidden += 0.1; sleepy += 0.05; break;
                case LevelTier.SuperHard: colors = ramp < 0.5 ? 8 : MaxColors; piles = PatternPiles; crates = MaxCrates + 2 * PatternPiles; hidden += 0.1; sleepy += 0.1; break;
                case LevelTier.Relief: colors = ramp < 0.5 ? 4 : 5; crates = 16; hidden *= 0.5; sleepy = 0; break;
            }
            var pattern = LevelPatterns.Of(level, tier);
            switch (pattern)
            {
                case LevelPattern.Fog: hidden = 1; sleepy = 0; break;
                case LevelPattern.Sleepers: hidden *= 0.5; sleepy = 1; break;
                case LevelPattern.Crowd: crates += CrowdCrates; hidden = 0; sleepy = 0; spread = 0; break;
                case LevelPattern.Locks: locks = PatternLocks; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Piles: piles = PatternPiles; crates += PileCrates; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Ties: ties = PatternTies; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Covered: covered = CoveredShare; break; // The bot sees only active baskets: the rest stays as calibrated.
                case LevelPattern.Frozen: frozen = FrozenShare; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Doubles: doubles = PatternDoubles; break; // Otherwise the hard level it is.
                case LevelPattern.Fuses: fuses = PatternFuses; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Chameleons: chameleons = PatternChameleons; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Chains: chains = PatternChains; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Movers: movers = PatternMovers; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Rainbows: rainbows = 1; break;
                case LevelPattern.Keys: keys = PatternKeys; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Twins: twins = PatternTwins; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Blinkers: blinkers = PatternBlinkers; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Turns: turns = PatternTurns; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Shifters: shifters = PatternShifters; break;
                case LevelPattern.Glass: glass = PatternGlass; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Portals: portals = PatternPortals; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.TwoColor: twoColor = PatternTwoColor; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Clocks: clocks = PatternClocks; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Impatient: impatient = PatternImpatient; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Mixed: mixed = PatternMixed; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Linked: linked = PatternLinked; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Layers: layers = PatternLayers; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Puppy: puppy = PuppyStay; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Masks: masks = PatternMasks; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Arrows: arrows = PatternArrows; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Boxes: boxes = ramp < 1 ? 1 : PatternBoxes; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Sacks: sacks = PatternSacks; crates -= SackEase; hidden = 0; sleepy = 0; break;
                case LevelPattern.Gates: gates = PatternGates; crates -= GateEase; hidden *= 0.5; sleepy = 0; break;
                case LevelPattern.Pieces: arrows = PatternArrows / 2; boxes = 1; sacks = PatternSacks - 2; gates = PatternGates; crates -= GateEase; hidden = 0; sleepy = 0; break;
            }
            colors = Clamp(colors, 2, MaxColors);
            crates = Clamp(crates, colors, MaxCrates + piles * (LevelGenerator.MaxPile - 1)); // A pile lies under a crate of the board.

            switch (tier)
            {
                case LevelTier.SuperHard: return new LevelParams(tier, colors, crates, Capacity, hidden, sleepy, spread, 0.15, 0.30, pattern, locks, piles, ties, covered, frozen, doubles, fuses, chameleons, chains, movers, rainbows, keys, twins, blinkers, turns, shifters, glass, portals, twoColor, clocks, impatient, mixed, linked, layers, puppy, masks, arrows, boxes, sacks, gates);
                case LevelTier.Hard: return new LevelParams(tier, colors, crates, Capacity, hidden, sleepy, spread, 0.40, 0.60, pattern, locks, piles, ties, covered, frozen, doubles, fuses, chameleons, chains, movers, rainbows, keys, twins, blinkers, turns, shifters, glass, portals, twoColor, clocks, impatient, mixed, linked, layers, puppy, masks, arrows, boxes, sacks, gates);
                case LevelTier.Relief: return new LevelParams(tier, colors, crates, Capacity, hidden, sleepy, spread, 0.90, 1.00, pattern, locks, piles, ties, covered, frozen, doubles, fuses, chameleons, chains, movers, rainbows, keys, twins, blinkers, turns, shifters, glass, portals, twoColor, clocks, impatient, mixed, linked, layers, puppy, masks, arrows, boxes, sacks, gates);
                default: return new LevelParams(tier, colors, crates, Capacity, hidden, sleepy, spread, 0.70, 0.95, pattern, locks, piles, ties, covered, frozen, doubles, fuses, chameleons, chains, movers, rainbows, keys, twins, blinkers, turns, shifters, glass, portals, twoColor, clocks, impatient, mixed, linked, layers, puppy, masks, arrows, boxes, sacks, gates);
            }
        }

        private static int Clamp(int value, int min, int max) => value < min ? min : value > max ? max : value;
    }
}
