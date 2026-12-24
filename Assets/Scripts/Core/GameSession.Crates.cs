namespace CatConveyor.Core
{
    /// <summary>Opening crates: a tap, and what each opened crate does to the board.</summary>
    public sealed partial class GameSession
    {
        /// <summary>
        /// The column whose front crate is tied to this column's front crate (<see cref="Crate.Tie"/>), or -1.
        /// A tap on either opens both, so it needs room for both crates' cats in the funnel.
        /// </summary>
        public int TiedColumn(int column)
        {
            var tie = FrontCrate(column)?.Tie;
            if (tie == null) return -1;
            return column > 0 && FrontCrate(column - 1) == tie ? column - 1 : column + 1;
        }

        /// <summary>Opens the front crate of a column, and the crate tied to it; returns why not otherwise.</summary>
        public TapResult TapCrate(int column)
        {
            rang.Clear();
            if (Status != GameStatus.Playing) return TapResult.GameOver;
            var front = FrontCrate(column);
            if (front == null) return TapResult.Empty;
            if (front.Sleepy) return TapResult.Sleeping;
            if (front.Lock > 0 || front.Glass) return TapResult.Locked;
            if (front.Frozen) // The ice cracks even with the funnel full: a player can crack it ahead, while waiting.
            {
                front.Frozen = false;
                events.Add(new GameEvent(GameEventType.CrateThawed, column));
                return TapResult.Cracked;
            }
            var tied = TiedColumn(column);
            var twin = TwinOf(front);
            var portal = PortalAt(column);
            if (pending.Count + (tied < 0 && twin.Column < 0 && portal < 0 ? 1 : 2) * Crate.CatCount > FunnelCapacity) return TapResult.FunnelFull;
            var target = portal >= 0 ? FrontCrate(portal) : null;

            if (tied >= 0) FrontCrate(tied).Tie = front.Tie = null;
            Open(column, front, tied >= 0);
            if (tied >= 0) Open(tied, FrontCrate(tied), true);
            if (twin.Column >= 0) OpenTwin(twin.Column, twin.Index);
            if (target != null) OpenPortal(portal, target);
            Ring();
            Blink();
            Hurry();
            Break();
            TrySpawn(); // With auto spawn, cats fall at once into the free slots under the neck; the rest wait.
            if (burnt.Count > 0) Lose();
            return TapResult.Opened;
        }

        private void Open(int column, Crate front, bool tied)
        {
            for (var i = 0; i < Crate.CatCount; i++) pending.Add(new Cat(nextCatId++, front.CoatAt(i), front.Masked));
            // A two-layer crate stays with its lower layer on top, and counts as special once, when that one opens.
            var layered = front.Under != null;
            events.Add(new GameEvent(GameEventType.CrateOpened, column, special: front.Special && !layered || tied));
            if (layered) (front.Coat, front.Under) = (front.Under.Value, null);
            else crates[column].RemoveAt(crates[column].Count - 1);
            var pile = piles[column];
            if (!layered && pile.Count > 0)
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

            CountClocks(column);

            // And burns the fuses on them: one that burns down loses the level (TapCrate).
            for (var c = 0; c < crates.Count; c++)
            {
                var lit = FrontCrate(c);
                if (lit == null || lit.Fuse == 0) continue;
                if (--lit.Fuse == 0) burnt.Add(lit);
                events.Add(new GameEvent(GameEventType.FuseChanged, c));
            }

            foreach (var neighbor in new[] { column - 1, column + 1 })
            {
                if (neighbor < 0 || neighbor >= crates.Count) continue;
                var crate = FrontCrate(neighbor);
                if (crate != null && crate.Glass) Break(neighbor);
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
            Recolor();
            if (front.Key) Unlock();
            Shift();
            if (!front.Turn) return;
            Belt.Reverse();
            events.Add(new GameEvent(GameEventType.BeltReversed));
        }

        // Breaks the glass on a column's front crate (CrateSpec.Glass).
        private void Break(int column)
        {
            FrontCrate(column).Glass = false;
            events.Add(new GameEvent(GameEventType.GlassBroken, column));
        }

        // Breaks the glass on every front crate with no crate left next to it, which no tap could break any more.
        private void Break()
        {
            bool Empty(int c) => c < 0 || c >= crates.Count || crates[c].Count == 0 && piles[c].Count == 0;
            for (var c = 0; c < crates.Count; c++)
                if (FrontCrate(c)?.Glass == true && Empty(c - 1) && Empty(c + 1)) Break(c);
        }

        /// <summary>
        /// The color a front chameleon crate takes when the next crate opens: the next front chameleon crate's, a column
        /// up, or the first one's for the last. Null for any other crate, or a chameleon crate with no other at the front.
        /// </summary>
        public Coat? NextCoat(int column)
        {
            if (FrontCrate(column)?.Chameleon != true) return null;
            for (var step = 1; step < crates.Count; step++)
            {
                var other = FrontCrate((column + step) % crates.Count);
                if (other != null && other.Chameleon) return other.Coat;
            }
            return null;
        }

        // Passes the colors of the front chameleon crates one column down (CrateSpec.Chameleon).
        private void Recolor()
        {
            var next = new Coat?[crates.Count];
            for (var c = 0; c < crates.Count; c++) next[c] = NextCoat(c);
            for (var c = 0; c < crates.Count; c++)
            {
                if (next[c] == null || next[c] == FrontCrate(c).Coat) continue;
                FrontCrate(c).Coat = next[c].Value;
                events.Add(new GameEvent(GameEventType.CrateRecolored, c));
            }
        }

        // Ties each front crate marked tied to the front crate of the next column.
        private void Tie(LevelData level)
        {
            for (var c = 0; c + 1 < crates.Count; c++)
            {
                var specs = level.Crates[c];
                if (specs.Count == 0 || !specs[specs.Count - 1].Tied) continue;
                var left = FrontCrate(c);
                var right = FrontCrate(c + 1);
                left.Tie = right;
                right.Tie = left;
            }
        }
    }
}
