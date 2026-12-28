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
        public const float TickSeconds = .1f, RowDelay = .055f, CrateGrid = .29f; // The last between two cats in a crate of size 1.

        /// <summary>From the tap until the last ball of a crate has jumped out.</summary>
        public const float PourTime = 2 * RowDelay + .02f;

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
        /// Taps the crate on a place; its cats fall out together, the row nearest the funnel a moment ahead. A crate tied to
        /// another opens with it, and so does a twin, wherever it is, or the crate a portal points to: both pour at once. Behind a gate, each cat pours
        /// with its double, which appears as it goes through.
        /// </summary>
        public TapResult Tap(int place)
        {
            var tied = Session.TiedColumn(place);
            var other = tied >= 0 ? tied : Session.TwinAt(place).Column >= 0 ? Session.TwinAt(place).Column : Session.PortalAt(place);
            var reversed = Session.Belt.Reversed;
            var result = Session.TapCrate(place);
            if (result != TapResult.Opened) return result;
            var opened = (other >= 0 ? new[] { place, other } : new[] { place }).Concat(Session.Rang).ToList(); // Clock crates that rang pour last.
            if (Session.Belt.Reversed != reversed) clock = TickSeconds - clock; // Each cat turns back from where it is drawn.
            var first = Session.Waiting.Count - opened.Sum(p => Session.GateOf(p) < 0 ? Crate.CatCount : 2 * Crate.CatCount);
            var size = PlaceSize(Session);
            foreach (var from in opened)
            {
                var crate = PlacePoint(Session, from);
                var gate = Session.GateOf(from);
                for (var k = 0; k < Crate.CatCount; k++)
                {
                    var at = new P2(crate.X + (k % 3 - 1) * CrateGrid * size, crate.Z + (k / 3 - 1) * CrateGrid * size);
                    var delay = (2 - k / 3) * RowDelay;
                    if (gate < 0) Funnel.Pour(Session.Waiting[first + k].Id, at, delay, size);
                    else Funnel.PourTwice(Session.Waiting[first + k].Id, Session.Waiting[first + k + Crate.CatCount].Id, PlacePoint(Session, gate).Z, at, delay, size);
                }
                first += gate < 0 ? Crate.CatCount : 2 * Crate.CatCount;
            }
            return result;
        }

        /// <summary>Where a place of the board is on the machine.</summary>
        public static P2 PlacePoint(GameSession session, int place) => CratePoint(session.ColumnOf(place), session.RowOf(place), session.Across, session.Rows);

        /// <summary>How big the crates of the board are.</summary>
        public static float PlaceSize(GameSession session) => CratePitch(session.Across, session.Rows);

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
