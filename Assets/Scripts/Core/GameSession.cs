using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    public enum GameStatus { Playing, Won, Lost }

    /// <summary>What a tap on a crate did: <see cref="Cracked"/> broke a frozen crate's ice, and the next tap opens it; <see cref="Blocked"/> means crates stand all around it.</summary>
    public enum TapResult { Opened, Sleeping, Empty, GameOver, FunnelFull, Locked, Cracked, Blocked }

    /// <summary>
    /// Deterministic rules of one level. The presentation layer calls <see cref="TapCrate"/> on input,
    /// <see cref="Tick"/> on a fixed timer, and animates what <see cref="DrainEvents"/> returns.
    /// </summary>
    public sealed partial class GameSession
    {
        public const int ComboWindowTicks = 16;
        /// <summary>The most cats the funnel holds: a crate opens only if all its cats fit.</summary>
        public const int FunnelCapacity = 4 * Crate.CatCount;
        /// <summary>The cats this session's funnel holds, <see cref="FunnelCapacity"/> unless told otherwise.</summary>
        public int FunnelRoom { get; set; } = FunnelCapacity;
        /// <summary>The steps a Continue gives a fuse that burned down.</summary>
        public const int FuseRelight = 3;

        private readonly List<List<Crate>> crates = new List<List<Crate>>();
        private readonly List<List<Crate>> piles = new List<List<Crate>>(); // Each place's pile, next out last.
        private readonly List<List<Basket>> baskets;
        private readonly List<Cat> pending = new List<Cat>();
        private readonly List<GameEvent> events = new List<GameEvent>();
        private readonly List<Crate> burnt = new List<Crate>(); // Fuses that burned down: the level is lost until a Continue.
        private int nextCatId;
        private int lastClearTick = int.MinValue / 2;

        public GameSession(LevelData level, BeltLayout layout)
        {
            if (level.Baskets.Count != layout.DropSlots.Count)
                throw new ArgumentException("Basket column count must match the layout's drop slots.");
            Layout = layout;
            Belt = new Belt(layout.SlotCount);
            Capacity = Math.Min(level.Capacity, layout.SlotCount);
            Lay(level);
            baskets = level.Baskets.Select((col, c) => col.Select((coat, k) => new Basket(coat, level.Doubled[c][k], level.Rainbow[c][k]) { Covered = level.Covered[c][k], Chain = level.Chained[c][k], Way = level.Moving[c][k], Locked = level.Locked[c][k], Blink = level.Blinking[c][k], Shift = level.Shifting[c][k], Patience = level.Impatient[c][k] ? Patience : 0, Mix = level.Mixed[c][k] }).ToList()).ToList();
            Tie(level);
            Link(level);
            Seat(level);
        }

        public BeltLayout Layout { get; }
        public Belt Belt { get; }

        /// <summary>How many pockets are open: pockets 0 to Capacity - 1 take cats, the rest are locked.</summary>
        public int Capacity { get; }
        public GameStatus Status { get; private set; }
        public int TickCount { get; private set; }
        public int Combo { get; private set; }
        public int TicksWithoutDrop { get; private set; }
        public int PendingCount => pending.Count;
        /// <summary>The level was lost to a fuse that burned down, not to a stuck belt: a Continue lights it again.</summary>
        public bool FuseOut => burnt.Count > 0;
        public int CrateColumnCount => crates.Count;
        public int BasketColumnCount => baskets.Count;

        /// <summary>Whether the pocket now at <paramref name="slot"/> is open; a locked one takes no cat.</summary>
        public bool IsOpen(int slot) => Belt.PocketAt(slot) < Capacity;

        /// <summary>The crates on the board in a column, back to front; its pile is not in it.</summary>
        public IReadOnlyList<Crate> CrateColumn(int column) => crates[column];
        /// <summary>The crates still in the pile behind a column; the player sees how many, not their colors.</summary>
        public int PileCount(int column) => piles[column].Count;
        public IReadOnlyList<Basket> BasketColumn(int column) => baskets[column];
        /// <summary>The crate a tap on a place opens: the one on it, if it can come out (<see cref="Reached"/>); null for none.</summary>
        public Crate FrontCrate(int column) => crates[column].Count > 0 && Reached(column) ? crates[column][crates[column].Count - 1] : null;
        public Basket ActiveBasket(int column) => baskets[column].Count > 0 ? baskets[column][0] : null;

        public IReadOnlyList<GameEvent> DrainEvents()
        {
            var drained = events.ToArray();
            events.Clear();
            return drained;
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
            TicksWithoutDrop = dropped || Load < Capacity ? 0 : TicksWithoutDrop + 1;
            CheckEnd();
        }

        /// <summary>
        /// Resumes a lost level: a burnt fuse is lit again for <see cref="FuseRelight"/> steps, and a stuck belt
        /// sends cats to their baskets (<see cref="SendHome"/>). Returns false when none has a basket to go to.
        /// </summary>
        public bool Continue()
        {
            if (Status != GameStatus.Lost) return false;
            if (FuseOut)
            {
                for (var c = 0; c < crates.Count; c++)
                    if (burnt.Contains(FrontCrate(c))) events.Add(new GameEvent(GameEventType.FuseChanged, c));
                foreach (var crate in burnt) crate.Fuse = FuseRelight;
                burnt.Clear();
                Status = GameStatus.Playing;
                return true;
            }
            if (NextHome().Slot < 0) return false;
            Status = GameStatus.Playing;
            SendHome();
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
                if (cat == null || basket == null || basket.IsFull || basket.Chain > 0 || basket.Locked || basket.Shut || !Takes(basket, cat)) continue;
                DropIntoBasket(slot, column);
                dropped = true;
            }
            return dropped;
        }

        private void DropIntoBasket(int slot, int column, int index = 0)
        {
            var cat = Belt.Take(slot);
            var basket = baskets[column][index];
            var hole = basket.Fill(cat.Coat);
            events.Add(new GameEvent(GameEventType.CatDropped, column, slot, cat, hole: hole, basket: basket));
            if (basket.Count == 1 && basket.Shift) events.Add(new GameEvent(GameEventType.BasketShifted, column)); // Its color is fixed.
            if (basket.Count == 1 && basket.Patience > 0) events.Add(new GameEvent(GameEventType.BasketWaited, column)); // It stays now.
        }

        private void ClearFullBaskets()
        {
            for (var column = 0; column < baskets.Count; column++)
            {
                var basket = ActiveBasket(column);
                if (basket == null || !Ready(basket)) continue;
                baskets[column].RemoveAt(0);
                Combo = TickCount - lastClearTick <= ComboWindowTicks ? Combo + 1 : 1;
                lastClearTick = TickCount;
                events.Add(new GameEvent(GameEventType.BasketCleared, column, combo: Combo, holes: basket.Count, color: basket.Rainbow || basket.Mix != null ? (Coat?)null : basket.Coat, basket: basket));
                Uncover(column);
                CountDownChains(column);
                MoveBaskets(column);
                CountPuppy();
            }
            Unchain();
        }

        // The active basket is never under a lid: one that comes to the front shows its color.
        private void Uncover(int column)
        {
            var basket = ActiveBasket(column);
            if (basket == null || !basket.Covered) return;
            basket.Covered = false;
            events.Add(new GameEvent(GameEventType.BasketUncovered, column));
        }

        private void Lose()
        {
            Status = GameStatus.Lost;
            events.Add(new GameEvent(GameEventType.Lost));
        }

        // Lost when the belt is at capacity and a full rotation passed without any cat dropping.
        private void CheckEnd()
        {
            if (baskets.All(column => column.Count == 0))
            {
                Status = GameStatus.Won;
                events.Add(new GameEvent(GameEventType.Won));
            }
            else if (Load >= Capacity && TicksWithoutDrop >= Belt.SlotCount) Lose();
        }
    }
}
