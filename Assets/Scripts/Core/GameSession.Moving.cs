using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>Moving baskets (<see cref="Basket.Way"/>): what a cleared basket does to them.</summary>
    public sealed partial class GameSession
    {
        // A basket cleared in a column moves each moving active basket of another column one column its way, swapping it
        // with the active basket there; with no active basket that way it turns back, and with none either way it stays.
        private void MoveBaskets(int cleared)
        {
            var movers = new List<Basket>();
            for (var c = 0; c < baskets.Count; c++)
                if (c != cleared && ActiveBasket(c) is Basket basket && basket.Way != 0) movers.Add(basket);
            foreach (var mover in movers)
            {
                var from = baskets.FindIndex(col => col.Count > 0 && col[0] == mover);
                if (from < 0) continue;
                var to = Neighbor(from, mover.Way);
                if (to < 0)
                {
                    mover.Way = -mover.Way;
                    to = Neighbor(from, mover.Way);
                }
                if (to < 0) continue;
                (baskets[from][0], baskets[to][0]) = (baskets[to][0], baskets[from][0]);
                events.Add(new GameEvent(GameEventType.BasketMoved, from, to));
            }
        }

        // The next column that way, if it has an active basket; -1 otherwise.
        private int Neighbor(int column, int way)
        {
            var next = column + way;
            return next >= 0 && next < baskets.Count && baskets[next].Count > 0 ? next : -1;
        }
    }
}
