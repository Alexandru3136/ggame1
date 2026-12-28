using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    public readonly struct BotResult
    {
        public BotResult(GameStatus status, int ticks, int minFreeSlots)
        {
            Status = status;
            Ticks = ticks;
            MinFreeSlots = minFreeSlots;
        }

        /// <summary>Won or Lost; a stalled game (no progress possible) counts as Lost.</summary>
        public GameStatus Status { get; }
        public int Ticks { get; }
        /// <summary>Closest the belt came to capacity while cats were still waiting.</summary>
        public int MinFreeSlots { get; }
        public bool Won => Status == GameStatus.Won;
    }

    /// <summary>
    /// Simulated player for measuring difficulty. It sees only what a player sees (front crates, not
    /// the color of masked cats or of a sack, and active baskets), opens a crate when the last one has fully entered the belt and a whole crate
    /// fits (or nothing has dropped for a full rotation), and with probability <c>noise</c> picks a random crate. A fuse
    /// with <see cref="FuseWatch"/> steps or fewer left comes first, as a player watching it would.
    /// It uses no boosters and no continues.
    /// </summary>
    public static class LevelBot
    {
        public const int MaxTicks = 6000;
        public const int FuseWatch = 2;

        public static BotResult Play(LevelData level, BeltLayout layout, ulong seed, double noise)
        {
            var rng = new Rng(seed);
            var session = new GameSession(level, layout);
            var eyes = new Eyes(session);
            var idle = 0;
            var minFree = session.Capacity;
            while (session.Status == GameStatus.Playing && session.TickCount < MaxTicks)
            {
                var free = session.Capacity - session.Load;
                if (session.PendingCount == 0 && (free >= Crate.CatCount || idle >= layout.SlotCount))
                    if (eyes.Tap(rng, noise, idle >= layout.SlotCount ? int.MaxValue : free)) idle = 0;
                session.Tick();
                var dropped = session.ForgetEvents();
                idle = dropped ? 0 : idle + 1;
                if (session.PendingCount > 0) minFree = Math.Min(minFree, session.Capacity - session.Load);
            }
            var status = session.Status == GameStatus.Won ? GameStatus.Won : GameStatus.Lost;
            return new BotResult(status, session.TickCount, minFree);
        }

        /// <summary>Share of <paramref name="games"/> games the bot wins, each with its own seed.</summary>
        public static double WinRate(LevelData level, BeltLayout layout, int games, double noise, ulong seed)
        {
            var wins = 0;
            for (var g = 0; g < games; g++)
                if (Play(level, layout, seed + (ulong)g * 7919UL, noise).Won) wins++;
            return (double)wins / games;
        }

        // What the bot sees at a tap. It keeps its lists from one tap to the next and uses no LINQ: levels are made while
        // another is played, and the garbage of their thousands of games would stop that one's picture.
        private sealed class Eyes
        {
            private readonly GameSession session;
            private readonly List<int> options = new List<int>();
            private readonly int[] wanted = new int[Enum.GetValues(typeof(Coat)).Length]; // Active baskets that take each coat.

            public Eyes(GameSession session) => this.session = session;

            // Of the crates whose cats fit in free places, prefers the one whose coat most active baskets want; ties and noise are broken randomly.
            public bool Tap(Rng rng, double noise, int free)
            {
                options.Clear();
                for (var c = 0; c < session.CrateColumnCount; c++)
                {
                    var front = session.FrontCrate(c);
                    if (front != null && !front.Sleepy && front.Lock == 0 && !front.Glass && front.Cats <= free) options.Add(c);
                }
                if (options.Count == 0) return false;
                var lit = -1;
                foreach (var c in options)
                {
                    var fuse = session.FrontCrate(c).Fuse;
                    if (fuse > 0 && fuse <= FuseWatch && (lit < 0 || fuse < session.FrontCrate(lit).Fuse)) lit = c;
                }
                if (lit >= 0) return Opens(lit);
                if (rng.NextDouble() < noise) return Opens(options[rng.Next(options.Count)]);

                LookAtBaskets();
                int top = -1, ties = 0;
                foreach (var c in options)
                {
                    var score = Score(c);
                    if (score > top) (top, ties) = (score, 0);
                    if (score == top) ties++;
                }
                var pick = rng.Next(ties);
                foreach (var c in options)
                    if (Score(c) == top && pick-- == 0) return Opens(c);
                return false;
            }

            private bool Opens(int column) => session.TapCrate(column) == TapResult.Opened;

            private void LookAtBaskets()
            {
                Array.Clear(wanted, 0, wanted.Length);
                for (var c = 0; c < session.BasketColumnCount; c++)
                {
                    var basket = session.ActiveBasket(c);
                    if (basket == null || basket.IsFull || basket.Chain > 0 || basket.Rainbow || basket.Locked || basket.Shut) continue;
                    for (var coat = 0; coat < wanted.Length; coat++)
                        if (basket.Mix == null ? (int)basket.Coat == coat : basket.Wants((Coat)coat)) wanted[coat]++;
                }
            }

            private int Score(int column)
            {
                var crate = session.FrontCrate(column);
                return crate.Masked || crate.Sack ? 0 : wanted[(int)crate.Coat] + (crate.Second is Coat second ? wanted[(int)second] : 0);
            }
        }
    }
}
