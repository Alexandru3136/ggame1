namespace CatConveyor.Core
{
    /// <summary>The face a cat makes; the shell color still decides play.</summary>
    public enum Mood { Normal, Happy, Sleepy, Grumpy }

    /// <summary>
    /// When cats change faces: happy in a basket and on a win; grumpy after a whole lap without a
    /// basket, and all of them when the belt is nearly full or the level is lost; sleepy when the
    /// player has not tapped for a while, a gentle hint to tap.
    /// </summary>
    public static class Moods
    {
        /// <summary>Free belt places at or under which the belt counts as nearly full.</summary>
        public const int NearlyFullFree = 2;

        /// <summary>Seconds without a tap before cats on the belt doze off.</summary>
        public const double SleepyAfterSeconds = 6;

        /// <summary>Cats sit happily in their basket.</summary>
        public const Mood InBasket = Mood.Happy;

        public static bool NearlyFull(GameSession session) => session.Capacity - session.Belt.Count <= NearlyFullFree;

        /// <summary>The mood of a cat riding the belt, <paramref name="idleSeconds"/> after the player's last tap.</summary>
        public static Mood OnBelt(Cat cat, GameSession session, double idleSeconds)
        {
            if (session.Status == GameStatus.Won) return Mood.Happy;
            if (session.Status == GameStatus.Lost || NearlyFull(session) || cat.Age >= session.Belt.SlotCount) return Mood.Grumpy;
            return idleSeconds >= SleepyAfterSeconds ? Mood.Sleepy : Mood.Normal;
        }
    }
}
