using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Immutable level definition. Crate columns are back to front, a column's piled crates first; basket
    /// columns are active first, and <see cref="Covered"/> marks the baskets under a lid.
    /// </summary>
    public sealed partial class LevelData
    {
        public LevelData(int capacity, IReadOnlyList<IReadOnlyList<CrateSpec>> crates, IReadOnlyList<IReadOnlyList<Coat>> baskets,
            IReadOnlyList<IReadOnlyList<bool>> covered = null, IReadOnlyList<IReadOnlyList<bool>> doubled = null,
            IReadOnlyList<IReadOnlyList<int>> chained = null, IReadOnlyList<IReadOnlyList<int>> moving = null,
            IReadOnlyList<IReadOnlyList<bool>> rainbow = null, IReadOnlyList<IReadOnlyList<bool>> locked = null,
            IReadOnlyList<IReadOnlyList<bool>> blinking = null, IReadOnlyList<IReadOnlyList<bool>> shifting = null,
            IReadOnlyList<IReadOnlyList<bool>> impatient = null, IReadOnlyList<IReadOnlyList<IReadOnlyList<Coat>>> mixed = null,
            IReadOnlyList<IReadOnlyList<int>> linked = null, int puppy = 0, bool board = false)
        {
            Board = board;
            Capacity = capacity;
            Puppy = puppy;
            Crates = crates;
            Baskets = baskets;
            Covered = covered ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Doubled = doubled ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Chained = chained ?? baskets.Select(col => (IReadOnlyList<int>)new int[col.Count]).ToList();
            Moving = moving ?? baskets.Select(col => (IReadOnlyList<int>)new int[col.Count]).ToList();
            Rainbow = rainbow ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Locked = locked ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Blinking = blinking ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Shifting = shifting ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Impatient = impatient ?? baskets.Select(col => (IReadOnlyList<bool>)new bool[col.Count]).ToList();
            Mixed = mixed ?? baskets.Select(col => (IReadOnlyList<IReadOnlyList<Coat>>)new IReadOnlyList<Coat>[col.Count]).ToList();
            Linked = linked ?? baskets.Select(col => (IReadOnlyList<int>)new int[col.Count]).ToList();
            Validate();
        }

        public int Capacity { get; }
        /// <summary>Its crates stand still on a grid of their columns and open from the empty places next to them (GameSession.Lay).</summary>
        public bool Board { get; }
        /// <summary>A puppy rides the belt until this many baskets cleared (<see cref="GameSession.PuppyStay"/>); 0 for none.</summary>
        public int Puppy { get; }
        public IReadOnlyList<IReadOnlyList<CrateSpec>> Crates { get; }
        public IReadOnlyList<IReadOnlyList<Coat>> Baskets { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: under a lid until it becomes the active one. Never the active basket.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Covered { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: a double basket, which takes the cats of two. Never covered.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Doubled { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: its chain (<see cref="Basket.Chain"/>), 0 for none. Never the active
        /// basket, nor a covered or double one.</summary>
        public IReadOnlyList<IReadOnlyList<int>> Chained { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: the way a moving basket goes (<see cref="Basket.Way"/>), 0 for none.
        /// Never a covered, double or chained one.</summary>
        public IReadOnlyList<IReadOnlyList<int>> Moving { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: a rainbow basket (<see cref="Basket.Rainbow"/>), whose coat means nothing.
        /// Nothing else on it, and no chameleon crate in its level.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Rainbow { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: under a padlock (<see cref="Basket.Locked"/>), one for each key crate.
        /// Nothing else on it.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Locked { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: a blinking one (<see cref="Basket.Blink"/>), open at the start. Nothing else on it.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Blinking { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: a color basket (<see cref="Basket.Shift"/>), starting in its coat. Nothing
        /// else on it, no chameleon crate in its level, and it counts for no color.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Shifting { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: an impatient one (<see cref="Basket.Patience"/>). Nothing else on it.</summary>
        public IReadOnlyList<IReadOnlyList<bool>> Impatient { get; }
        /// <summary>Per basket, as <see cref="Baskets"/>: the colors of a mixed one's holes (<see cref="Basket.Mix"/>), else null. Nothing else on it.</summary>
        public IReadOnlyList<IReadOnlyList<IReadOnlyList<Coat>>> Mixed { get; }

        /// <summary>Per basket, as <see cref="Baskets"/>: the number of its pair (<see cref="Basket.Partner"/>), 0 for none. The two are in
        /// neighboring columns, with nothing else on them, and a column has one pair at most.</summary>
        public IReadOnlyList<IReadOnlyList<int>> Linked { get; }

        public static LevelData Parse(int capacity, string[][] crates, string[][] baskets, int puppy = 0, bool board = false)
        {
            var crateColumns = crates.Select(col => (IReadOnlyList<CrateSpec>)col.Select(CrateSpec.Parse).ToList()).ToList();
            var basketColumns = baskets.Select(col => (IReadOnlyList<Coat>)col.Select(ParseBasket).ToList()).ToList();
            var covered = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.EndsWith("?")).ToList()).ToList();
            var doubled = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.Length == 2 && t[1] == '2').ToList()).ToList();
            var chained = baskets.Select(col => (IReadOnlyList<int>)col.Select(t => t.Length == 3 && t[1] == '=' ? t[2] - '0' : 0).ToList()).ToList();
            var moving = baskets.Select(col => (IReadOnlyList<int>)col.Select(t => t.EndsWith(">") ? 1 : t.EndsWith("<") ? -1 : 0).ToList()).ToList();
            var rainbow = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t == "*").ToList()).ToList();
            var locked = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.EndsWith("%")).ToList()).ToList();
            var blinking = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.EndsWith("^")).ToList()).ToList();
            var shifting = baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.EndsWith("@")).ToList()).ToList();
            return new LevelData(capacity, crateColumns, basketColumns, covered, doubled, chained, moving, rainbow, locked, blinking, shifting,
                baskets.Select(col => (IReadOnlyList<bool>)col.Select(t => t.EndsWith("!")).ToList()).ToList(),
                baskets.Select(col => (IReadOnlyList<IReadOnlyList<Coat>>)col.Select(t => t.Length < 5 ? null : new[] { CoatCodes.Parse(t[0]), CoatCodes.Parse(t[2]), CoatCodes.Parse(t[4]) }).ToList()).ToList(),
                baskets.Select(col => (IReadOnlyList<int>)col.Select(t => t.Length == 3 && t[1] == '&' ? t[2] - '0' : 0).ToList()).ToList(), puppy, board);
        }

        // "R", "R?" for a covered basket, "R2" for a double one, "R=3" for one chained for 3 baskets "R>" ("R<") for one moving right (left), "*" for a rainbow one "R%" for a locked one "R^" for a blinking one "R@" for a color one "R!" for an impatient one "R/G/R" for a mixed one or "R&1" for one of the first linked pair.
        private static Coat ParseBasket(string token)
        {
            if (token == "*") return default;
            if (token != null && token.Length == 5 && token[1] == '/' && token[3] == '/') return CoatCodes.Parse(token[0]);
            if (token != null && token.Length == 3 && (token[1] == '=' || token[1] == '&') && token[2] >= '1' && token[2] <= '9') return CoatCodes.Parse(token[0]);
            if (string.IsNullOrEmpty(token) || token.Length > 2 || (token.Length == 2 && token[1] != '?' && token[1] != '2' && token[1] != '>' && token[1] != '<' && token[1] != '%' && token[1] != '^' && token[1] != '@' && token[1] != '!'))
                throw new FormatException($"Invalid basket token '{token}'.");
            return CoatCodes.Parse(token[0]);
        }
    }
}
