using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// The cat road: the levels in chapters, each a place the cats pass through (<see cref="Texts.Place"/>),
    /// with a prize of coins and a booster at its end, and a capsule every fourth chapter, taken on the
    /// road screen in order. Chapters grow
    /// from 10 levels to 25, so the first prize comes early and the later ones every day or two
    /// (RELEASE_AUDIT M13). A chapter is done once the player reached the level after its last.
    /// </summary>
    public static class Chapters
    {
        /// <summary>The longest chapter, in levels; every chapter's size is a multiple of five.</summary>
        public const int MaxSize = 25;

        /// <summary>The levels in a chapter (from 0): 10, 15, 20, then 25.</summary>
        public static int Size(int chapter) => Math.Min(10 + 5 * Math.Max(0, chapter), MaxSize);

        /// <summary>A chapter's first level.</summary>
        public static int First(int chapter)
        {
            var first = 1;
            for (var c = 0; c < chapter; c++) first += Size(c);
            return first;
        }

        /// <summary>A chapter's last level, the one whose win ends it.</summary>
        public static int Last(int chapter) => First(chapter) + Size(chapter) - 1;

        /// <summary>The chapter a level is in; for the level the player is on, also the chapters already done.</summary>
        public static int Of(int level)
        {
            var (chapter, last) = (0, Size(0));
            while (last < level) last += Size(++chapter);
            return chapter;
        }

        /// <summary>Whether a won level ends its chapter.</summary>
        public static bool Ends(int level) => level >= 1 && Last(Of(level)) == level;

        /// <summary>A chapter's prize: 150 coins, 50 more each chapter up to 500, and a booster in turn.</summary>
        public static DailyGift Prize(int chapter) =>
            new DailyGift(Math.Min(150 + 50 * chapter, 500), BoosterInventory.All[chapter % BoosterInventory.All.Count]);

        /// <summary>Every fourth chapter's prize brings a capsule too, opened free from the capsule machine.</summary>
        public static bool Capsule(int chapter) => chapter % 4 == 3;

        /// <summary>Whether a done chapter's prize waits, <paramref name="taken"/> prizes being taken.</summary>
        public static bool Ready(int reached, int taken) => taken < Of(reached);
    }
}
