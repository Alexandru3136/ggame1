using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>Rainbow baskets (<see cref="Basket.Rainbow"/>): which cats one takes, and when a basket is done.</summary>
    public sealed partial class GameSession
    {
        private bool? rainbowLevel; // Whether the level began with a rainbow or color basket: set on the first drop, before one clears.

        // A colored basket takes its color; a rainbow one any cat no active colored basket takes now.
        private bool Takes(Basket basket, Cat cat)
        {
            if (!basket.Rainbow) return basket.Wants(cat.Coat);
            foreach (var col in baskets)
                if (col.Count > 0 && col[0].Chain == 0 && !col[0].Locked && !col[0].Shut && col[0].Wants(cat.Coat)) return false;
            return true;
        }

        // Full, or, in a level with a rainbow or color basket (which leaves the others short), with no cat left it could ever take.
        private bool Done(Basket basket)
        {
            if (basket.IsFull) return true;
            rainbowLevel ??= baskets.Any(col => col.Any(b => b.Rainbow || b.Shift));
            if (!rainbowLevel.Value) return false;
            if (basket.Mix == null) return !CatsLeft(basket.Rainbow ? (Coat?)null : basket.Coat);
            foreach (var coat in basket.Mix)
                if (basket.Wants(coat) && CatsLeft(coat)) return false;
            return true;
        }

        // A crate opened: every empty color basket takes the next color of the level, in the order of the coats.
        private void Shift()
        {
            if (!ShiftWaits()) return;
            var coats = crates.Concat(piles).SelectMany(col => col).SelectMany(c => new[] { c.Coat, c.Second ?? c.Coat, c.Under ?? c.Coat })
                .Concat(baskets.SelectMany(col => col).Where(b => !b.Shift && !b.Rainbow).SelectMany(b => b.Mix ?? new[] { b.Coat })).Distinct().OrderBy(c => c).ToList();
            for (var c = 0; c < baskets.Count; c++)
                foreach (var basket in baskets[c].Where(b => b.Shift && b.Count == 0))
                {
                    var next = coats.FirstOrDefault(coat => coat > basket.Coat);
                    basket.Coat = coats.Count == 0 ? basket.Coat : coats.Any(coat => coat > basket.Coat) ? next : coats[0];
                    events.Add(new GameEvent(GameEventType.BasketShifted, c));
                }
        }

        private bool ShiftWaits()
        {
            foreach (var column in baskets)
                foreach (var basket in column)
                    if (basket.Shift && basket.Count == 0) return true;
            return false;
        }

        // Whether any cat of that coat (any at all for null) is still in a crate, waiting to come in or on the belt.
        private bool CatsLeft(Coat? coat)
        {
            foreach (var cat in pending)
                if (coat == null || cat.Coat == coat) return true;
            for (var slot = 0; slot < Belt.SlotCount; slot++)
                if (Belt[slot] != null && (coat == null || Belt[slot].Coat == coat)) return true;
            return Holds(crates, coat) || Holds(piles, coat);
        }

        private static bool Holds(List<List<Crate>> columns, Coat? coat)
        {
            foreach (var column in columns)
                foreach (var crate in column)
                    if (coat == null || crate.Has(coat.Value)) return true;
            return false;
        }
    }
}
