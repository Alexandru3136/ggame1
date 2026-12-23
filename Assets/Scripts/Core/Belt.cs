using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// Closed loop of slots. Rotating moves every cat one slot forward. A slot is a place along the
    /// loop; the pocket in it is numbered from 0 and travels with the belt.
    /// </summary>
    public sealed class Belt
    {
        private readonly Cat[] slots;
        private int turned;

        public Belt(int slotCount)
        {
            slots = new Cat[slotCount];
        }

        public int SlotCount => slots.Length;
        public int Count { get; private set; }
        public Cat this[int slot] => slots[slot];

        /// <summary>The number of the pocket now at <paramref name="slot"/>; pocket p starts at slot p.</summary>
        public int PocketAt(int slot) => (slot - turned + slots.Length) % slots.Length;

        /// <summary>Where that pocket is now, the reverse of <see cref="PocketAt"/>.</summary>
        public int SlotOf(int pocket) => (pocket + turned) % slots.Length;

        /// <summary>Whether the belt runs the other way round: each rotation moves every cat one slot back.</summary>
        public bool Reversed { get; private set; }

        public void Rotate()
        {
            if (Reversed)
            {
                var first = slots[0];
                Array.Copy(slots, 1, slots, 0, slots.Length - 1);
                slots[slots.Length - 1] = first;
                turned = (turned - 1 + slots.Length) % slots.Length;
                return;
            }
            var last = slots[slots.Length - 1];
            Array.Copy(slots, 0, slots, 1, slots.Length - 1);
            slots[0] = last;
            turned = (turned + 1) % slots.Length;
        }

        /// <summary>Turns the belt the other way round, its cats where they are.</summary>
        internal void Reverse() => Reversed = !Reversed;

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
