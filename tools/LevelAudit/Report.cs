using System;
using System.Collections.Generic;
using System.Linq;
using CatConveyor.Core;

namespace CatConveyor.LevelAudit
{
    /// <summary>Prints the audit: per-tier summaries, then the warnings, which never fail the run.</summary>
    public static class Report
    {
        public const double Drift = 0.15;

        public static void Summaries(IReadOnlyList<AuditRow> rows)
        {
            var last = rows[rows.Count - 1].Number;
            Group($"handcrafted 1-{HandcraftedLevels.Count}", rows.Where(r => r.Handcrafted));
            Group("ramp 21-200", rows.Where(r => !r.Handcrafted && r.Number <= 200));
            if (last > 200) Group($"steady 201-{last}", rows.Where(r => r.Number > 200));
            Console.WriteLine("handcrafted fresh: " + Join(rows.Where(r => r.Handcrafted).Select(r => $"{r.Number}:{r.Fresh:F2}"), " "));
        }

        public static void Warnings(IReadOnlyList<AuditRow> rows)
        {
            var generated = rows.Where(r => !r.Handcrafted).ToList();
            Line("selected out of band", generated.Where(r => !r.InBand).Select(r => $"{r.Number}({r.Tier},{r.Selected:F2})"));
            Line($"fresh below band-{Drift}", generated.Where(r => r.Fresh < r.Params.MinWin - Drift).Select(r => $"{r.Number}({r.Tier},{r.Fresh:F2})"));
            Line($"fresh above band+{Drift}", generated.Where(r => r.Fresh > r.Params.MaxWin + Drift).Select(r => $"{r.Number}({r.Tier},{r.Fresh:F2})"));
            Line("tier fallbacks", generated.Where(r => r.FellBack).Select(r => $"{r.Number}({DifficultyCurve.TierOf(r.Number)}->{r.Tier})"));
            Line("sawtooth inversions (want super hard < hard < normal per block)", Inversions(rows));
        }

        private static void Group(string label, IEnumerable<AuditRow> source)
        {
            Console.WriteLine($"== {label}");
            foreach (var g in source.GroupBy(r => r.Tier).OrderBy(g => g.Key))
            {
                var p = g.First().Params;
                var ms = g.Select(r => r.Ms).OrderBy(x => x).ToList();
                Console.WriteLine(
                    $"{g.Key,-9} n={g.Count(),4} band[{p.MinWin:F2}-{p.MaxWin:F2}] inBand={g.Count(r => r.InBand),4}" +
                    $" | fresh avg={g.Average(r => r.Fresh):F2} min={g.Min(r => r.Fresh):F2} max={g.Max(r => r.Fresh):F2}" +
                    $" | skilled avg={g.Average(r => r.Skilled):F2} min={g.Min(r => r.Skilled):F2}" +
                    $" | ms avg={ms.Average():F0} p99={ms[(int)(ms.Count * 0.99)]:F0} max={ms[ms.Count - 1]:F0}");
            }
        }

        // Each block of ten past the handcrafted levels: its x0 against its x5 against the mean of its normals.
        private static IEnumerable<string> Inversions(IReadOnlyList<AuditRow> rows)
        {
            foreach (var block in rows.Where(r => !r.Handcrafted).GroupBy(r => (r.Number - 1) / 10))
            {
                if (block.Count() < 10) continue;
                var hard = block.FirstOrDefault(r => r.Tier == LevelTier.Hard);
                var superHard = block.FirstOrDefault(r => r.Tier == LevelTier.SuperHard);
                var label = $"{block.Key * 10 + 1}-{block.Key * 10 + 10}";
                if (hard == null || superHard == null) { yield return $"{label}(spike fell back)"; continue; }
                var normal = block.Where(r => r.Tier == LevelTier.Normal).Average(r => r.Fresh);
                if (!(superHard.Fresh < hard.Fresh && hard.Fresh < normal))
                    yield return $"{label}(N{normal:F2},H{hard.Fresh:F2},SH{superHard.Fresh:F2})";
            }
        }

        public static void Line(string label, IEnumerable<string> items)
        {
            var list = items.ToList();
            Console.WriteLine($"{label}: {list.Count}{(list.Count > 0 ? " " + Join(list, ", ") : "")}");
        }

        private static string Join(IEnumerable<string> items, string separator) => string.Join(separator, items);
    }
}
