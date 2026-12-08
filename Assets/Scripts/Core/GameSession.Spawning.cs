using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    public sealed partial class GameSession
    {
        /// <summary>
        /// Cats from opened crates that are not on the belt yet, oldest first. A tap appends one
        /// crate's cats at the end, each with its final id, so the presentation can track them.
        /// </summary>
        public IReadOnlyList<Cat> Waiting => pending;

        /// <summary>
        /// True (the default): Core fills the free slots under the neck itself, oldest cat first, on
        /// every tap and tick. A presentation whose funnel physics decides which cat reaches the neck
        /// first sets it to false and calls <see cref="SpawnWaiting"/> instead.
        /// </summary>
        public bool AutoSpawn { get; set; } = true;

        /// <summary>
        /// Puts one waiting cat into the belt with its head on a slot under the neck; a big cat also
        /// needs the slot behind, under the neck and free. Returns false, changing nothing, if the
        /// level is over, the cat is not waiting, it does not fit there, or it would pass capacity.
        /// </summary>
        public bool SpawnWaiting(int catId, int entrySlot)
        {
            if (Status != GameStatus.Playing) return false;
            var index = pending.FindIndex(cat => cat.Id == catId);
            if (index < 0 || !Fits(pending[index], entrySlot)) return false;
            Spawn(index, entrySlot);
            return true;
        }

        /// <summary>True if <paramref name="cat"/> can enter with its head on <paramref name="entrySlot"/> now.</summary>
        public bool Fits(Cat cat, int entrySlot)
        {
            if (!Layout.EntrySlots.Contains(entrySlot) || Belt[entrySlot] != null || Belt.Count + cat.Slots > Capacity) return false;
            if (!cat.Big) return true;
            var tail = Belt.Behind(entrySlot);
            return Layout.EntrySlots.Contains(tail) && Belt[tail] == null;
        }

        // No waiting cat can enter, however the belt turns: the belt is at capacity, or the cats
        // that could come next (the oldest one with auto spawn, any one with the funnel) are big
        // and only one place is left.
        private bool BeltFull
        {
            get
            {
                var next = pending.Count == 0 ? 1 : AutoSpawn ? pending[0].Slots : pending.Min(cat => cat.Slots);
                return Belt.Count + next > Capacity;
            }
        }

        // Fills the free slots under the neck, in the layout's order, oldest cat first; a big cat
        // that does not fit yet keeps the others waiting behind it, as in the funnel.
        private void TrySpawn()
        {
            if (!AutoSpawn) return;
            foreach (var entry in Layout.EntrySlots)
            {
                if (pending.Count == 0) return;
                if (Fits(pending[0], entry)) Spawn(0, entry);
            }
        }

        private void Spawn(int index, int slot)
        {
            var cat = pending[index];
            pending.RemoveAt(index);
            Belt.Place(slot, cat);
            events.Add(new GameEvent(GameEventType.CatSpawned, slot: slot, cat: cat));
        }
    }
}
