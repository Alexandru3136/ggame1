using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    public enum GameStatus { Playing, Won, Lost }

    public enum TapResult { Opened, Sleeping, Empty, GameOver, FunnelFull, Locked }

    /// <summary>
    /// Deterministic rules of one level. The presentation layer calls <see cref="TapCrate"/> on input,
    /// <see cref="Tick"/> on a fixed timer, and animates what <see cref="DrainEvents"/> returns.
    /// </summary>
    public sealed partial class GameSession
    {
        public const int ComboWindowTicks = 12;
        public const int ExtraSlots = 4;
        /// <summary>The most cats the funnel holds: a crate opens only if all its cats fit.</summary>
        public const int FunnelCapacity = 2 * Crate.CatCount;

        private readonly List<List<Crate>> crates;
        private readonly List<List<Crate>> piles; // Each column's pile, next out last.
        private readonly List<List<Basket>> baskets;
        private readonly List<Cat> pending = new List<Cat>();
        private readonly List<GameEvent> events = new List<GameEvent>();
        private int nextCatId;
        private int lastClearTick = int.MinValue / 2;

        public GameSession(LevelData level, BeltLayout layout)
        {
            if (level.Baskets.Count != layout.DropSlots.Count)
                throw new ArgumentException("Basket column count must match the layout's drop slots.");
            Layout = layout;
            Belt = new Belt(layout.SlotCount);
            Capacity = Math.Min(level.Capacity, layout.SlotCount);
            crates = level.Crates.Select(col => col.Where(spec => !spec.Piled).Select(spec => new Crate(spec)).ToList()).ToList();
            piles = level.Crates.Select(col => col.Where(spec => spec.Piled).Select(spec => new Crate(spec)).ToList()).ToList();
            baskets = level.Baskets.Select(col => col.Select(coat => new Basket(coat)).ToList()).ToList();
        }

        public BeltLayout Layout { get; }
        public Belt Belt { get; }

        /// <summary>How many pockets are open: pockets 0 to Capacity - 1 take cats, the rest are locked.</summary>
        public int Capacity { get; private set; }
        public GameStatus Status { get; private set; }
        public int TickCount { get; private set; }
        public int Combo { get; private set; }
        public int TicksWithoutDrop { get; private set; }
        public int PendingCount => pending.Count;
        public int CrateColumnCount => crates.Count;
        public int BasketColumnCount => baskets.Count;

        /// <summary>Whether the pocket now at <paramref name="slot"/> is open; a locked one takes no cat.</summary>
        public bool IsOpen(int slot) => Belt.PocketAt(slot) < Capacity;

        /// <summary>The crates on the board in a column, back to front; its pile is not in it.</summary>
        public IReadOnlyList<Crate> CrateColumn(int column) => crates[column];
        /// <summary>The crates still in the pile behind a column; the player sees how many, not their colors.</summary>
        public int PileCount(int column) => piles[column].Count;
        public IReadOnlyList<Basket> BasketColumn(int column) => baskets[column];
        public Crate FrontCrate(int column) => crates[column].Count > 0 ? crates[column][crates[column].Count - 1] : null;
        public Basket ActiveBasket(int column) => baskets[column].Count > 0 ? baskets[column][0] : null;

        public IReadOnlyList<GameEvent> DrainEvents()
        {
            var drained = events.ToArray();
            events.Clear();
            return drained;
        }

        public TapResult TapCrate(int column)
        {
            if (Status != GameStatus.Playing) return TapResult.GameOver;
            var front = FrontCrate(column);
            if (front == null) return TapResult.Empty;
            if (front.Sleepy) return TapResult.Sleeping;
            if (front.Lock > 0) return TapResult.Locked;
            if (pending.Count + Crate.CatCount > FunnelCapacity) return TapResult.FunnelFull;

            crates[column].RemoveAt(crates[column].Count - 1);
            for (var i = 0; i < Crate.CatCount; i++) pending.Add(new Cat(nextCatId++, front.Coat));
            events.Add(new GameEvent(GameEventType.CrateOpened, column));
            var pile = piles[column];
            if (pile.Count > 0)
            {
                crates[column].Insert(0, pile[pile.Count - 1]);
                pile.RemoveAt(pile.Count - 1);
                events.Add(new GameEvent(GameEventType.CrateReleased, column));
            }

            // Every crate opened counts down the padlocks on the other columns' front crates.
            for (var c = 0; c < crates.Count; c++)
            {
                var locked = FrontCrate(c);
                if (locked == null || locked.Lock == 0) continue;
                if (--locked.Lock == 0) events.Add(new GameEvent(GameEventType.CrateUnlocked, c));
            }

            foreach (var neighbor in new[] { column - 1, column + 1 })
            {
                if (neighbor < 0 || neighbor >= crates.Count) continue;
                var crate = FrontCrate(neighbor);
                if (crate == null || !crate.Sleepy) continue;
                crate.Sleepy = false;
                events.Add(new GameEvent(GameEventType.CrateWoke, neighbor));
            }

            var next = FrontCrate(column);
            if (next != null && next.Hidden)
            {
                next.Hidden = false;
                events.Add(new GameEvent(GameEventType.CrateRevealed, column));
            }
            TrySpawn(); // With auto spawn, cats fall at once into the free slots under the neck; the rest wait.
            return TapResult.Opened;
        }

        public void Tick()
        {
            if (Status != GameStatus.Playing) return;
            TickCount++;
            Belt.Rotate();
            for (var slot = 0; slot < Belt.SlotCount; slot++)
                if (Belt[slot] != null) Belt[slot].Age++;

            var dropped = DropMatchingCats();
            ClearFullBaskets();
            TrySpawn();
            // Counts only full-belt ticks: the level is lost after a whole rotation at capacity with no drop.
            TicksWithoutDrop = dropped || Belt.Count < Capacity ? 0 : TicksWithoutDrop + 1;
            CheckEnd();
        }

        /// <summary>Resumes a lost level with extra belt slots. Returns false if the belt is already at its physical size.</summary>
        public bool Continue()
        {
            if (Status != GameStatus.Lost || Capacity >= Belt.SlotCount) return false;
            Capacity = Math.Min(Belt.SlotCount, Capacity + ExtraSlots);
            TicksWithoutDrop = 0;
            Status = GameStatus.Playing;
            return true;
        }

        private bool DropMatchingCats()
        {
            var dropped = false;
            for (var column = 0; column < baskets.Count; column++)
            {
                var slot = Layout.DropSlots[column];
                var cat = Belt[slot];
                var basket = ActiveBasket(column);
                if (cat == null || basket == null || basket.IsFull || basket.Coat != cat.Coat) continue;
                DropIntoBasket(slot, column);
                dropped = true;
            }
            return dropped;
        }

        private void DropIntoBasket(int slot, int column)
        {
            var cat = Belt.Take(slot);
            baskets[column][0].Count++;
            events.Add(new GameEvent(GameEventType.CatDropped, column, slot, cat));
        }

        private void ClearFullBaskets()
        {
            for (var column = 0; column < baskets.Count; column++)
            {
                var basket = ActiveBasket(column);
                if (basket == null || !basket.IsFull) continue;
                baskets[column].RemoveAt(0);
                Combo = TickCount - lastClearTick <= ComboWindowTicks ? Combo + 1 : 1;
                lastClearTick = TickCount;
                events.Add(new GameEvent(GameEventType.BasketCleared, column, combo: Combo));
            }
        }

        // Lost when the belt is at capacity and a full rotation passed without any cat dropping.
        private void CheckEnd()
        {
            if (baskets.All(column => column.Count == 0))
            {
                Status = GameStatus.Won;
                events.Add(new GameEvent(GameEventType.Won));
            }
            else if (Belt.Count >= Capacity && TicksWithoutDrop >= Belt.SlotCount)
            {
                Status = GameStatus.Lost;
                events.Add(new GameEvent(GameEventType.Lost));
            }
        }
    }
}
