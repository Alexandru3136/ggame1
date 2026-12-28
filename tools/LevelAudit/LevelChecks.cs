using System;
using System.Collections.Generic;
using System.Linq;
using CatConveyor.Core;

namespace CatConveyor.LevelAudit
{
    /// <summary>Structural rules every catalog level must follow, whatever its win rate.</summary>
    public static class LevelChecks
    {
        public static string Text(LevelData d) =>
            d.Capacity + ";" + LevelText.FormatCrates(d) + ";" + LevelText.FormatBaskets(d) + (d.Puppy > 0 ? ";" + d.Puppy : "");

        /// <param name="p">The params of the tier the level was actually built with (a spike can fall back to relief).</param>
        public static List<string> Errors(LevelData d, LevelParams p, bool generated)
        {
            var e = new List<string>();
            if (!d.Board) e.Add("no board");
            foreach (var (col, c) in d.Crates.Select((col, c) => (col, c)))
                if (col.Count(s => !s.Piled) > LevelGenerator.MaxDepth) e.Add($"column {c} deeper than the board");
            if (d.Crates.Count(col => col.Count > 0 && !col[^1].Wall && col[^1].Way == Way.None && col[^1].Box == 0) < Math.Min(LevelBoards.LeastFront, d.Crates.Count)) e.Add("too few crates in the front row");
            foreach (var (col, c) in d.Crates.Select((col, c) => (col, c))) // Behind a gap nothing is in the front row.
                if (col.Count > 0 && col[^1].Wall && col.Any(s => s.Sleepy || s.Tied || s.Lock > 0 || s.Chameleon || s.Fuse > 0)) e.Add($"a sign of the front row behind the gap in column {c}");
            var cols = d.Crates.Select(col => col.Where(s => !s.Wall).ToList()).ToList();
            for (var c = 0; c < cols.Count; c++)
            {
                var piled = cols[c].Count(s => s.Piled);
                if (piled > LevelGenerator.MaxPile) e.Add($"pile of {piled} in column {c}");
            }
            var ties = cols.Count(col => col.Count > 0 && col[col.Count - 1].Tied);
            if (generated && ties != p.Ties) e.Add($"ties {ties} != {p.Ties}");
            var doubles = d.Doubled.Sum(col => col.Count(x => x));
            if (generated && (doubles > p.Doubles || doubles == 0 && p.Doubles > 0)) e.Add($"{doubles} double baskets for {p.Doubles} asked");
            var frozen = cols.Sum(col => col.Count(s => s.Frozen));
            if (generated && frozen > 0 != p.Frozen > 0) e.Add($"{frozen} frozen crates for a share of {p.Frozen}");
            var fuses = cols.Count(col => col.Count > 0 && col[col.Count - 1].Fuse > 0);
            if (generated && fuses != Math.Min(p.Fuses, cols.Count(col => col.Count > 0))) e.Add($"fuses {fuses} != {p.Fuses}");
            var chameleons = cols.Where(col => col.Count > 0 && col[col.Count - 1].Chameleon).Select(col => col[col.Count - 1].Coat).ToList();
            if (generated && (chameleons.Count > p.Chameleons || chameleons.Count == 1 || chameleons.Count == 0 && p.Chameleons > 0))
                e.Add($"{chameleons.Count} chameleon crates for {p.Chameleons} asked");
            if (chameleons.Distinct().Count() != chameleons.Count) e.Add("chameleon crates share a color");
            var chained = d.Chained.Sum(col => col.Count(n => n > 0));
            if (generated && chained != Math.Min(p.Chains, d.Baskets.Count(col => col.Count > 1))) e.Add($"{chained} chained baskets for {p.Chains} asked");
            var moving = d.Moving.Sum(col => col.Count(w => w != 0));
            if (generated && moving != Math.Min(p.Movers, d.Baskets.Count(col => col.Count > 1))) e.Add($"{moving} moving baskets for {p.Movers} asked");
            var rainbows = d.Rainbow.Sum(col => col.Count(r => r));
            if (generated && rainbows != p.Rainbows) e.Add($"{rainbows} rainbow baskets for {p.Rainbows} asked");
            var keys = d.Crates.Sum(col => col.Count(s => s.Key));
            if (generated && keys != p.Keys) e.Add($"{keys} key crates for {p.Keys} asked");
            var twins = d.Crates.Sum(col => col.Count(s => s.Twin > 0));
            if (generated && twins != 2 * p.Twins) e.Add($"{twins} twin crates for {p.Twins} pairs asked");
            var blinkers = d.Blinking.Sum(col => col.Count(b => b));
            if (generated && blinkers != p.Blinkers) e.Add($"{blinkers} blinking baskets for {p.Blinkers} asked");
            var turns = d.Crates.Sum(col => col.Count(s => s.Turn));
            if (generated && turns != p.Turns) e.Add($"{turns} turn crates for {p.Turns} asked");
            var glass = d.Crates.Sum(col => col.Count(s => s.Glass));
            if (generated && glass != p.Glass) e.Add($"{glass} glass crates for {p.Glass} asked");
            var portals = d.Crates.Sum(col => col.Count(s => s.Portal > 0));
            if (generated && portals != p.Portals) e.Add($"{portals} portal crates for {p.Portals} asked");
            var twoColor = d.Crates.Sum(col => col.Count(s => s.Second != null));
            if (generated && twoColor != 2 * p.TwoColor) e.Add($"{twoColor} two-color crates for {p.TwoColor} pairs asked");
            var clocks = d.Crates.Sum(col => col.Count(s => s.Clock > 0));
            if (generated && clocks != p.Clocks) e.Add($"{clocks} clock crates for {p.Clocks} asked");
            var impatient = d.Impatient.Sum(col => col.Count(s => s));
            if (generated && impatient != p.Impatient) e.Add($"{impatient} impatient baskets for {p.Impatient} asked");
            if (generated && d.Puppy != p.Puppy) e.Add($"a puppy for {d.Puppy} baskets, not {p.Puppy}");
            var masks = d.Crates.Sum(col => col.Count(s => s.Masked));
            if (generated && masks != p.Masks) e.Add($"{masks} crates of masked cats for {p.Masks} asked");
            var layers = d.Crates.Sum(col => col.Count(s => s.Under != null));
            if (generated && layers != p.Layers) e.Add($"{layers} two-layer crates for {p.Layers} asked");
            var linked = d.Linked.Sum(col => col.Count(n => n > 0));
            if (generated && linked != 2 * p.Linked) e.Add($"{linked} linked baskets for {p.Linked} pairs asked");
            var mixed = d.Mixed.Sum(col => col.Count(m => m != null));
            if (generated && mixed != 2 * p.Mixed) e.Add($"{mixed} mixed baskets for {p.Mixed} pairs asked");
            var shifters = d.Shifting.Sum(col => col.Count(s => s));
            if (generated && shifters != p.Shifters) e.Add($"{shifters} color baskets for {p.Shifters} asked");
            for (var c = 0; c < cols.Count; c++)
                for (var k = 0; k < cols[c].Count; k++)
                {
                    var front = k == cols[c].Count - 1;
                    if (front && cols[c][k].Hidden && !d.Crates[c][^1].Wall) e.Add($"hidden front crate in column {c}");
                    if (!front && cols[c][k].Sleepy) e.Add($"sleepy crate behind the front in column {c}");
                    if (cols[c][k].Hidden && cols[c][k].Sleepy) e.Add("crate both hidden and sleepy");
                }

            bool Sleepy(int c) => c >= 0 && c < cols.Count && cols[c].Count > 0 && cols[c][cols[c].Count - 1].Sleepy;
            bool Awake(int c) => c >= 0 && c < cols.Count && cols[c].Count > 0 && !Sleepy(c);
            var nonEmpty = Enumerable.Range(0, cols.Count).Count(c => cols[c].Count > 0);
            var sleepy = Enumerable.Range(0, cols.Count).Count(Sleepy);
            if (sleepy > 0 && sleepy >= nonEmpty) e.Add("every front crate sleepy");
            for (var c = 0; c < cols.Count; c++)
            {
                if (!Sleepy(c)) continue;
                if (Sleepy(c + 1)) e.Add("adjacent sleepy crates");
                if (!Awake(c - 1) && !Awake(c + 1)) e.Add("sleepy crate without an awake neighbor");
            }
            Pieces(d, p, generated, e);
            if (d.Baskets.Count != 4) e.Add("basket columns != 4");
            var waiting = d.Baskets.Sum(col => Math.Max(0, col.Count - 1));
            var covered = d.Covered.Sum(col => col.Count(x => x));
            if (generated && covered != (int)Math.Round(p.Covered * waiting)) e.Add($"covered baskets {covered} != {p.Covered:P0} of {waiting}");

            if (generated)
            {
                var coats = d.Crates.SelectMany(Loads).SelectMany(s => s.Under is Coat under ? new[] { s.Coat, under } : new[] { s.Coat }).ToList();
                if (coats.Distinct().Count() != p.Colors) e.Add($"colors {coats.Distinct().Count()} != {p.Colors}");
                if (coats.Count != p.Crates) e.Add($"crates {coats.Count} != {p.Crates}");
                if (d.Capacity != p.Capacity) e.Add($"capacity {d.Capacity} != {p.Capacity}");
                var counts = coats.GroupBy(x => x).Select(g => g.Count()).ToList();
                if (counts.Max() - counts.Min() > 1) e.Add("unbalanced colors");
            }

            var back = LevelText.Parse(d.Capacity, LevelText.FormatCrates(d), LevelText.FormatBaskets(d), d.Puppy);
            if (Text(back) != Text(d)) e.Add("text round trip differs");
            return e;
        }

        // A column's crates, those behind its gate counted twice.
        private static IEnumerable<CrateSpec> Loads(IReadOnlyList<CrateSpec> col)
        {
            var gate = col.Select((s, k) => s.Gate ? k : -1).DefaultIfEmpty(-1).Max();
            return col.SelectMany((s, k) => Enumerable.Repeat(s, s.Wall ? 0 : k < gate ? 2 : 1));
        }

        private static void Pieces(LevelData d, LevelParams p, bool generated, List<string> e)
        {
            if (!generated) return;
            var all = d.Crates.SelectMany(col => col).ToList();
            foreach (var (name, has, asked) in new[] { ("arrows", all.Count(s => s.Way != Way.None), p.Arrows), ("wooden crates", all.Count(s => s.Box > 0) / 4, p.Boxes),
                ("sacks", all.Count(s => s.Sack), p.Sacks), ("gates", all.Count(s => s.Gate) / 2, p.Gates) })
                if (has != asked) e.Add($"{has} {name} for {asked} asked");
        }
    }
}
