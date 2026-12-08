using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// Closed loop of slots. Rotating moves every cat one slot forward. A big cat takes two slots:
    /// its head and the slot behind it (the tail); both return the same cat.
    /// </summary>
    public sealed class Belt
    {
        private readonly Cat[] slots;

        public Belt(int slotCount)
        {
            slots = new Cat[slotCount];
        }

        public int SlotCount => slots.Length;
        /// <summary>Taken slots: a big cat counts twice.</summary>
        public int Count { get; private set; }
        public Cat this[int slot] => slots[slot];

        /// <summary>True on the back slot of a big cat; skip these to visit each cat once.</summary>
        public bool IsTail(int slot)
        {
            var cat = slots[slot];
            return cat != null && cat.Big && slots[Next(slot)] == cat;
        }

        /// <summary>The slot behind <paramref name="slot"/>, where a big cat's tail goes.</summary>
        public int Behind(int slot) => (slot - 1 + slots.Length) % slots.Length;

        public void Rotate()
        {
            var last = slots[slots.Length - 1];
            Array.Copy(slots, 0, slots, 1, slots.Length - 1);
            slots[0] = last;
        }

        /// <summary>Puts a cat with its head at <paramref name="slot"/>; a big cat's tail goes behind it.</summary>
        internal void Place(int slot, Cat cat)
        {
            if (slots[slot] != null) throw new InvalidOperationException($"Slot {slot} is occupied.");
            if (cat.Big && slots[Behind(slot)] != null) throw new InvalidOperationException($"Slot {Behind(slot)} is occupied.");
            slots[slot] = cat;
            if (cat.Big) slots[Behind(slot)] = cat;
            Count += cat.Slots;
        }

        /// <summary>Takes the cat on <paramref name="slot"/>, both slots of a big one.</summary>
        internal Cat Take(int slot)
        {
            var cat = slots[slot];
            if (cat == null) throw new InvalidOperationException($"Slot {slot} is empty.");
            slots[slot] = null;
            if (cat.Big) slots[slots[Next(slot)] == cat ? Next(slot) : Behind(slot)] = null;
            Count -= cat.Slots;
            return cat;
        }

        private int Next(int slot) => (slot + 1) % slots.Length;
    }
}
