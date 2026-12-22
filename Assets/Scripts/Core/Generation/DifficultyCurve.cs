using System;

namespace CatConveyor.Core
{
    public enum LevelTier { Normal, Relief, Hard, SuperHard }

    /// <summary>Generator knobs for one level, plus the casual-bot win rate band it must land in.</summary>
    public readonly struct LevelParams
    {
        public LevelParams(LevelTier tier, int colors, int crates, int capacity, double hiddenRatio, double sleepyRatio, double spread, double minWin, double maxWin,
            LevelPattern pattern = LevelPattern.Plain, int locks = 0, int piles = 0, int ties = 0, double covered = 0, double frozen = 0, int doubles = 0,
            int fuses = 0, int chameleons = 0, int chains = 0, int movers = 0, int rainbows = 0)
        {
            Rainbows = rainbows;
            Movers = movers;
            Chains = chains;
            Chameleons = chameleons;
            Tier = tier;
            Colors = colors;
            Crates = crates;
            Capacity = capacity;
            HiddenRatio = hiddenRatio;
            SleepyRatio = sleepyRatio;
            Spread = spread;
            MinWin = minWin;
            MaxWin = maxWin;
            Pattern = pattern;
            Locks = locks;
            Piles = piles;
            Ties = ties;
            Covered = covered;
            Frozen = frozen;
            Doubles = doubles;
            Fuses = fuses;
        }

        public LevelTier Tier { get; }
        public int Colors { get; }
        public int Crates { get; }
        public int Capacity { get; }
        /// <summary>Share of non-front crates that start hidden.</summary>
        public double HiddenRatio { get; }
        /// <summary>Share of front crates that start sleepy.</summary>
        public double SleepyRatio { get; }
        /// <summary>0 = baskets follow the natural crate order, 1 = fully shuffled.</summary>
        public double Spread { get; }
        public double MinWin { get; }
        public double MaxWin { get; }
        public LevelPattern Pattern { get; }
        /// <summary>Front crates to padlock, as many as the placement rules allow up to this.</summary>
        public int Locks { get; }
        /// <summary>Columns with a pile of crates behind them (1 to <see cref="LevelGenerator.MaxPile"/> crates each, see <see cref="LevelPiles"/>).</summary>
        public int Piles { get; }
        /// <summary>Pairs of neighboring front crates to tie together, as many as the placement rules allow up to this.</summary>
        public int Ties { get; }
        /// <summary>Share of the baskets behind the active ones that start under a lid.</summary>
        public double Covered { get; }
        /// <summary>Share of the plain, visible crates that start under ice.</summary>
        public double Frozen { get; }
        /// <summary>Double baskets to make, as many as there are partners for up to this.</summary>
        public int Doubles { get; }
        /// <summary>Plain front crates that start with a lit fuse of <see cref="DifficultyCurve.FuseLength"/>.</summary>
        public int Fuses { get; }
        /// <summary>Plain front crates of different colors to make chameleons, as many as there are up to this.</summary>
        public int Chameleons { get; }
        /// <summary>Baskets behind the active ones to chain for <see cref="DifficultyCurve.ChainLength"/> baskets, one a column.</summary>
        public int Chains { get; }
        /// <summary>Baskets behind the active ones to make moving ones, one a column.</summary>
        public int Movers { get; }
        /// <summary>Rainbow baskets added, one in a column (<see cref="Basket.Rainbow"/>).</summary>
        public int Rainbows { get; }
    }

    /// <summary>
    /// Sawtooth difficulty: a slow ramp over levels, with a hard level at every x5, a super hard one at
    /// every x0 and a relief level right after the hard one.
    /// </summary>
    public static class DifficultyCurve
    {
        public const int MaxColors = 5, MaxCrates = 15, MinCapacity = 12, MaxCapacity = 22;
        /// <summary>Belt places a <see cref="LevelPattern.TightBelt"/> level gives up.</summary>
        public const int TightBeltSlots = 1;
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
            // Full boards early: normal levels use 12-13 of the 15 crate places with four colors, and the
            // spikes fill the board. Calibrated with the casual bot, whose win rate moves in steps of
            // capacity (16 and 19 are the edges), so the belt size sets the tier and the crate count,
            // basket order and hidden/sleepy crates set the texture.
            var colors = 4;
            var crates = 12 + (int)Math.Round(ramp);
            var capacity = 20;
            var spread = 0.2;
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
            int movers = 0, rainbows = 0;
            switch (tier)
            {
                case LevelTier.Hard: crates = MaxCrates; capacity = 16; spread = 0.35; hidden += 0.1; sleepy += 0.05; break;
                case LevelTier.SuperHard: colors = MaxColors; crates = MaxCrates; capacity = 16; spread = 0.4; hidden += 0.1; sleepy += 0.1; break;
                case LevelTier.Relief: colors = 3; crates = 10; capacity = 21; hidden *= 0.5; sleepy = 0; break;
            }
            var pattern = LevelPatterns.Of(level, tier);
            switch (pattern)
            {
                case LevelPattern.Fog: hidden = 1; sleepy = 0; break;
                case LevelPattern.Sleepers: hidden *= 0.5; sleepy = 1; break;
                case LevelPattern.TightBelt: capacity -= TightBeltSlots; hidden = 0; sleepy = 0; spread = 0; break;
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
            }
            colors = Clamp(colors, 2, MaxColors);
            crates = Clamp(crates, colors, MaxCrates + piles * (LevelGenerator.MaxPile - 1)); // A pile takes one board place.
            capacity = Clamp(capacity, MinCapacity, MaxCapacity);

            switch (tier)
            {
                case LevelTier.SuperHard: return new LevelParams(tier, colors, crates, capacity, hidden, sleepy, spread, 0.15, 0.30, pattern, locks, piles, ties, covered, frozen, doubles, fuses, chameleons, chains, movers, rainbows);
                case LevelTier.Hard: return new LevelParams(tier, colors, crates, capacity, hidden, sleepy, spread, 0.40, 0.60, pattern, locks, piles, ties, covered, frozen, doubles, fuses, chameleons, chains, movers, rainbows);
                case LevelTier.Relief: return new LevelParams(tier, colors, crates, capacity, hidden, sleepy, spread, 0.90, 1.00, pattern, locks, piles, ties, covered, frozen, doubles, fuses, chameleons, chains, movers, rainbows);
                default: return new LevelParams(tier, colors, crates, capacity, hidden, sleepy, spread, 0.80, 1.00, pattern, locks, piles, ties, covered, frozen, doubles, fuses, chameleons, chains, movers, rainbows);
            }
        }

        private static int Clamp(int value, int min, int max) => value < min ? min : value > max ? max : value;
    }
}
