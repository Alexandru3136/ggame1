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
        /// Puts one waiting cat into a free slot under the neck. Returns false, changing nothing, if
        /// the level is over, the cat is not waiting, or the slot is not under the neck, is taken or
        /// holds a locked pocket.
        /// </summary>
        public bool SpawnWaiting(int catId, int entrySlot)
        {
            if (Status != GameStatus.Playing || !Layout.EntrySlots.Contains(entrySlot)) return false;
            if (!Free(entrySlot)) return false;
            var index = pending.FindIndex(cat => cat.Id == catId);
            if (index < 0) return false;
            Spawn(index, entrySlot);
            return true;
        }

        /// <summary>Whether a cat can go into <paramref name="slot"/> now: an empty, open pocket, without the puppy.</summary>
        public bool Free(int slot) => Belt[slot] == null && IsOpen(slot) && slot != PuppySlot;

        // Fills every free slot under the neck, in the layout's order.
        private void TrySpawn()
        {
            if (!AutoSpawn) return;
            foreach (var entry in Layout.EntrySlots)
            {
                if (pending.Count == 0) return;
                if (Free(entry)) Spawn(0, entry);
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
