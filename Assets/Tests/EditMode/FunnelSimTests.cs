using System;
using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Core.Tests
{
    public class FunnelSimTests
    {
        // Two crates' worth of balls (the funnel's limit), or one, poured as the driver pours them, against a
        // gate that never opens: the belt is full.
        private static FunnelSim Full(int seed, int crates = 2)
        {
            var sim = new FunnelSim(seed);
            for (var i = 0; i < crates * Crate.CatCount; i++)
            {
                var k = i % Crate.CatCount;
                var spread = new P2((k % 3 - 1) * MachineDriver.CrateGrid, (k / 3 - 1) * MachineDriver.CrateGrid);
                var crate = CratePoint(i < Crate.CatCount ? 1 : 3, 0, 1);
                sim.Pour(i, new P2(crate.X + spread.X, crate.Z + spread.Z), k * MachineDriver.PourStagger, spread);
            }
            return sim;
        }

        [Test]
        public void TheSameTimeGivesTheSamePathsWhateverTheFrameSplit()
        {
            FunnelSim a = Full(3), b = Full(3);
            for (var i = 0; i < 160; i++) a.Advance(3 * FunnelSim.Step);
            for (var i = 0; i < 120; i++) b.Advance(4 * FunnelSim.Step);
            Assert.That(b.Balls.Select(x => (x.X, x.Z)), Is.EqualTo(a.Balls.Select(x => (x.X, x.Z))));
        }

        [Test]
        public void BallsStayInsideTheFunnelAndUnderTheSpeedCap()
        {
            var sim = Full(5);
            for (var frame = 0; frame < 4 * 60; frame++)
            {
                sim.Advance(1 / 60f);
                foreach (var b in sim.Balls.Where(x => x.Flight >= 1))
                {
                    Assert.That(b.Speed, Is.LessThanOrEqualTo(FunnelSim.MaxSpeed + 1e-4f), "too fast");
                    Assert.That(b.Z, Is.LessThanOrEqualTo(GateZ - BallRadius + 1e-4f), "past the gate");
                    var wall = b.Z > FunnelSim.NeckTopZ ? Neck : 3.4f;
                    Assert.That(Math.Abs(b.X), Is.LessThanOrEqualTo(wall - BallRadius + .02f), "in a wall");
                }
            }
        }

        [TestCase(9)]
        [TestCase(21)]
        public void BallsWaitingBehindAClosedGateLieStill(int seed)
        {
            var sim = Full(seed);
            sim.Advance(5f);
            var before = sim.Balls.Select(b => (b.X, b.Z)).ToList();
            sim.Advance(.5f);
            var moved = sim.Balls.Select((b, i) => Math.Max(Math.Abs(b.X - before[i].X), Math.Abs(b.Z - before[i].Z))).Max();
            Assert.That(moved, Is.LessThan(.01f), "waiting balls tremble");
            var b = sim.Balls;
            var sunk = b.SelectMany((p, i) => b.Skip(i + 1).Select(q => 2 * BallRadius - Math.Sqrt(Math.Pow(p.X - q.X, 2) + Math.Pow(p.Z - q.Z, 2)))).Max();
            Assert.That(sunk, Is.LessThan(.02), "waiting balls sink into each other");
        }

        [Test]
        public void APourKnocksAsItLandsThenARestingPileIsSilent()
        {
            var sim = Full(9);
            var knocks = new System.Collections.Generic.List<float>();
            sim.Advance(1f);
            sim.TakeImpacts(knocks);
            Assert.That(knocks.Count(k => k == FunnelSim.LandImpact), Is.GreaterThanOrEqualTo(9), "each landing knocks");
            Assert.That(knocks, Is.All.InRange(FunnelSim.MinImpact, 2 * FunnelSim.MaxSpeed));
            sim.Advance(4f);
            knocks.Clear();
            sim.TakeImpacts(knocks);
            sim.Advance(.5f);
            knocks.Clear();
            sim.TakeImpacts(knocks);
            Assert.That(knocks, Is.Empty, "a waiting pile keeps knocking");
        }

        // The neck is 3.8 balls wide: three sit side by side at the gate, and a fourth waits behind them
        // instead of squeezing into the row. (Where the pile presses, the balls pack as they lie.)
        [TestCase(4, 1)]
        [TestCase(11, 1)]
        [TestCase(30, 1)]
        [TestCase(9, 2)]
        [TestCase(21, 2)]
        public void TheGateHoldsThreeSideBySideNeverFour(int seed, int crates)
        {
            var sim = Full(seed, crates);
            sim.Advance(5f);
            var front = sim.Balls.Where(FunnelSim.AtGate).ToList();
            Assert.That(front.Count, Is.EqualTo(3));
            var closest = front.SelectMany((p, i) => front.Skip(i + 1).Select(q => Math.Abs(p.X - q.X))).Min();
            Assert.That(closest, Is.GreaterThan(2 * BallRadius - .02f), "front balls sink into each other");
        }

        // A lone ball ends in a cup of the gate's lip, over an entry lane, and stays there.
        [TestCase(-.5f)]
        [TestCase(-.2f)]
        [TestCase(.15f)]
        [TestCase(.45f)]
        public void ALoneBallSettlesInACup(float x)
        {
            var sim = new FunnelSim(2);
            sim.Pour(0, new P2(x / .45f, -6), 0); // Lands near x.
            sim.Advance(4f);
            var lane = Math.Round(sim.Balls[0].X / FunnelSim.LaneX);
            Assert.That(sim.Balls[0].X, Is.EqualTo(lane * FunnelSim.LaneX).Within(.03f));
        }

        [Test]
        public void ALandingBallNudgesItsNeighbourInsteadOfPoppingIt()
        {
            var sim = new FunnelSim(1);
            sim.Pour(0, new P2(0, -6), 0);
            sim.Pour(1, new P2(0, -6), 0); // Lands on the first, almost exactly.
            var last = sim.Balls.Select(b => (b.X, b.Z)).ToList();
            for (var step = 0; step < 240; step++)
            {
                sim.Advance(FunnelSim.Step);
                var now = sim.Balls.Select(b => (b.X, b.Z)).ToList();
                for (var i = 0; i < now.Count; i++)
                {
                    var jump = Math.Sqrt(Math.Pow(now[i].X - last[i].X, 2) + Math.Pow(now[i].Z - last[i].Z, 2));
                    Assert.That(jump, Is.LessThan(.08), "a ball jumped in one step");
                }
                last = now;
            }
        }
    }
}
