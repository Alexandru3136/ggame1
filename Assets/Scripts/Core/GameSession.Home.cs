namespace CatConveyor.Core
{
    /// <summary>
    /// Sending cats home: off the belt and straight into their baskets, even ones still waiting behind the active
    /// ones. It is the first booster (<see cref="Booster.AddSlots"/>, named after what it did once) and what a Continue does to a stuck belt.
    /// </summary>
    public sealed partial class GameSession
    {
        /// <summary>The most cats one use sends home: a crate's worth.</summary>
        public const int HomeCats = Crate.CatCount;

        /// <summary>Whether <see cref="SendHome"/> would move a cat now.</summary>
        public bool CanSendHome => Status == GameStatus.Playing && NextHome().Slot >= 0;

        /// <summary>Whether <see cref="Continue"/> would bring a lost level back.</summary>
        public bool CanGoOn => FuseOut || NextHome().Slot >= 0;

        /// <summary>
        /// Moves up to <see cref="HomeCats"/> cats from the belt into the first baskets with a free hole of their color, the
        /// nearest to the belt first. Returns how many moved.
        /// </summary>
        public int SendHome()
        {
            if (Status != GameStatus.Playing) return 0;
            var moved = 0;
            while (moved < HomeCats)
            {
                var (slot, column, index) = NextHome();
                if (slot < 0) break;
                DropIntoBasket(slot, column, index);
                moved++;
            }
            if (moved == 0) return 0;
            TicksWithoutDrop = 0;
            ClearFullBaskets();
            CheckEnd();
            return moved;
        }

        // The basket nearest the belt that a cat on it could go to, and that cat; -1 when there is none. Not an active basket
        // that takes no cat now, nor a color basket, whose color is not set yet.
        private (int Slot, int Column, int Index) NextHome()
        {
            var deepest = 0;
            foreach (var column in baskets) deepest = System.Math.Max(deepest, column.Count);
            for (var k = 0; k < deepest; k++)
                for (var c = 0; c < baskets.Count; c++)
                {
                    if (k >= baskets[c].Count) continue;
                    var basket = baskets[c][k];
                    if (basket.IsFull || basket.Shift && basket.Count == 0 || k == 0 && (basket.Chain > 0 || basket.Locked || basket.Shut)) continue;
                    for (var slot = 0; slot < Belt.SlotCount; slot++)
                        if (Belt[slot] != null && basket.Wants(Belt[slot].Coat)) return (slot, c, k);
                }
            return (-1, -1, -1);
        }
    }
}
