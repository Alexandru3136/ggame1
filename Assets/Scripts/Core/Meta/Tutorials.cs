using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    public enum Tutorial { FirstTap, HiddenCrate, SleepyCrate, FullBelt }

    /// <summary>A tutorial and the crate it points at: <see cref="Index"/> counts from the back of the column.</summary>
    public readonly struct TutorialHint
    {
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
                return Find(session, Tutorial.SleepyCrate, (crate, front) => crate.Sleepy && front)
                    ?? Find(session, Tutorial.SleepyCrate, (crate, front) => crate.Sleepy);
            }
            return null;
        }

        /// <summary>
        /// True the first time the belt is full with no drop: the level is lost if that lasts one lap, and
        /// the game stops to say so.
        /// </summary>
        public static bool FullBeltDue(GameSession session, ICollection<Tutorial> seen) =>
            session.Status == GameStatus.Playing && session.TicksWithoutDrop > 0 && !seen.Contains(Tutorial.FullBelt);

        /// <summary>The save name of a tutorial.</summary>
        public static string Key(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.FirstTap: return "first_tap";
                case Tutorial.HiddenCrate: return "hidden_crate";
                case Tutorial.SleepyCrate: return "sleepy_crate";
                default: return "full_belt";
            }
        }

        /// <summary>The tutorials named in a save; unknown names are skipped.</summary>
        public static HashSet<Tutorial> Parse(IEnumerable<string> keys) =>
            new HashSet<Tutorial>(All.Where(t => keys.Contains(Key(t))));

        public static IReadOnlyList<Tutorial> All { get; } =
            new[] { Tutorial.FirstTap, Tutorial.HiddenCrate, Tutorial.SleepyCrate, Tutorial.FullBelt };

        // Points at a front crate a basket wants, so the first tap already drops cats.
        private static TutorialHint? FirstTap(GameSession session)
        {
            var wanted = Enumerable.Range(0, session.BasketColumnCount).Select(session.ActiveBasket)
                .Where(b => b != null).Select(b => b.Coat).ToList();
            var columns = Enumerable.Range(0, session.CrateColumnCount)
                .Where(c => session.FrontCrate(c) != null && !session.FrontCrate(c).Sleepy).ToList();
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
