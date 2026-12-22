using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>Rainbow baskets (<see cref="Basket.Rainbow"/>): which cats one takes, and when a basket is done.</summary>
    public sealed partial class GameSession
    {
        private bool? rainbowLevel; // Whether the level began with a rainbow basket: set on the first drop, before one clears.

        // A colored basket takes its color; a rainbow one any cat no active colored basket takes now.
        private bool Takes(Basket basket, Cat cat) => !basket.Rainbow ? basket.Coat == cat.Coat
            : !baskets.Any(col => col.Count > 0 && !col[0].Rainbow && !col[0].IsFull && col[0].Chain == 0 && !col[0].Locked && !col[0].Shut && col[0].Coat == cat.Coat);

        // Full, or, in a level with a rainbow basket (which leaves the others short), with no cat left it could ever take.
        private bool Done(Basket basket)
        {
            if (basket.IsFull) return true;
            rainbowLevel ??= baskets.Any(col => col.Any(b => b.Rainbow));
            return rainbowLevel.Value && !CatsLeft(basket.Rainbow ? (Coat?)null : basket.Coat);
        }

        // Whether any cat of that coat (any at all for null) is still in a crate, waiting to come in or on the belt.
        private bool CatsLeft(Coat? coat)
        {
            bool Of(Coat c) => coat == null || c == coat;
            return crates.Concat(piles).Any(col => col.Any(crate => Of(crate.Coat))) || pending.Any(cat => Of(cat.Coat))
                || Enumerable.Range(0, Belt.SlotCount).Any(slot => Belt[slot] != null && Of(Belt[slot].Coat));
        }
    }
}
