using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    public sealed partial class GameSession
    {
        /// <summary>Adds belt capacity, up to the physical slot count.</summary>
        public bool AddSlots()
        {
            if (Status != GameStatus.Playing || Capacity >= Belt.SlotCount) return false;
            Capacity = Math.Min(Belt.SlotCount, Capacity + ExtraSlots);
            return true;
        }

        /// <summary>
        /// Pulls matching cats from anywhere on the belt into the active baskets, moving on to the
        /// next basket in a column each time one fills. Returns how many moved.
        /// </summary>
        public int Magnet()
        {
            if (Status != GameStatus.Playing) return 0;
            var moved = 0;
            for (var column = 0; column < baskets.Count; column++)
            {
                for (var slot = 0; slot < Belt.SlotCount && ActiveBasket(column) != null; slot++)
                {
                    var basket = ActiveBasket(column);
                    var cat = Belt[slot];
                    if (cat == null || cat.Coat != basket.Coat) continue;
                    DropIntoBasket(slot, column);
                    moved++;
                    if (!basket.IsFull) continue;
                    ClearFullBaskets();
                    slot = -1; // The next basket may want another coat: rescan the whole belt.
                }
            }
            if (moved == 0) return 0;
            TicksWithoutDrop = 0;
            CheckEnd();
            return moved;
        }

        /// <summary>
        /// In each column whose active basket is still empty, brings forward the basket whose coat
        /// is most common among cats on the belt and cats waiting to enter. Returns true if anything moved.
        /// </summary>
        public bool Shuffle()
        {
            if (Status != GameStatus.Playing) return false;
            var counts = new Dictionary<Coat, int>();
            for (var slot = 0; slot < Belt.SlotCount; slot++)
                if (Belt[slot] != null && !Belt.IsTail(slot)) Increment(counts, Belt[slot].Coat);
            foreach (var cat in pending) Increment(counts, cat.Coat);

            var changed = false;
            foreach (var column in baskets)
            {
                if (column.Count < 2 || column[0].Count > 0) continue;
                var best = 0;
                for (var i = 1; i < column.Count; i++)
                    if (CountOf(counts, column[i].Coat) > CountOf(counts, column[best].Coat)) best = i;
                if (best == 0) continue;
                (column[0], column[best]) = (column[best], column[0]);
                changed = true;
            }
            return changed;
        }

        private static void Increment(Dictionary<Coat, int> counts, Coat coat) => counts[coat] = CountOf(counts, coat) + 1;

        private static int CountOf(Dictionary<Coat, int> counts, Coat coat) => counts.TryGetValue(coat, out var n) ? n : 0;
    }
}
