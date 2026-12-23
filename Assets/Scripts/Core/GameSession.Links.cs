using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>Linked baskets (<see cref="Basket.Partner"/>): two in neighboring columns that leave only together.</summary>
    public sealed partial class GameSession
    {
        // Makes partners of the two baskets with the same link number.
        private void Link(LevelData level)
        {
            var open = new Dictionary<int, Basket>();
            for (var c = 0; c < baskets.Count; c++)
            for (var k = 0; k < baskets[c].Count; k++)
            {
                var link = level.Linked[c][k];
                if (link == 0) continue;
                var basket = baskets[c][k];
                if (!open.TryGetValue(link, out var left))
                {
                    open[link] = basket;
                    continue;
                }
                (left.Partner, left.PartnerSide) = (basket, 1);
                (basket.Partner, basket.PartnerSide) = (left, -1);
            }
        }

        // Whether a basket leaves now: done itself, and its partner too. The first of a pair to leave is still done for the other.
        private bool Ready(Basket basket) => Done(basket) && (basket.Partner == null || Done(basket.Partner));
    }
}
