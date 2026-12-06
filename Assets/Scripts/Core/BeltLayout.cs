using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>Belt geometry in slot indices: where cats enter and where each basket column catches them.</summary>
    public sealed class BeltLayout
    {
        public BeltLayout(int slotCount, int entrySlot, IReadOnlyList<int> dropSlots)
        {
            if (slotCount <= 0) throw new ArgumentException("Slot count must be positive.");
            if (entrySlot < 0 || entrySlot >= slotCount) throw new ArgumentOutOfRangeException(nameof(entrySlot));
            foreach (var slot in dropSlots)
                if (slot < 0 || slot >= slotCount) throw new ArgumentOutOfRangeException(nameof(dropSlots));
            SlotCount = slotCount;
            EntrySlot = entrySlot;
            DropSlots = dropSlots;
        }

        public int SlotCount { get; }
        public int EntrySlot { get; }
        public IReadOnlyList<int> DropSlots { get; }

        /// <summary>20-slot loop with 4 basket columns, matching the mockup.</summary>
        public static BeltLayout Default => new BeltLayout(20, 3, new[] { 16, 14, 12, 10 });
    }
}
