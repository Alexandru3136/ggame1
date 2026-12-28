using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// Chained baskets (<see cref="Basket.Chain"/>), counted down by baskets cleared, and locked ones (<see cref="Basket.Locked"/>),
    /// opened by key crates, and blinking ones (<see cref="Basket.Blink"/>), shut and opened by taps.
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

        // A tap opened crates: every blinking basket, at the front or behind, shuts if open and opens if shut.
        private void Blink()
        {
            var blinked = false;
            foreach (var column in baskets)
                foreach (var basket in column)
                {
                    if (!basket.Blink) continue;
                    basket.Shut = !basket.Shut;
                    blinked = true;
                }
            if (blinked) events.Add(new GameEvent(GameEventType.BasketBlinked));
        }

        // With no active basket left that takes cats, none could ever count a chain down nor take the cats of a key
        // crate still to come: the chains and padlocks all fall off, and the shut baskets open. So does a shut basket
        // with no crate left to open, which would shut it no more.
        private void Unshut()
        {
            if (!AllEmpty(crates) || !AllEmpty(piles)) return;
            for (var c = 0; c < baskets.Count; c++)
                foreach (var basket in baskets[c].Where(b => b.Shut))
                {
                    basket.Shut = false;
                    events.Add(new GameEvent(GameEventType.BasketBlinked, c));
                }
        }

        private void Unchain()
        {
            Unshut();
            var stuck = false;
            for (var c = 0; c < baskets.Count; c++)
            {
                var basket = ActiveBasket(c);
                if (basket == null) continue;
                if (basket.Chain == 0 && !basket.Locked && !basket.Shut) return;
                stuck = true;
            }
            if (!stuck) return;
            for (var c = 0; c < baskets.Count; c++)
            {
                var basket = ActiveBasket(c);
                if (basket == null) continue;
                if (basket.Chain > 0) events.Add(new GameEvent(GameEventType.BasketChainChanged, c));
                if (basket.Locked) events.Add(new GameEvent(GameEventType.BasketUnlocked, c));
                if (basket.Shut) events.Add(new GameEvent(GameEventType.BasketBlinked, c));
                basket.Chain = 0;
                basket.Locked = basket.Shut = false;
            }
        }
    }
}
