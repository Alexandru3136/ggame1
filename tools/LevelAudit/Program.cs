using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using CatConveyor.Core;

namespace CatConveyor.LevelAudit
{
    /// <summary>
    /// Audits the level catalog. Hard checks (invariants, determinism, duplicates, a level the careful
    /// bot never wins) fail the run with exit code 1; drift from the win rate bands is a warning.
    /// </summary>
    public static class Program
    {
        private const int DeterminismEvery = 25;
        private static readonly int[] Extremes = { 10000, 1000000, int.MaxValue };

        public static int Main(string[] args)
        {
            var mode = args.Length > 0 ? args[0] : "quick";
            int last, fresh, skilled;
            switch (mode)
            {
                case "quick": last = 200; fresh = 50; skilled = 20; break;
                case "full": last = 1000; fresh = 200; skilled = 50; break;
                default:
                    Console.Error.WriteLine("usage: LevelAudit [quick|full] [last level]");
                    return 2;
            }
            if (args.Length > 1) last = int.Parse(args[1]);
            Console.WriteLine($"audit {mode}: levels 1-{last}, {fresh} casual and {skilled} careful games each");

            var total = Stopwatch.StartNew();
            var failures = new List<string>();
            var rows = new List<AuditRow>();
            var played = Enumerable.Range(1, last).AsParallel().AsOrdered().WithDegreeOfParallelism(Math.Max(1, Environment.ProcessorCount / 3)).Select(n =>
            {
                var watch = Stopwatch.StartNew();
                var level = LevelCatalog.Get(n);
                watch.Stop();
                return (Level: level, Row: new AuditRow(level,
                    LevelBot.WinRate(level.Data, BeltLayout.Default, fresh, LevelCatalog.CasualNoise, 999),
                    LevelBot.WinRate(level.Data, BeltLayout.Default, skilled, 0, 555),
                    watch.Elapsed.TotalMilliseconds));
            }).ToList();
            foreach (var (level, row) in played)
            {
                var n = level.Number;
                rows.Add(row);

                failures.AddRange(LevelChecks.Errors(level.Data, row.Params, !row.Handcrafted).Select(e => $"{n}: {e}"));
                if (n % DeterminismEvery == 0 && LevelChecks.Text(LevelCatalog.Get(n).Data) != row.Text) failures.Add($"{n}: not deterministic");
                if (row.Skilled == 0) failures.Add($"{n}: never won by the careful bot");
            }
            foreach (var group in rows.GroupBy(r => r.Text).Where(g => g.Count() > 1))
                failures.Add("same level: " + string.Join(" = ", group.Select(r => r.Number)));
            foreach (var n in Extremes)
            {
                var level = LevelCatalog.Get(n);
                var errors = LevelChecks.Errors(level.Data, DifficultyCurve.For(n, level.Tier), true);
                Console.WriteLine($"extreme {n}: {level.Tier} rate={level.WinRate:F2} errors={errors.Count}");
                failures.AddRange(errors.Select(e => $"{n}: {e}"));
            }

            Report.Summaries(rows);
            Report.Warnings(rows);
            Report.Line("FAILURES", failures);
            Console.WriteLine($"done in {total.Elapsed.TotalSeconds:F0} s");
            return failures.Count == 0 ? 0 : 1;
        }
    }
}
