using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// The one-time lessons; a booster's lesson ends with its first use, which is free, and a meta screen's
    /// (<see cref="MetaTips"/>) when the player opens it or the level it showed in ends.
    /// </summary>
    public enum Tutorial { FirstTap, HiddenCrate, SleepyCrate, FullBelt, AddSlots, Magnet, Shuffle, Collection, Capsules, Store, Missions, LockedCrate, CratePile, TiedCrates, CoveredBasket, FrozenCrate, DoubleBasket, Road, FuseCrate }

    /// <summary>
    /// A tutorial and the crate it points at: <see cref="Index"/> counts from the back of the column,
    /// <see cref="Pile"/> (-1) points at the pile behind it, <see cref="Basket"/> (-2) at the first
    /// covered basket of basket column <see cref="Column"/> and <see cref="Double"/> (-3) at its first double basket.
    /// </summary>
    public readonly struct TutorialHint
    {
        public const int Pile = -1, Basket = -2, Double = -3;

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
    public static class Tutorials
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
                var covered = Nearest(session, Tutorial.CoveredBasket, TutorialHint.Basket, b => b.Covered);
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
                var doubled = Nearest(session, Tutorial.DoubleBasket, TutorialHint.Double, b => b.Double);
                if (doubled != null) return doubled;
            }
            return seen.Contains(Tutorial.FuseCrate) ? null : Find(session, Tutorial.FuseCrate, (crate, front) => crate.Fuse > 0 && front);
        }

        // The column whose first such basket is nearest the front, so its arrow has a basket in sight
        // (a column's later baskets are off the screen); the leftmost of equals. Null if there is none.
        private static TutorialHint? Nearest(GameSession session, Tutorial tutorial, int index, Func<Basket, bool> such)
        {
            var (best, depth) = (-1, int.MaxValue);
            for (var c = 0; c < session.BasketColumnCount; c++)
            {
                var at = session.BasketColumn(c).TakeWhile(b => !such(b)).Count();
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
        /// The first booster not used yet that would help now, or null: Add Slots when the belt is two cats
        /// from full; once half the belt is taken, the magnet when it would pull a cat, then the shuffle when a
        /// basket waits for a coat that is nowhere to be seen.
        /// </summary>
        public static Booster? BoosterDue(GameSession session, ICollection<Tutorial> seen)
        {
            if (session.Status != GameStatus.Playing) return null;
            var load = session.Belt.Count;
            if (!seen.Contains(Tutorial.AddSlots) && session.CanAddSlots && load >= session.Capacity - 2) return Booster.AddSlots;
            if (load * 2 < session.Capacity) return null;
            if (!seen.Contains(Tutorial.Magnet) && session.CanMagnet) return Booster.Magnet;
            if (!seen.Contains(Tutorial.Shuffle) && session.HasIdleBasket) return Booster.Shuffle;
            return null;
        }

        /// <summary>The lesson a booster's first use ends.</summary>
        public static Tutorial Of(Booster booster) =>
            booster == Booster.AddSlots ? Tutorial.AddSlots : booster == Booster.Magnet ? Tutorial.Magnet : Tutorial.Shuffle;

        /// <summary>The save name of a tutorial.</summary>
        public static string Key(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.FirstTap: return "first_tap";
                case Tutorial.HiddenCrate: return "hidden_crate";
                case Tutorial.SleepyCrate: return "sleepy_crate";
                case Tutorial.LockedCrate: return "locked_crate";
                case Tutorial.CratePile: return "crate_pile";
                case Tutorial.TiedCrates: return "tied_crates";
                case Tutorial.CoveredBasket: return "covered_basket";
                case Tutorial.FrozenCrate: return "frozen_crate";
                case Tutorial.DoubleBasket: return "double_basket";
                case Tutorial.FuseCrate: return "fuse_crate";
                case Tutorial.FullBelt: return "full_belt";
                case Tutorial.AddSlots: return "booster_add_slots";
                case Tutorial.Magnet: return "booster_magnet";
                case Tutorial.Shuffle: return "booster_shuffle";
                case Tutorial.Collection: return "screen_collection";
                case Tutorial.Capsules: return "screen_capsules";
                case Tutorial.Missions: return "screen_missions";
                case Tutorial.Road: return "screen_road";
                default: return "screen_store";
            }
        }

        /// <summary>A tutorial's short name for analytics ("add_slots", "store"): its save name without the
        /// "booster_" or "screen_" part, so it fits GameAnalytics' 16 characters.</summary>
        public static string Name(Tutorial tutorial)
        {
            var key = Key(tutorial);
            return key.StartsWith("booster_") || key.StartsWith("screen_") ? key.Substring(key.IndexOf('_') + 1) : key;
        }

        /// <summary>The tutorials named in a save; unknown names are skipped.</summary>
        public static HashSet<Tutorial> Parse(IEnumerable<string> keys) =>
            new HashSet<Tutorial>(All.Where(t => keys.Contains(Key(t))));

        public static IReadOnlyList<Tutorial> All { get; } = (Tutorial[])System.Enum.GetValues(typeof(Tutorial));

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
                    if (match(column[k], k == column.Count - 1)) return new TutorialHint(tutorial, c, k);
            }
            return null;
        }
    }
}
