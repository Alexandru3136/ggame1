using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>Rainbow baskets (<see cref="Basket.Rainbow"/>): which cats one takes, and when a basket is done.</summary>
    public sealed partial class GameSession
    {
        private bool? rainbowLevel; // Whether the level began with a rainbow or color basket: set on the first drop, before one clears.

        // A colored basket takes its color; a rainbow one any cat no active colored basket takes now.
        private bool Takes(Basket basket, Cat cat) => !basket.Rainbow ? basket.Wants(cat.Coat)
            : !baskets.Any(col => col.Count > 0 && col[0].Chain == 0 && !col[0].Locked && !col[0].Shut && col[0].Wants(cat.Coat));

        // Full, or, in a level with a rainbow or color basket (which leaves the others short), with no cat left it could ever take.
        private bool Done(Basket basket)
        {
            if (basket.IsFull) return true;
            rainbowLevel ??= baskets.Any(col => col.Any(b => b.Rainbow || b.Shift));
            if (rainbowLevel.Value && basket.Mix != null) return !basket.Mix.Any(coat => basket.Wants(coat) && CatsLeft(coat));
            return rainbowLevel.Value && !CatsLeft(basket.Rainbow ? (Coat?)null : basket.Coat);
        }

        // A crate opened: every empty color basket takes the next color of the level, in the order of the coats.
        private void Shift()
        {
            var coats = crates.Concat(piles).SelectMany(col => col).SelectMany(c => c.Second == null ? new[] { c.Coat } : new[] { c.Coat, c.Second.Value })
                .Concat(baskets.SelectMany(col => col).Where(b => !b.Shift && !b.Rainbow).SelectMany(b => b.Mix ?? new[] { b.Coat })).Distinct().OrderBy(c => c).ToList();
            for (var c = 0; c < baskets.Count; c++)
                foreach (var basket in baskets[c].Where(b => b.Shift && b.Count == 0))
                {
                    var next = coats.FirstOrDefault(coat => coat > basket.Coat);
                    basket.Coat = coats.Count == 0 ? basket.Coat : coats.Any(coat => coat > basket.Coat) ? next : coats[0];
                    events.Add(new GameEvent(GameEventType.BasketShifted, c));
                }
        }

        // Whether any cat of that coat (any at all for null) is still in a crate, waiting to come in or on the belt.
        private bool CatsLeft(Coat? coat)
        {
            bool Of(Coat c) => coat == null || c == coat;
            return crates.Concat(piles).Any(col => col.Any(crate => Of(crate.Coat) || crate.Second is Coat second && Of(second))) || pending.Any(cat => Of(cat.Coat))
                || Enumerable.Range(0, Belt.SlotCount).Any(slot => Belt[slot] != null && Of(Belt[slot].Coat));
        }
    }
}
