using System;
using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Core.Tests
{
    public class FunnelSimTests
    {
        // That many crates' worth of balls, poured as the driver pours them, against a
        // gate that never opens: the belt is full.
        private static FunnelSim Full(int seed, int crates = 2)
        {
            var sim = new FunnelSim(seed);
            for (var i = 0; i < crates * Crate.CatCount; i++)
            {
                var k = i % Crate.CatCount;
                var crate = CratePoint(i / Crate.CatCount * 5 / 3, 1, 6, 6);
                sim.Pour(i, new P2(crate.X + (k % 3 - 1) * MachineDriver.CrateGrid, crate.Z + (k / 3 - 1) * MachineDriver.CrateGrid), (2 - k / 3) * MachineDriver.RowDelay);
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
            var sim = Full(5, 4);
            for (var frame = 0; frame < 4 * 60; frame++)
            {
                sim.Advance(1 / 60f);
                foreach (var b in sim.Balls)
                {
                    Assert.That(b.Speed, Is.LessThanOrEqualTo(FunnelSim.MaxSpeed + 1e-4f), "too fast");
                    Assert.That(b.Z, Is.LessThanOrEqualTo(GateZ - b.Radius + 1e-4f), "past the gate");
                    var wall = b.Z > NeckTopZ ? Neck : HalfWidth;
                    Assert.That(Math.Abs(b.X), Is.LessThanOrEqualTo(wall - b.Radius + .02f), "in a wall");
                }
            }
        }

        [TestCase(9, 2)]
        [TestCase(21, 2)]
        [TestCase(5, 4)]
        public void BallsWaitingBehindAClosedGateLieStill(int seed, int crates)
        {
            var sim = Full(seed, crates);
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
            Assert.That(knocks.Count(k => k > 1), Is.GreaterThanOrEqualTo(9), "falling balls knock");
            Assert.That(knocks, Is.All.InRange(FunnelSim.MinImpact, 2 * FunnelSim.MaxSpeed));
            sim.Advance(4f);
            knocks.Clear();
            sim.TakeImpacts(knocks);
            sim.Advance(.5f);
            knocks.Clear();
            sim.TakeImpacts(knocks);
            Assert.That(knocks, Is.Empty, "a waiting pile keeps knocking");
        }

        // The neck is one ball wide: whatever presses behind it, one ball waits at the gate, on the middle line.
        [TestCase(4, 1)]
        [TestCase(30, 1)]
        [TestCase(9, 2)]
        [TestCase(21, 4)]
        public void TheGateHoldsOneBallAtATime(int seed, int crates)
        {
            var sim = Full(seed, crates);
            sim.Advance(5f);
            Assert.That(sim.Balls.Count(FunnelSim.AtGate), Is.EqualTo(1));
            Assert.That(sim.Balls.Single(FunnelSim.AtGate).X, Is.Zero.Within(Neck - BallRadius + 1e-3f));
        }

        // An open gate drains any pile in single file, close to a ball for each place that passes: the neck never jams.
        [TestCase(1, 3f)]
        [TestCase(2, 4.4f)]
        [TestCase(4, 7.5f)]
        public void APileDrainsWithoutJamming(int crates, float seconds)
        {
            for (var seed = 0; seed < 20; seed++)
            {
                var sim = Full(seed, crates);
                var time = 0f;
                for (; sim.Balls.Count > 0 && time < 20; time += MachineDriver.TickSeconds)
                {
                    sim.Advance(MachineDriver.TickSeconds);
                    var next = sim.Balls.FirstOrDefault(FunnelSim.AtGate);
                    if (next != null) sim.Remove(next.Id);
                }
                Assert.That(time, Is.LessThan(seconds), $"seed {seed}");
            }
        }

        // From their pockets on, the balls of a crate shove each other: none passes through another.
        [Test]
        public void ACratesBallsCollideFromTheMomentTheyLeaveIt()
        {
            var sim = Full(6, 1);
            sim.Advance(.35f);
            var b = sim.Balls;
            var sunk = b.SelectMany((p, i) => b.Skip(i + 1).Select(q => p.Radius + q.Radius - Math.Sqrt(Math.Pow(p.X - q.X, 2) + Math.Pow(p.Z - q.Z, 2)))).Max();
            Assert.That(sunk, Is.LessThan(.06));
            Assert.That(b.Max(x => x.X) - b.Min(x => x.X), Is.GreaterThan(2 * MachineDriver.CrateGrid + .1f), "they swelled apart");
        }

        [Test]
        public void OverlappingBallsPushApartInsteadOfPopping()
        {
            var sim = new FunnelSim(1);
            sim.Pour(0, new P2(0, -6), 0);
            sim.Pour(1, new P2(0, -6), 0); // On the first, almost exactly.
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
