using System.Collections.Generic;
using System.Linq;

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
    /// the color of masked cats, and active baskets), opens a crate when the last one has fully entered the belt and a whole crate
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
            var idle = 0;
            var minFree = session.Capacity;
            while (session.Status == GameStatus.Playing && session.TickCount < MaxTicks)
            {
                var free = session.Capacity - session.Load;
                if (session.PendingCount == 0 && (free >= Crate.CatCount || idle >= layout.SlotCount))
                    if (TapChoice(session, rng, noise)) idle = 0;
                session.Tick();
                var dropped = session.DrainEvents().Any(e => e.Type == GameEventType.CatDropped);
                idle = dropped ? 0 : idle + 1;
                if (session.PendingCount > 0) minFree = System.Math.Min(minFree, session.Capacity - session.Load);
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

        // Prefers the crate whose coat most active baskets want; ties and noise are broken randomly.
        private static bool TapChoice(GameSession session, Rng rng, double noise)
        {
            var options = new List<int>();
            for (var c = 0; c < session.CrateColumnCount; c++)
            {
                var front = session.FrontCrate(c);
                if (front != null && !front.Sleepy && front.Lock == 0 && !front.Glass) options.Add(c);
            }
            if (options.Count == 0) return false;
            var lit = options.Where(c => session.FrontCrate(c).Fuse > 0 && session.FrontCrate(c).Fuse <= FuseWatch).ToList();
            if (lit.Count > 0) return session.TapCrate(lit.OrderBy(c => session.FrontCrate(c).Fuse).First()) == TapResult.Opened;
            if (rng.NextDouble() < noise) return session.TapCrate(options[rng.Next(options.Count)]) == TapResult.Opened;

            var wanted = new Dictionary<Coat, int>();
            for (var c = 0; c < session.BasketColumnCount; c++)
            {
                var basket = session.ActiveBasket(c);
                if (basket == null || basket.IsFull || basket.Chain > 0 || basket.Rainbow || basket.Locked || basket.Shut) continue;
                foreach (var coat in basket.Mix == null ? new[] { basket.Coat } : basket.Mix.Distinct().Where(basket.Wants))
                    wanted[coat] = (wanted.TryGetValue(coat, out var n) ? n : 0) + 1;
            }
            int Want(Coat coat) => wanted.TryGetValue(coat, out var n) ? n : 0;
            int Score(int c) => session.FrontCrate(c).Masked ? 0 : Want(session.FrontCrate(c).Coat) + (session.FrontCrate(c).Second is Coat second ? Want(second) : 0);
            var top = options.Max(Score);
            var best = options.Where(c => Score(c) == top).ToList();
            return session.TapCrate(best[rng.Next(best.Count)]) == TapResult.Opened;
        }
    }
}
