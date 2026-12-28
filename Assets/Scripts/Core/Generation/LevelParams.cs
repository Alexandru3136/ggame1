using System;

namespace CatConveyor.Core
{
    public enum LevelTier { Normal, Relief, Hard, SuperHard }

    /// <summary>Generator knobs for one level, plus the casual-bot win rate band it must land in.</summary>
    public readonly struct LevelParams
    {
        public LevelParams(LevelTier tier, int colors, int crates, int capacity, double hiddenRatio, double sleepyRatio, double spread, double minWin, double maxWin,
            LevelPattern pattern = LevelPattern.Plain, int locks = 0, int piles = 0, int ties = 0, double covered = 0, double frozen = 0, int doubles = 0,
            int fuses = 0, int chameleons = 0, int chains = 0, int movers = 0, int rainbows = 0, int keys = 0, int twins = 0, int blinkers = 0, int turns = 0, int shifters = 0, int glass = 0, int portals = 0, int twoColor = 0, int clocks = 0, int impatient = 0, int mixed = 0, int linked = 0, int layers = 0, int puppy = 0, int masks = 0,
            int arrows = 0, int boxes = 0, int sacks = 0, int gates = 0)
        {
            Arrows = arrows;
            Boxes = boxes;
            Sacks = sacks;
            Gates = gates;
            Masks = masks;
            Puppy = puppy;
            Layers = layers;
            Linked = linked;
            Mixed = mixed;
            Impatient = impatient;
            Clocks = clocks;
            TwoColor = twoColor;
            Portals = portals;
            Glass = glass;
            Shifters = shifters;
            Turns = turns;
            Blinkers = blinkers;
            Twins = twins;
            Keys = keys;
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
        /// <summary>Key crates, each with a locked basket to open (<see cref="Basket.Locked"/>).</summary>
        public int Keys { get; }
        /// <summary>Pairs of twin crates (<see cref="CrateSpec.Twin"/>).</summary>
        public int Twins { get; }
        /// <summary>Blinking baskets, one a column (<see cref="Basket.Blink"/>).</summary>
        public int Blinkers { get; }
        /// <summary>Turn crates (<see cref="CrateSpec.Turn"/>).</summary>
        public int Turns { get; }
        /// <summary>Color baskets added (<see cref="Basket.Shift"/>).</summary>
        public int Shifters { get; }
        /// <summary>Glass crates added (<see cref="CrateSpec.Glass"/>).</summary>
        public int Glass { get; }
        /// <summary>Portal crates added (<see cref="CrateSpec.Portal"/>).</summary>
        public int Portals { get; }
        /// <summary>Pairs of two-color crates added (<see cref="CrateSpec.Second"/>).</summary>
        public int TwoColor { get; }
        /// <summary>Clock crates added (<see cref="CrateSpec.Clock"/>).</summary>
        public int Clocks { get; }
        /// <summary>Impatient baskets (<see cref="Basket.Patience"/>).</summary>
        public int Impatient { get; }
        /// <summary>Pairs of mixed baskets (<see cref="Basket.Mix"/>).</summary>
        public int Mixed { get; }
        /// <summary>Pairs of linked baskets (<see cref="Basket.Partner"/>).</summary>
        public int Linked { get; }
        /// <summary>Two-layer crates (<see cref="CrateSpec.Under"/>), each made of two of the level's crates.</summary>
        public int Layers { get; }
        /// <summary>Baskets a puppy on the belt stays for (<see cref="LevelData.Puppy"/>); 0 for none.</summary>
        public int Puppy { get; }
        /// <summary>Crates of masked cats (<see cref="CrateSpec.Masked"/>).</summary>
        public int Masks { get; }
        /// <summary>Crates with an arrow (<see cref="CrateSpec.Way"/>), as many as there is room for up to this.</summary>
        public int Arrows { get; }
        /// <summary>Wooden crates (<see cref="CrateSpec.Box"/>), each over four crates.</summary>
        public int Boxes { get; }
        /// <summary>Crates in a sack (<see cref="CrateSpec.Sack"/>).</summary>
        public int Sacks { get; }
        /// <summary>Gates (<see cref="CrateSpec.Gate"/>), 0 or 1: the crates behind it count twice in <see cref="Crates"/>.</summary>
        public int Gates { get; }
        /// <summary>Whether the level has any of the four pieces of the board (<see cref="LevelPieces"/>).</summary>
        public bool HasPieces => Arrows + Boxes + Sacks + Gates > 0;
    }
}
