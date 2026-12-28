using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// The one-time lessons; a booster's lesson ends with its first use, which is free, and a meta screen's
    /// (<see cref="MetaTips"/>) when the player opens it or the level it showed in ends.
    /// </summary>
    public enum Tutorial { FirstTap, HiddenCrate, SleepyCrate, FullBelt, AddSlots, Magnet, Shuffle, Collection, Capsules, Store, Missions, LockedCrate, CratePile, TiedCrates, CoveredBasket, FrozenCrate, DoubleBasket, Road, FuseCrate, ChameleonCrate, ChainedBasket, MovingBasket, RainbowBasket, KeyCrate, TwinCrates, BlinkingBasket, TurnCrate, ColorBasket, GlassCrate, PortalCrate, TwoColorCrate, ClockCrate, ImpatientBasket, MixedBasket, LinkedBasket, LayeredCrate, BeltPuppy, MaskedCats, ArrowCrate, WoodenCrate, SurpriseSack, DoubleGate }

    /// <summary>
    /// A tutorial and the crate it points at: <see cref="Index"/> counts from the back of the column,
    /// <see cref="Pile"/> (-1) points at the pile behind it, <see cref="Basket"/> (-2) at the first
    /// covered basket of basket column <see cref="Column"/> <see cref="Double"/> (-3) at its first double basket and <see cref="Gate"/> (-5) at the gate standing on place <see cref="Column"/>.
    /// </summary>
    public readonly struct TutorialHint
    {
        public const int Pile = -1, Basket = -2, Double = -3, Puppy = -4, Gate = -5;

        public TutorialHint(Tutorial tutorial, int column, int index)
        {
            Tutorial = tutorial;
            Column = column;
            Index = index;
        }

        public Tutorial Tutorial { get; }
        public int Column { get; }
        public int Index { get; }
    }

    /// <summary>
    /// The one-time tutorials: the first tap on level 1, then each crate kind the first time a level
    /// has it, whatever its number, so a reordered catalog still teaches each element before it matters.
    /// The loss rule is taught during play instead, the first time a full belt starts its last lap.
    /// </summary>
    public static partial class Tutorials
    {
        /// <summary>The tutorial to show as level <paramref name="number"/> starts, or null.</summary>
        public static TutorialHint? Due(GameSession session, int number, ICollection<Tutorial> seen)
        {
            if (number == 1 && !seen.Contains(Tutorial.FirstTap)) return FirstTap(session);
            if (!seen.Contains(Tutorial.HiddenCrate))
            {
                var hidden = Find(session, Tutorial.HiddenCrate, (crate, front) => crate.Hidden && !front);
                if (hidden != null) return hidden;
            }
            if (!seen.Contains(Tutorial.SleepyCrate))
            {
                // A sleepy crate at the front shows the rule best: the player can tap its neighbor now.
                var sleepy = Find(session, Tutorial.SleepyCrate, (crate, front) => crate.Sleepy && front)
                    ?? Find(session, Tutorial.SleepyCrate, (crate, front) => crate.Sleepy);
                if (sleepy != null) return sleepy;
            }
            if (!seen.Contains(Tutorial.LockedCrate))
            {
                var locked = Find(session, Tutorial.LockedCrate, (crate, front) => crate.Lock > 0);
                if (locked != null) return locked;
            }
            if (!seen.Contains(Tutorial.CratePile))
                for (var c = 0; c < session.CrateColumnCount; c++)
                    if (session.PileCount(c) > 0) return new TutorialHint(Tutorial.CratePile, c, TutorialHint.Pile);
            if (!seen.Contains(Tutorial.TiedCrates))
            {
                var tied = Find(session, Tutorial.TiedCrates, (crate, front) => crate.Tie != null);
                if (tied != null) return tied;
            }
            if (!seen.Contains(Tutorial.CoveredBasket))
            {
                var covered = Nearest(session, Tutorial.CoveredBasket, TutorialHint.Basket);
                if (covered != null) return covered;
            }
            if (!seen.Contains(Tutorial.FrozenCrate))
            {
                // A frozen crate at the front shows the rule best: the player can crack it now.
                var frozen = Find(session, Tutorial.FrozenCrate, (crate, front) => crate.Frozen && front)
                    ?? Find(session, Tutorial.FrozenCrate, (crate, front) => crate.Frozen);
                if (frozen != null) return frozen;
            }
            if (!seen.Contains(Tutorial.DoubleBasket))
            {
                var doubled = Nearest(session, Tutorial.DoubleBasket, TutorialHint.Double);
                if (doubled != null) return doubled;
            }
            return Later(session, seen);
        }

        // The mechanics from the fuse crate on, in the order they come, each with the hint that points at it.
        private static TutorialHint? Later(GameSession session, ICollection<Tutorial> seen)
        {
            var hints = new (Tutorial Tutorial, Func<TutorialHint?> Hint)[]
            {
                (Tutorial.ArrowCrate, () => Find(session, Tutorial.ArrowCrate, (crate, front) => crate.Way != Way.None)),
                (Tutorial.WoodenCrate, () => session.Boxes.Any() ? new TutorialHint(Tutorial.WoodenCrate, session.BoxPlaces(session.Boxes.First())[0], 0) : (TutorialHint?)null),
                (Tutorial.SurpriseSack, () => Find(session, Tutorial.SurpriseSack, (crate, front) => crate.Sack)),
                (Tutorial.DoubleGate, () => session.Gates.Count > 0 ? new TutorialHint(Tutorial.DoubleGate, session.Gates[0], TutorialHint.Gate) : (TutorialHint?)null),
                (Tutorial.FuseCrate, () => Find(session, Tutorial.FuseCrate, (crate, front) => crate.Fuse > 0 && front)),
                (Tutorial.ChameleonCrate, () => Find(session, Tutorial.ChameleonCrate, (crate, front) => crate.Chameleon && front)),
                (Tutorial.ChainedBasket, () => Nearest(session, Tutorial.ChainedBasket, TutorialHint.Basket)),
                (Tutorial.MovingBasket, () => Nearest(session, Tutorial.MovingBasket, TutorialHint.Basket)),
                (Tutorial.RainbowBasket, () => Nearest(session, Tutorial.RainbowBasket, TutorialHint.Basket)),
                (Tutorial.KeyCrate, () => Find(session, Tutorial.KeyCrate, (crate, front) => crate.Key)),
                (Tutorial.TwinCrates, () => Find(session, Tutorial.TwinCrates, (crate, front) => crate.Twin > 0 && front)),
                (Tutorial.BlinkingBasket, () => Nearest(session, Tutorial.BlinkingBasket, TutorialHint.Basket)),
                (Tutorial.TurnCrate, () => Find(session, Tutorial.TurnCrate, (crate, front) => crate.Turn && front)),
                (Tutorial.ColorBasket, () => Nearest(session, Tutorial.ColorBasket, TutorialHint.Basket)),
                (Tutorial.GlassCrate, () => Find(session, Tutorial.GlassCrate, (crate, front) => crate.Glass && front)
                    ?? Find(session, Tutorial.GlassCrate, (crate, front) => crate.Glass)),
                (Tutorial.PortalCrate, () => Find(session, Tutorial.PortalCrate, (crate, front) => crate.Portal > 0 && front)
                    ?? Find(session, Tutorial.PortalCrate, (crate, front) => crate.Portal > 0)),
                (Tutorial.TwoColorCrate, () => Find(session, Tutorial.TwoColorCrate, (crate, front) => crate.Second != null && front)
                    ?? Find(session, Tutorial.TwoColorCrate, (crate, front) => crate.Second != null)),
                (Tutorial.ClockCrate, () => Find(session, Tutorial.ClockCrate, (crate, front) => crate.Timed && front)
                    ?? Find(session, Tutorial.ClockCrate, (crate, front) => crate.Timed)),
                (Tutorial.ImpatientBasket, () => Nearest(session, Tutorial.ImpatientBasket, TutorialHint.Basket)),
                (Tutorial.MixedBasket, () => Nearest(session, Tutorial.MixedBasket, TutorialHint.Basket)),
                (Tutorial.LinkedBasket, () => Nearest(session, Tutorial.LinkedBasket, TutorialHint.Basket)),
                (Tutorial.LayeredCrate, () => Find(session, Tutorial.LayeredCrate, (crate, front) => crate.Under != null && front)
                    ?? Find(session, Tutorial.LayeredCrate, (crate, front) => crate.Under != null)),
                (Tutorial.BeltPuppy, () => session.PuppyStay > 0 ? new TutorialHint(Tutorial.BeltPuppy, 0, TutorialHint.Puppy) : (TutorialHint?)null),
                (Tutorial.MaskedCats, () => Find(session, Tutorial.MaskedCats, (crate, front) => crate.Masked && front)
                    ?? Find(session, Tutorial.MaskedCats, (crate, front) => crate.Masked)),
            };
            foreach (var (tutorial, hint) in hints)
                if (!seen.Contains(tutorial) && hint() is TutorialHint due) return due;
            return null;
        }

        // The column whose first such basket is nearest the front, so its arrow has a basket in sight
        // (a column's later baskets are off the screen); the leftmost of equals. Null if there is none.
        private static TutorialHint? Nearest(GameSession session, Tutorial tutorial, int index)
        {
            var (best, depth) = (-1, int.MaxValue);
            for (var c = 0; c < session.BasketColumnCount; c++)
            {
                var at = session.BasketColumn(c).TakeWhile(b => !Shows(tutorial, b)).Count();
                if (at < session.BasketColumn(c).Count && at < depth) (best, depth) = (c, at);
            }
            return best < 0 ? (TutorialHint?)null : new TutorialHint(tutorial, best, index);
        }

        /// <summary>
        /// True the first time the belt is full with no drop: the level is lost if that lasts one lap, and
        /// the game stops to say so.
        /// </summary>
        public static bool FullBeltDue(GameSession session, ICollection<Tutorial> seen) =>
            session.Status == GameStatus.Playing && session.TicksWithoutDrop > 0 && !seen.Contains(Tutorial.FullBelt);

        /// <summary>
        /// The first booster not used yet that would help now, or null: sending cats home when the belt is a crate
        /// from full; once half the belt is taken, the magnet when it would pull a cat, then the shuffle when a
        /// basket waits for a coat that is nowhere to be seen.
        /// </summary>
        public static Booster? BoosterDue(GameSession session, ICollection<Tutorial> seen)
        {
            if (session.Status != GameStatus.Playing) return null;
            var load = session.Load;
            if (!seen.Contains(Tutorial.AddSlots) && session.CanSendHome && load > session.Capacity - Crate.CatCount) return Booster.AddSlots;
            if (load * 2 < session.Capacity) return null;
            if (!seen.Contains(Tutorial.Magnet) && session.CanMagnet) return Booster.Magnet;
            if (!seen.Contains(Tutorial.Shuffle) && session.HasIdleBasket) return Booster.Shuffle;
            return null;
        }

        /// <summary>The lesson a booster's first use ends.</summary>
        public static Tutorial Of(Booster booster) =>
            booster == Booster.AddSlots ? Tutorial.AddSlots : booster == Booster.Magnet ? Tutorial.Magnet : Tutorial.Shuffle;

        // Points at a front crate a basket wants, so the first tap already drops cats.
        private static TutorialHint? FirstTap(GameSession session)
        {
            var wanted = Enumerable.Range(0, session.BasketColumnCount).Select(session.ActiveBasket)
                .Where(b => b != null).Select(b => b.Coat).ToList();
            var columns = Enumerable.Range(0, session.CrateColumnCount)
                .Where(c => session.FrontCrate(c) != null && !session.FrontCrate(c).Sleepy && session.FrontCrate(c).Lock == 0).ToList();
            if (columns.Count == 0) return null;
            var column = columns.Where(c => wanted.Contains(session.FrontCrate(c).Coat)).DefaultIfEmpty(columns[0]).First();
            return new TutorialHint(Tutorial.FirstTap, column, session.CrateColumn(column).Count - 1);
        }

        private static TutorialHint? Find(GameSession session, Tutorial tutorial, System.Func<Crate, bool, bool> match)
        {
            for (var c = 0; c < session.CrateColumnCount; c++)
            {
                var column = session.CrateColumn(c);
                for (var k = column.Count - 1; k >= 0; k--)
                    if (match(column[k], column[k] == session.FrontCrate(c))) return new TutorialHint(tutorial, c, k);
            }
            return null;
        }
    }
}
