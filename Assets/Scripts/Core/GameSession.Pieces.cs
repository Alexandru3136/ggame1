using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>The pieces of the board: arrows (<see cref="CrateSpec.Way"/>), wooden crates (<see cref="CrateSpec.Box"/>) and gates (<see cref="CrateSpec.Gate"/>).</summary>
    public sealed partial class GameSession
    {
        /// <summary>The crates a wooden crate takes, opened beside it, before it bursts.</summary>
        public const int BoxHits = 3;

        private sealed class Box
        {
            public int Number, Left = BoxHits;
            public int[] Places;
            public bool Has(int place) => System.Array.IndexOf(Places, place) >= 0;
        }

        private readonly List<Box> boxes = new List<Box>();
        private int[] gates = new int[0];

        /// <summary>The places a gate stands on, from the front, those of a pair one after the other; no crate stands there.</summary>
        public IReadOnlyList<int> Gates => gates;

        /// <summary>The gate a crate on that place pours through, in front of it in its column; -1 for none.</summary>
        public int GateOf(int place)
        {
            foreach (var gate in gates)
                if (gate < place && gate % Across == place % Across) return gate;
            return -1;
        }

        /// <summary>The wooden crates of the level, burst or not, by number.</summary>
        public IEnumerable<int> Boxes => boxes.Select(b => b.Number);
        /// <summary>The four places under a wooden crate, the lowest number first.</summary>
        public IReadOnlyList<int> BoxPlaces(int number) => boxes.First(b => b.Number == number).Places;
        /// <summary>How many crates a wooden crate still takes, <see cref="BoxHits"/> at the start; 0 once it burst.</summary>
        public int BoxLeft(int number) => boxes.First(b => b.Number == number).Left;

        /// <summary>Whether a place lies under a wooden crate that has not burst.</summary>
        public bool Boxed(int place)
        {
            foreach (var box in boxes) // No LINQ: the bot asks thousands of times.
                if (box.Left > 0 && box.Has(place)) return true;
            return false;
        }

        // The place next to one on that side; the level's checks keep an arrow on the board.
        private int Toward(int place, Way way) =>
            way == Way.Front ? place - Across : way == Way.Back ? place + Across : way == Way.Left ? place - 1 : place + 1;

        // Finds the wooden crates and the gates of a level just laid, and the crates whose cats come out twice.
        private void SetPieces(LevelData level)
        {
            var under = new SortedDictionary<int, List<int>>();
            var stands = new List<int>();
            for (var c = 0; c < Across; c++)
            {
                var column = level.Crates[c];
                for (var k = 0; k < column.Count; k++)
                {
                    var place = (column.Count - 1 - k) * Across + c;
                    if (column[k].Gate) stands.Add(place);
                    if (column[k].Box == 0) continue;
                    if (!under.TryGetValue(column[k].Box, out var places)) under[column[k].Box] = places = new List<int>();
                    places.Add(place);
                }
            }
            gates = stands.OrderBy(p => p).ToArray();
            foreach (var pair in under) boxes.Add(new Box { Number = pair.Key, Places = pair.Value.OrderBy(p => p).ToArray() });
            foreach (var gate in gates)
                for (var place = gate + Across; place < crates.Count; place += Across)
                    foreach (var crate in crates[place].Concat(piles[place])) crate.Twice = true;
        }

        // Puts an opened crate's cats in the funnel, row by row from the back; behind a gate, their doubles follow in the same order.
        private void Pour(Crate crate)
        {
            for (var i = 0; i < crate.Cats; i++) pending.Add(new Cat(nextCatId++, crate.CoatAt(i % Crate.CatCount), crate.Masked));
        }

        // A crate opened: every wooden crate beside it takes a hit.
        private void HitBoxes(int opened)
        {
            foreach (var box in boxes)
            {
                if (box.Left == 0) continue;
                foreach (var next in beside[opened])
                {
                    if (!box.Has(next)) continue;
                    Hit(box, box.Left - 1);
                    break;
                }
            }
        }

        // A wooden crate with no crate left beside it bursts: nothing could hit it any more.
        private void BurstAlone()
        {
            foreach (var box in boxes)
                if (box.Left > 0 && box.Places.All(p => beside[p].All(n => box.Has(n) || crates[n].Count == 0))) Hit(box, 0);
        }

        private void Hit(Box box, int left)
        {
            box.Left = left;
            events.Add(new GameEvent(GameEventType.BoxHit, box.Number, left));
        }
    }
}
