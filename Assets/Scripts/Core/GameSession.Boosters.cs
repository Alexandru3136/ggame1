using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    public sealed partial class GameSession
    {
        /// <summary>Whether <see cref="AddSlots"/> would add capacity now; the HUD offers it only then.</summary>
        public bool CanAddSlots => Status == GameStatus.Playing && Capacity < Belt.SlotCount;

        /// <summary>Whether <see cref="Magnet"/> would pull at least one cat now.</summary>
        public bool CanMagnet
        {
            get
            {
                if (Status != GameStatus.Playing) return false;
                for (var slot = 0; slot < Belt.SlotCount; slot++)
                {
                    var cat = Belt[slot];
                    if (cat == null) continue;
                    for (var column = 0; column < baskets.Count; column++)
                        if (ActiveBasket(column)?.Wants(cat.Coat) == true && ActiveBasket(column).Chain == 0 && !ActiveBasket(column).Locked && !ActiveBasket(column).Shut) return true;
                }
                return false;
            }
        }

        /// <summary>Whether <see cref="Shuffle"/> would move a basket now.</summary>
        public bool CanShuffle
        {
            get
            {
                if (Status != GameStatus.Playing) return false;
                var counts = CoatCounts();
                foreach (var column in baskets)
                    if (Shufflable(column) && BestBasket(column, counts) > 0) return true;
                return false;
            }
        }

        /// <summary>Whether <paramref name="booster"/> would act now.</summary>
        public bool CanUse(Booster booster) =>
            booster == Booster.AddSlots ? CanAddSlots : booster == Booster.Magnet ? CanMagnet : CanShuffle;

        /// <summary>Whether a basket waits for a coat that is nowhere on the belt or in the funnel, and <see cref="Shuffle"/> would swap it.</summary>
        public bool HasIdleBasket
        {
            get
            {
                if (Status != GameStatus.Playing) return false;
                var counts = CoatCounts();
                foreach (var column in baskets)
                    if (Shufflable(column) && !column[0].Rainbow && CountFor(counts, column[0]) == 0 && BestBasket(column, counts) > 0) return true;
                return false;
            }
        }

        /// <summary>Adds belt capacity, up to the physical slot count.</summary>
        public bool AddSlots()
        {
            if (!CanAddSlots) return false;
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
                    if (basket.Chain > 0 || basket.Rainbow || basket.Locked || basket.Shut) break;
                    var cat = Belt[slot];
                    if (cat == null || !basket.Wants(cat.Coat)) continue;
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
        /// is most common among cats on the belt and cats waiting to enter; a covered one brought forward
        /// shows its color. Returns true if anything moved.
        /// </summary>
        public bool Shuffle()
        {
            if (Status != GameStatus.Playing) return false;
            var counts = CoatCounts();
            var changed = false;
            for (var c = 0; c < baskets.Count; c++)
            {
                var column = baskets[c];
                if (!Shufflable(column)) continue;
                var best = BestBasket(column, counts);
                if (best == 0) continue;
                (column[0], column[best]) = (column[best], column[0]);
                Uncover(c);
                changed = true;
            }
            Unchain();
            return changed;
        }

        // Cats on the belt and cats waiting to enter, by coat.
        private Dictionary<Coat, int> CoatCounts()
        {
            var counts = new Dictionary<Coat, int>();
            for (var slot = 0; slot < Belt.SlotCount; slot++)
                if (Belt[slot] != null) Increment(counts, Belt[slot].Coat);
            foreach (var cat in pending) Increment(counts, cat.Coat);
            return counts;
        }

        // Only a column whose active basket is still empty and has another basket behind it.
        private static bool Shufflable(List<Basket> column) => column.Count >= 2 && column[0].Count == 0;

        // The first basket whose coat is most common in counts, never a chained one; 0 keeps the active one.
        private static int BestBasket(List<Basket> column, Dictionary<Coat, int> counts)
        {
            int Score(int i) => column[i].Chain > 0 || column[i].Rainbow || column[i].Locked ? -1 : CountFor(counts, column[i]);
            var best = 0;
            for (var i = 1; i < column.Count; i++)
                if (Score(i) > Score(best)) best = i;
            return best;
        }

        // The cats of a basket's color; of the most common of a mixed one's colors.
        private static int CountFor(Dictionary<Coat, int> counts, Basket basket) =>
            basket.Mix == null ? CountOf(counts, basket.Coat) : basket.Mix.Max(coat => CountOf(counts, coat));

        private static void Increment(Dictionary<Coat, int> counts, Coat coat) => counts[coat] = CountOf(counts, coat) + 1;

        private static int CountOf(Dictionary<Coat, int> counts, Coat coat) => counts.TryGetValue(coat, out var n) ? n : 0;
    }
}
