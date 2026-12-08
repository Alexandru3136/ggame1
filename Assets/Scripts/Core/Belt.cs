using System;

namespace CatConveyor.Core
{
    /// <summary>Closed loop of slots. Rotating moves every cat one slot forward.</summary>
    public sealed class Belt
    {
        private readonly Cat[] slots;

        public Belt(int slotCount)
        {
            slots = new Cat[slotCount];
        }

        public int SlotCount => slots.Length;
        public int Count { get; private set; }
        public Cat this[int slot] => slots[slot];

        public void Rotate()
        {
            var last = slots[slots.Length - 1];
            Array.Copy(slots, 0, slots, 1, slots.Length - 1);
            slots[0] = last;
        }

        internal void Place(int slot, Cat cat)
        {
            if (slots[slot] != null) throw new InvalidOperationException($"Slot {slot} is occupied.");
            slots[slot] = cat;
            Count++;
        }

        internal Cat Take(int slot)
        {
            var cat = slots[slot];
            if (cat == null) throw new InvalidOperationException($"Slot {slot} is empty.");
            slots[slot] = null;
            Count--;
            return cat;
        }
    }
}
