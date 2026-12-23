namespace CatConveyor.Core
{
    /// <summary>Impatient baskets (<see cref="Basket.Patience"/>): an active one left without a cat goes to the back of its column.</summary>
    public sealed partial class GameSession
    {
        /// <summary>Taps that open crates an impatient basket waits for its first cat, each time it is the active one.</summary>
        public const int Patience = 3;

        // A tap opened crates: every active impatient basket still empty, with another behind it, loses a step of its
        // patience, and with the last one goes to the back of its column.
        private void Hurry()
        {
            for (var c = 0; c < baskets.Count; c++)
            {
                var basket = ActiveBasket(c);
                if (basket == null || basket.Patience == 0 || basket.Count > 0 || baskets[c].Count < 2) continue;
                if (--basket.Patience == 0)
                {
                    basket.Patience = Patience;
                    baskets[c].RemoveAt(0);
                    baskets[c].Add(basket);
                    Uncover(c);
                }
                events.Add(new GameEvent(GameEventType.BasketWaited, c));
            }
        }
    }
}
