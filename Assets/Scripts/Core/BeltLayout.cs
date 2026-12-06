using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>Belt geometry in slot indices: where cats enter and where each basket column catches them.</summary>
    public sealed class BeltLayout
    {
        public BeltLayout(int slotCount, int entrySlot, IReadOnlyList<int> dropSlots)
            : this(slotCount, new[] { entrySlot }, dropSlots)
        {
        }

        /// <param name="entrySlots">Slots under the funnel neck, in the order they are filled.</param>
        public BeltLayout(int slotCount, IReadOnlyList<int> entrySlots, IReadOnlyList<int> dropSlots)
        {
            if (slotCount <= 0) throw new ArgumentException("Slot count must be positive.");
            if (entrySlots.Count == 0 || entrySlots.Distinct().Count() != entrySlots.Count)
                throw new ArgumentException("Entry slots must be non-empty and distinct.", nameof(entrySlots));
            foreach (var slot in entrySlots)
                if (slot < 0 || slot >= slotCount) throw new ArgumentOutOfRangeException(nameof(entrySlots));
            foreach (var slot in dropSlots)
                if (slot < 0 || slot >= slotCount) throw new ArgumentOutOfRangeException(nameof(dropSlots));
            SlotCount = slotCount;
            EntrySlots = entrySlots;
            DropSlots = dropSlots;
        }

        public int SlotCount { get; }
        public IReadOnlyList<int> EntrySlots { get; }
        public IReadOnlyList<int> DropSlots { get; }

        /// <summary>
        /// 26-slot loop with 4 basket columns, matching the mockup. The neck is three cats wide, so
        /// three slots sit under it; the downstream one fills first so a crate's cats keep their order.
        /// </summary>
        public static BeltLayout Default => new BeltLayout(26, new[] { 4, 3, 2 }, new[] { 21, 19, 17, 15 });
    }
}
