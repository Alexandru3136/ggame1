using System;
using System.Linq;
using CatConveyor.Core;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Machine
{
    /// <summary>
    /// Runs one level the way the game shows it: Core rules on a fixed tick, the funnel physics in
    /// between, and each ball handed to the belt the moment it reaches a free slot under the neck.
    /// Engine-free, so a test can play a whole level with it; the views only read its state.
    /// </summary>
    public sealed class MachineDriver
    {
        public const float TickSeconds = .16f, PourStagger = .024f, CrateGrid = .29f;

        /// <summary>From the tap until the last ball of a crate has jumped out.</summary>
        public const float PourTime = (Crate.CatCount - 1) * PourStagger;

        private float clock;

        public MachineDriver(LevelData level, int seed)
        {
            Session = new GameSession(level, BeltLayout.Default) { AutoSpawn = false };
            Funnel = new FunnelSim(seed);
        }

        public GameSession Session { get; }
        public FunnelSim Funnel { get; }

        /// <summary>How far the belt has moved toward the next tick, 0..1, for smooth drawing.</summary>
        public float Phase => clock / TickSeconds;

        /// <summary>
        /// Where slot <paramref name="slot"/> is drawn right now: one slot back, moving forward; on a reversed belt one
        /// slot ahead, moving back.
        /// </summary>
        public P2 SlotPoint(int slot) => Session.Belt.Reversed ? BeltPoint(slot - Phase) : BeltPoint(slot - 1 + Phase);

        /// <summary>
        /// Taps a crate; its cats jump out of the crate's 3 x 3 grid one by one, the row nearest the
        /// funnel first. A crate tied to another opens with it, and so does a twin, wherever it is, or the crate a
        /// portal points to: both pour at once.
        /// </summary>
        public TapResult Tap(int column)
        {
            if (Session.CrateColumn(column).Count == 0) return Session.TapCrate(column);
            var tied = Session.TiedColumn(column);
            var twin = Session.TwinAt(column);
            var portal = Session.PortalAt(column);
            var crates = tied >= 0 ? new[] { Front(column), Front(tied) }
                : twin.Column >= 0 ? new[] { Front(column), CratePoint(twin.Column, twin.Index, Session.CrateColumn(twin.Column).Count) }
                : portal >= 0 ? new[] { Front(column), Front(portal) }
                : new[] { Front(column) };
            var counts = Enumerable.Range(0, Session.CrateColumnCount).Select(c => Session.CrateColumn(c).Count).ToArray();
            var reversed = Session.Belt.Reversed;
            var result = Session.TapCrate(column);
            if (result != TapResult.Opened) return result;
            crates = crates.Concat(Session.Rang.Select(c => CratePoint(c, counts[c] - 1, counts[c]))).ToArray(); // Clock crates that rang.
            if (Session.Belt.Reversed != reversed) clock = TickSeconds - clock; // Each cat turns back from where it is drawn.
            var poured = Session.Waiting.Skip(Session.Waiting.Count - crates.Length * Crate.CatCount).ToList();
            for (var i = 0; i < poured.Count; i++)
            {
                var crate = crates[i / Crate.CatCount];
                var k = i % Crate.CatCount;
                var spread = new P2((k % 3 - 1) * CrateGrid, (k / 3 - 1) * CrateGrid);
                var turn = (2 - k / 3) * 3 + k % 3; // Row 2 is nearest the funnel.
                Funnel.Pour(poured[i].Id, new P2(crate.X + spread.X, crate.Z + spread.Z), turn * PourStagger, spread);
            }
            return result;
        }

        private P2 Front(int column)
        {
            var count = Session.CrateColumn(column).Count;
            return CratePoint(column, count - 1, count);
        }

        public void Advance(float seconds)
        {
            if (Session.Status == GameStatus.Playing)
            {
                clock += seconds;
                while (clock >= TickSeconds) { clock -= TickSeconds; Session.Tick(); Feed(); }
            }
            Funnel.Advance(seconds);
            Feed();
        }

        // A ball at the gate falls into the free slot under the neck nearest to it, if Core accepts it.
        private void Feed()
        {
            if (Session.Status != GameStatus.Playing) return;
            foreach (var ball in Funnel.Balls.Where(FunnelSim.AtGate).OrderByDescending(b => b.Z).ToList())
            {
                var slot = Session.Layout.EntrySlots.Where(Session.Free)
                    .OrderBy(s => Math.Abs(SlotPoint(s).X - ball.X)).Cast<int?>().FirstOrDefault();
                if (slot == null) return;
                if (Session.SpawnWaiting(ball.Id, slot.Value)) Funnel.Remove(ball.Id);
                else return; // Refused: every waiting ball keeps waiting.
            }
        }
    }
}
