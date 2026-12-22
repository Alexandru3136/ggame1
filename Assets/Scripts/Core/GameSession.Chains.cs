namespace CatConveyor.Core
{
    /// <summary>
    /// Chained baskets (<see cref="Basket.Chain"/>), counted down by baskets cleared, and locked ones (<see cref="Basket.Locked"/>),
    /// opened by key crates.
    /// </summary>
    public sealed partial class GameSession
    {
        // A basket cleared in a column counts down the chains on the other columns' active baskets.
        private void CountDownChains(int cleared)
        {
            for (var c = 0; c < baskets.Count; c++)
            {
                var basket = ActiveBasket(c);
                if (c == cleared || basket == null || basket.Chain == 0) continue;
                basket.Chain--;
                events.Add(new GameEvent(GameEventType.BasketChainChanged, c));
            }
        }

        // A key crate opened: it unlocks the locked basket nearest the front, the leftmost of those.
        private void Unlock()
        {
            var (column, depth) = (-1, int.MaxValue);
            for (var c = 0; c < baskets.Count; c++)
            {
                var k = baskets[c].FindIndex(b => b.Locked);
                if (k >= 0 && k < depth) (column, depth) = (c, k);
            }
            if (column < 0) return;
            baskets[column][depth].Locked = false;
            events.Add(new GameEvent(GameEventType.BasketUnlocked, column));
        }

        // With no active basket left that takes cats, none could ever count a chain down nor take the cats of a key
        // crate still to come: the chains and padlocks all fall off.
        private void Unchain()
        {
            var stuck = false;
            for (var c = 0; c < baskets.Count; c++)
            {
                var basket = ActiveBasket(c);
                if (basket == null) continue;
                if (basket.Chain == 0 && !basket.Locked) return;
                stuck = true;
            }
            if (!stuck) return;
            for (var c = 0; c < baskets.Count; c++)
            {
                var basket = ActiveBasket(c);
                if (basket == null) continue;
                if (basket.Chain > 0) events.Add(new GameEvent(GameEventType.BasketChainChanged, c));
                if (basket.Locked) events.Add(new GameEvent(GameEventType.BasketUnlocked, c));
                basket.Chain = 0;
                basket.Locked = false;
            }
        }
    }
}
