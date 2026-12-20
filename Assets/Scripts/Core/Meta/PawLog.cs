using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>
    /// The player's paw week (<see cref="PawWeek"/>): the paws so far and the prizes taken, in
    /// order. A new week starts again from nothing, and a prize not taken by Sunday is lost; a saved
    /// week after this one (the clock was turned back) is kept, so turning the clock back gives no
    /// new week.
    /// </summary>
    public sealed class PawLog
    {
        /// <summary>The week, by its Monday ("yyyy-MM-dd"); null before the first.</summary>
        public string Week { get; private set; }
        public int Paws { get; private set; }
        /// <summary>How many prizes were taken; the next one is <see cref="PawWeek.Steps"/>[Taken].</summary>
        public int Taken { get; private set; }

        public bool Finished => Taken >= PawWeek.Steps.Count;
        /// <summary>The next prize can be taken. Asked every frame by the HUD.</summary>
        public bool Ready => Week != null && !Finished && Paws >= PawWeek.Steps[Taken].Paws;

        /// <summary>Moves on to this week if a new one began.</summary>
        public void Roll(DateTime localNow)
        {
            var week = PawWeek.Week(localNow);
            if (Week == week || (Week != null && AdRules.AheadOf(Week, localNow))) return;
            Week = week;
            Paws = Taken = 0;
        }

        /// <summary>Adds paws, up to the last prize's; true if this made a prize ready.</summary>
        public bool Add(int paws)
        {
            if (Week == null || paws <= 0) return false;
            var was = Ready;
            Paws = Math.Min(PawWeek.MaxPaws, Paws + paws);
            return !was && Ready;
        }

        /// <summary>Takes the next prize: its coins and booster; null if it is not ready.</summary>
        public DailyGift? Claim()
        {
            if (!Ready) return null;
            var gift = new DailyGift(PawWeek.Steps[Taken].Coins, PawWeek.Prize(Week, Taken));
            Taken++;
            return gift;
        }

        /// <summary>The log as saved: {week, paws, taken}.</summary>
        public List<KeyValuePair<string, object>> Write() => new List<KeyValuePair<string, object>>
        {
            new KeyValuePair<string, object>("week", Week),
            new KeyValuePair<string, object>("paws", Paws),
            new KeyValuePair<string, object>("taken", Taken),
        };

        /// <summary>Reads a saved log; anything missing or broken reads as not started, and no prize counts as taken without its paws.</summary>
        public static PawLog Read(object saved)
        {
            var log = new PawLog();
            if (!(saved is Dictionary<string, object> map) || !(map.TryGetValue("week", out var week) && week is string w)) return log;
            log.Week = w;
            if (map.TryGetValue("paws", out var p) && p is long paws) log.Paws = (int)Math.Max(0, Math.Min(PawWeek.MaxPaws, paws));
            if (map.TryGetValue("taken", out var t) && t is long taken)
            {
                log.Taken = (int)Math.Max(0, Math.Min(PawWeek.Steps.Count, taken));
                while (log.Taken > 0 && PawWeek.Steps[log.Taken - 1].Paws > log.Paws) log.Taken--;
            }
            return log;
        }
    }
}
