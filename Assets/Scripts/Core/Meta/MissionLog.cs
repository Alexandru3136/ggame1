using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// The player's progress on today's <see cref="Missions"/>: how far each one got, which were
    /// claimed, and the chest. A new day starts them again; a saved day after today (the clock was
    /// turned back) keeps the saved one, so turning the clock back gives no new missions. The day keeps the
    /// <see cref="MissionGates"/> it started with, so buying an accessory changes tomorrow's missions, not today's.
    /// </summary>
    public sealed class MissionLog
    {
        private readonly int[] progress = new int[Missions.PerDay];
        private readonly bool[] claimed = new bool[Missions.PerDay];
        private Mission[] today = Array.Empty<Mission>();

        /// <summary>The day the missions are for ("yyyy-MM-dd"); null before the first.</summary>
        public string Day { get; private set; }
        public MissionGates Gates { get; private set; }
        public bool BonusClaimed { get; private set; }
        public IReadOnlyList<Mission> Today => today;

        public int Progress(int i) => progress[i];
        public bool Done(int i) => i < today.Length && progress[i] >= today[i].Target;
        public bool Claimed(int i) => claimed[i];

        /// <summary>Today's missions not done yet (none before the first <see cref="Roll"/>).</summary>
        public int Left
        {
            get
            {
                var left = 0;
                for (var i = 0; i < today.Length; i++)
                    if (!Done(i)) left++;
                return left;
            }
        }
        public bool BonusReady => Day != null && Array.TrueForAll(claimed, c => c) && !BonusClaimed;

        /// <summary>A reward waits to be taken: the HUD button shows a dot. Asked every frame, so no LINQ.</summary>
        public bool AnythingToClaim
        {
            get
            {
                for (var i = 0; i < today.Length; i++)
                    if (Done(i) && !claimed[i]) return true;
                return BonusReady;
            }
        }

        /// <summary>Moves on to today's missions if a new day began.</summary>
        public void Roll(DateTime localNow, MissionGates gates = MissionGates.None)
        {
            var day = AdRules.Day(localNow);
            if (Day == day || (Day != null && AdRules.AheadOf(Day, localNow))) return;
            Start(day, gates);
            Array.Clear(progress, 0, progress.Length);
            Array.Clear(claimed, 0, claimed.Length);
            BonusClaimed = false;
        }

        /// <summary>
        /// Counts <paramref name="amount"/> towards the missions of <paramref name="kind"/>; a combo
        /// counts its length, the best one so far, and a color mission only baskets of its <paramref name="color"/>.
        /// Returns the missions this finished.
        /// </summary>
        public IReadOnlyList<Mission> Count(MissionKind kind, int amount = 1, Coat? color = null)
        {
            var finished = new List<Mission>();
            for (var i = 0; i < today.Length; i++)
            {
                if (today[i].Kind != kind || Done(i) || (kind == MissionKind.FillColor && color != today[i].Color)) continue;
                progress[i] = Math.Min(today[i].Target, kind == MissionKind.Combo ? Math.Max(progress[i], amount) : progress[i] + amount);
                if (Done(i)) finished.Add(today[i]);
            }
            return finished;
        }

        /// <summary>Claims a finished mission: its coins, or 0 if it is not finished or already claimed.</summary>
        public int Claim(int i)
        {
            if (!Done(i) || claimed[i]) return 0;
            claimed[i] = true;
            return today[i].Coins;
        }

        /// <summary>Opens the chest once every mission is claimed: its coins and booster; null before.</summary>
        public DailyGift? ClaimBonus()
        {
            if (!BonusReady) return null;
            BonusClaimed = true;
            return new DailyGift(Missions.BonusCoins, Missions.Bonus(Day));
        }

        /// <summary>The log as saved: {day, gates, progress, claimed, bonus}.</summary>
        public List<KeyValuePair<string, object>> Write() => new List<KeyValuePair<string, object>>
        {
            new KeyValuePair<string, object>("day", Day),
            new KeyValuePair<string, object>("gates", (long)Gates),
            new KeyValuePair<string, object>("progress", progress.Cast<object>().ToList()),
            new KeyValuePair<string, object>("claimed", claimed.Cast<object>().ToList()),
            new KeyValuePair<string, object>("bonus", BonusClaimed),
        };

        /// <summary>Reads a saved log; anything missing or broken reads as not started.</summary>
        public static MissionLog Read(object saved)
        {
            var log = new MissionLog();
            if (!(saved is Dictionary<string, object> map) || !(map.TryGetValue("day", out var day) && day is string d)) return log;
            log.Start(d, map.TryGetValue("gates", out var g) && g is long gates ? (MissionGates)(gates & 3) : MissionGates.None);
            if (map.TryGetValue("progress", out var p) && p is List<object> counts)
                for (var i = 0; i < Math.Min(counts.Count, Missions.PerDay); i++)
                    if (counts[i] is long n) log.progress[i] = (int)Math.Max(0, Math.Min(log.today[i].Target, n));
            if (map.TryGetValue("claimed", out var c) && c is List<object> flags)
                for (var i = 0; i < Math.Min(flags.Count, Missions.PerDay); i++)
                    log.claimed[i] = flags[i] is bool b && b && log.Done(i);
            log.BonusClaimed = map.TryGetValue("bonus", out var bonus) && bonus is bool taken && taken;
            return log;
        }

        private void Start(string day, MissionGates gates)
        {
            Day = day;
            Gates = gates;
            today = Missions.Of(day, gates);
        }
    }
}
