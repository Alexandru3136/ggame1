namespace CatConveyor.Core
{
    /// <summary>Chained baskets (<see cref="Basket.Chain"/>): what a cleared basket does to them.</summary>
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

        // With no active basket left that takes cats, none could ever count a chain down: they all fall off.
        private void Unchain()
        {
            var stuck = false;
            for (var c = 0; c < baskets.Count; c++)
            {
                var basket = ActiveBasket(c);
                if (basket == null) continue;
                if (basket.Chain == 0) return;
                stuck = true;
            }
            if (!stuck) return;
            for (var c = 0; c < baskets.Count; c++)
            {
                var basket = ActiveBasket(c);
                if (basket == null) continue;
                basket.Chain = 0;
                events.Add(new GameEvent(GameEventType.BasketChainChanged, c));
            }
        }
    }
}
