namespace CatConveyor.Core
{
    /// <summary>
    /// When the game asks the store for its rating card (Google Play's in-app review, Apple's
    /// review prompt): on a happy moment, rarely. The player has won <see cref="Streak"/> levels in a
    /// row, is past level <see cref="FirstLevel"/>, no ad comes next, and the game has not asked in this
    /// version. The stores add their own limits and may show nothing.
    /// </summary>
    public static class ReviewAsk
    {
        /// <summary>Wins in a row before the game asks.</summary>
        public const int Streak = 3;
        /// <summary>The first won level the game may ask after; the player knows the game by then.</summary>
        public const int FirstLevel = 12;

        /// <summary>Whether to ask now, on leaving a won level.</summary>
        /// <param name="wonLevel">The level just won.</param>
        /// <param name="winStreak">Levels won in a row, this one counted.</param>
        /// <param name="adNext">An interstitial shows before the next level.</param>
        /// <param name="version">This build's version.</param>
        /// <param name="askedIn">The version the game last asked in; null if never.</param>
        public static bool Due(int wonLevel, int winStreak, bool adNext, string version, string askedIn) =>
            !adNext && wonLevel >= FirstLevel && winStreak >= Streak && version != askedIn;
    }
}
