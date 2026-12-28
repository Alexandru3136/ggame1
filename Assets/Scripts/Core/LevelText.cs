using System;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Compact one-line level format: columns split by '|', tokens by spaces.
    /// Crates "B P R|R? Y? B2|G+ G+ P B" (each column back to front; ? hidden, * sleepy, a digit locked, + piled, ~ tied to the next column's front, # frozen, !5 a fuse of 5, @ a chameleon, =B a second layer of blue under it, - masked cats, v ^ < > an arrow, _ a sack, [1 under wooden crate 1; x a gate),
    /// baskets "R P? B2|B Y" (each column active first; ? covered, 2 double, =3 chained for 3 baskets, > or < moving right or left, &1 one of the first linked pair).
    /// </summary>
    public static class LevelText
    {
        /// <summary>Comes before the crates of a level with a board (<see cref="LevelData.Board"/>); "." is a gap in it.</summary>
        public const char BoardSign = '#';

        public static LevelData Parse(int capacity, string crates, string baskets, int puppy = 0) =>
            LevelData.Parse(capacity, Split(crates.TrimStart(BoardSign)), Split(baskets), puppy, crates.StartsWith(BoardSign.ToString()));

        public static string FormatCrates(LevelData level) =>
            (level.Board ? BoardSign.ToString() : "") + string.Join("|", level.Crates.Select(col => string.Join(" ", col.Select(FormatCrate))));

        public static string FormatBaskets(LevelData level) =>
            string.Join("|", level.Baskets.Select((col, c) => string.Join(" ", col.Select((coat, k) => level.Rainbow[c][k] ? "*" : level.Mixed[c][k] != null ? string.Join("/", level.Mixed[c][k].Select(CoatCodes.ToCode)) : CoatCodes.ToCode(coat) + (level.Covered[c][k] ? "?" : level.Doubled[c][k] ? "2" : level.Chained[c][k] > 0 ? "=" + level.Chained[c][k] : level.Moving[c][k] > 0 ? ">" : level.Moving[c][k] < 0 ? "<" : level.Locked[c][k] ? "%" : level.Blinking[c][k] ? "^" : level.Shifting[c][k] ? "@" : level.Impatient[c][k] ? "!" : level.Linked[c][k] > 0 ? "&" + level.Linked[c][k] : "")))));

        private static string FormatCrate(CrateSpec spec) =>
            spec.Gate ? "x" : spec.Wall ? "." : CoatCodes.ToCode(spec.Coat) + (spec.PieceSign ?? (spec.Hidden ? "?" : spec.Sleepy ? "*" : spec.Piled ? "+" : spec.Tied ? "~" : spec.Frozen ? "#" : spec.Fuse > 0 ? "!" + spec.Fuse : spec.Chameleon ? "@" : spec.Key ? "%" : spec.Twin > 0 ? "&" + spec.Twin : spec.Turn ? "/" : spec.Glass ? "$" : spec.Portal > 0 ? ">" + spec.Portal : spec.Second != null ? ":" + CoatCodes.ToCode(spec.Second.Value) : spec.Clock > 0 ? "^" + spec.Clock : spec.Under != null ? "=" + CoatCodes.ToCode(spec.Under.Value) : spec.Masked ? "-" : spec.Lock > 0 ? spec.Lock.ToString() : ""));

        private static string[][] Split(string text) =>
            text.Split('|').Select(col => col.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)).ToArray();
    }
}
