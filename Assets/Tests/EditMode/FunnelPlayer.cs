using System;
using System.Collections.Generic;
using System.Linq;
using CatConveyor.Machine;

namespace CatConveyor.Core.Tests
{
    /// <summary>
    /// Plays a level through the funnel like the noise-free difficulty bot: it opens a crate when its
    /// cats fit, or after a whole belt turn without a drop, and prefers the coat the active baskets
    /// want, breaking ties at random. On a loss it takes up to <see cref="Continues"/> continues.
    /// </summary>
    internal static class FunnelPlayer
    {
        public const float Frame = 1 / 60f;
        public const int Continues = 2;
        public const int MaxFrames = 60 * 600;

        public static GameStatus Play(LevelData level, int seed, Action<MachineDriver> afterFrame = null)
        {
            var driver = new MachineDriver(level, seed);
            var s = driver.Session;
            var rng = new Rng((ulong)seed);
            var idle = 0;
            var left = Continues;
            for (var frame = 0; frame < MaxFrames && s.Status != GameStatus.Won; frame++)
            {
                if (s.Status == GameStatus.Lost && (left-- == 0 || !s.Continue())) break;
                var fits = s.Capacity - s.Belt.Count >= Crate.CatCount;
                if (s.Waiting.Count == 0 && (fits || idle >= s.Belt.SlotCount) && TapWanted(driver, rng)) idle = 0;

                var ticks = s.TickCount;
                driver.Advance(Frame);
                var dropped = s.DrainEvents().Any(e => e.Type == GameEventType.CatDropped);
                idle = dropped ? 0 : idle + (s.TickCount - ticks);
                afterFrame?.Invoke(driver);
            }
            return s.Status;
        }

        private static bool TapWanted(MachineDriver driver, Rng rng)
        {
            var s = driver.Session;
            var open = Enumerable.Range(0, s.CrateColumnCount).Where(c => s.FrontCrate(c) != null && !s.FrontCrate(c).Sleepy && s.FrontCrate(c).Lock == 0 && !s.FrontCrate(c).Glass).ToList();
            if (open.Count == 0) return false;
            var wanted = new List<Coat>();
            for (var c = 0; c < s.BasketColumnCount; c++)
                if (s.ActiveBasket(c) != null) wanted.Add(s.ActiveBasket(c).Coat);
            int Score(int c) => wanted.Count(w => w == s.FrontCrate(c).Coat);
            var top = open.Max(Score);
            var best = open.Where(c => Score(c) == top).ToList();
            driver.Tap(best[rng.Next(best.Count)]);
            return true;
        }
    }
}
