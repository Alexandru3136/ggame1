using System;
using System.Collections.Generic;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Machine
{
    /// <summary>
    /// Top-down physics of the balls between their crate and the belt. A crate's balls swell out of their pockets all
    /// together, shoving each other aside, and fall down the tilted machine, over the crates in front of theirs, into the
    /// wide funnel, where they pile up on its shallow walls and knock each other about. The neck is one ball wide: the ball
    /// nearest it goes first and pushes through the pile, so it never jams, and the rest close up behind, in single file.
    /// Every ball collides from the moment it leaves its pocket. The simulation runs in fixed steps, whatever the frame
    /// time, so the same pours give the same paths for any split of the same time.
    /// </summary>
    public sealed partial class FunnelSim
    {
        public const float Step = 1f / 240, AtGateMargin = .12f;
        /// <summary>The pull down the machine, on a loose ball and on one resting on others; and the top speed.</summary>
        public const float Tilt = 21f * Big, QueuedTilt = 11f * Big, MaxSpeed = 13f * Big;
        /// <summary>How long a ball takes to swell from its size in the crate to its own, and that size in a crate of size 1.</summary>
        public const float SwellTime = .12f, CrateRadius = .1375f;
        /// <summary>How high the middle of a cat's ball sits in a crate of size 1 over the funnel's floor.</summary>
        private const float PocketMiddle = .4375f;
        /// <summary>Restitution between two balls, off a wall and off the gate.</summary>
        public const float BallBounce = .42f, WallBounce = .42f, GateBounce = .1f;
        /// <summary>How high a ball goes over the crates it passes, how fast it gets there, and the fall at the board's edge.</summary>
        public const float OverCrates = .58f, RiseRate = 22f, Gravity = 34f, HopKept = .38f, LeastHop = 1.1f;
        /// <summary>The leader's push toward the neck, its top speed there, and the pull that keeps it on the middle line.</summary>
        public const float LeadPush = 110f * Big, LeadSpeed = 7f * Big, LeadCentre = 3f;
        // The most overlap one pass pushes apart, so balls shove each other instead of popping.
        private const float MaxPush = .012f * Big;
        private const int Passes = 4;
        // Rolling resistance: little for a loose ball, more for one lying on others, so a pile comes to rest.
        private const float Drag = .5f, RestDrag = 5f;

        public sealed class Ball
        {
            internal Ball(int id) { Id = id; }
            public int Id { get; }
            public float X { get; internal set; }
            public float Z { get; internal set; }
            /// <summary>0..1 while it swells out of its pocket, then 1.</summary>
            public float Swell { get; internal set; }
            /// <summary>Still in its crate pocket, waiting for its turn.</summary>
            public bool InCrate => Wait > 0;
            /// <summary>How high it is over where it rolls in the funnel.</summary>
            public float Hop { get; internal set; }
            public float Radius => Size * CrateRadius + (BallRadius - Size * CrateRadius) * Swell;
            /// <summary>The size of the crate it comes from.</summary>
            public float Size { get; internal set; }
            public float Speed => (float)Math.Sqrt(Vx * Vx + Vz * Vz);
            internal float Vx, Vz, Vy, Wait, PrevX, PrevZ, PrevSwell, PrevHop;
            internal int Twin = -1; // The ball it becomes a second one of at SplitZ (Split); -1 for none.
            internal float SplitZ;
            internal bool Held; // Rests on the gate or on a ball ahead of it.
        }

        private readonly List<Ball> balls = new List<Ball>();
        private readonly Random rng;
        private double carry; // Time not yet simulated, under one step. A double, so frame splits add up exactly.
        private Ball leader; // The ball on its way into the neck.

        public FunnelSim(int seed) { rng = new Random(seed); }

        public IReadOnlyList<Ball> Balls => balls;

        /// <summary>How far time has run into the next step, 0..1, for drawing between steps.</summary>
        public float Alpha => (float)Math.Max(0, Math.Min(1, carry / Step));

        /// <summary>Where to draw a ball now: between its last two steps, so the motion stays smooth at any frame rate.</summary>
        public P2 DrawPoint(Ball b) => new P2(b.PrevX + (b.X - b.PrevX) * Alpha, b.PrevZ + (b.Z - b.PrevZ) * Alpha);

        /// <summary>The ball's <see cref="Ball.Swell"/> between its last two steps.</summary>
        public float DrawSwell(Ball b) => b.PrevSwell + (b.Swell - b.PrevSwell) * Alpha;

        /// <summary>The ball's <see cref="Ball.Hop"/> between its last two steps.</summary>
        public float DrawHop(Ball b) => b.PrevHop + (b.Hop - b.PrevHop) * Alpha;

        /// <summary>Pours a ball from its pocket at <paramref name="from"/> in a crate of that size, <paramref name="delay"/> seconds from now.</summary>
        public void Pour(int id, P2 from, float delay, float size = 1)
        {
            var hop = PocketMiddle * size - BallRadius;
            balls.Add(new Ball(id)
            {
                X = from.X, Z = from.Z, PrevX = from.X, PrevZ = from.Z, Hop = hop, PrevHop = hop, Size = size,
                Wait = delay + (float)rng.NextDouble() * .02f + 1e-4f, // No two start quite together, so no row falls like a bar.
                Vx = ((float)rng.NextDouble() - .5f) * .9f, Vz = (float)rng.NextDouble() * .6f
            });
        }

        public bool Remove(int id) => balls.RemoveAll(b => b.Id == id) > 0;

        /// <summary>True once the ball rests against the gate at the bottom of the neck.</summary>
        public static bool AtGate(Ball b) => b.Z > GateZ - BallRadius - AtGateMargin;

        public void Advance(float seconds)
        {
            carry += seconds;
            while (carry >= Step - 1e-9)
            {
                carry -= Step;
                foreach (var b in balls) { b.PrevX = b.X; b.PrevZ = b.Z; b.PrevSwell = b.Swell; b.PrevHop = b.Hop; }
                Integrate(Step);
            }
        }

        private void Integrate(float h)
        {
            Lead();
            foreach (var b in balls)
            {
                if (b.Wait > 0) { b.Wait -= h; continue; }
                b.Swell = Math.Min(1, b.Swell + h / SwellTime);
                Rise(b, h);
                Roll(b, h);
                b.Held = false;
            }
            Split();
            for (var pass = 0; pass < Passes; pass++)
            {
                for (var i = 0; i < balls.Count; i++)
                    for (var j = i + 1; j < balls.Count; j++)
                        Collide(balls[i], balls[j]);
                foreach (var b in balls) if (!b.InCrate) Confine(b);
            }
            foreach (var b in balls) Cap(b, MaxSpeed);
        }

        // The ball nearest the neck goes next, once the one before it is far enough in and it has room behind it.
        private void Lead()
        {
            if (leader != null && !balls.Contains(leader)) leader = null;
            Ball last = null; // The last ball in the neck.
            foreach (var b in balls)
                if (b != leader && InMouth(b) && (last == null || b.Z < last.Z)) last = b;
            var room = last == null || last.Z > NeckTopZ + .02f;
            if (leader != null && (InMouth(leader) || !room)) leader = null;
            if (leader != null || !room) return;
            var nearest = float.MaxValue;
            foreach (var b in balls)
            {
                if (b.InCrate || b.Z < BoardEdgeZ || InMouth(b)) continue;
                var away = Math.Abs(b.X) + (NeckTopZ - b.Z);
                if (away >= nearest) continue;
                nearest = away;
                leader = b;
            }
        }

        private static bool InMouth(Ball b) => b.Z >= NeckTopZ - .12f && Math.Abs(b.X) < Neck;

        // Up out of the pocket and over the crates; past the board's edge it falls to the funnel's floor and hops, lower each time.
        private void Rise(Ball b, float h)
        {
            if (b.Z < BoardEdgeZ)
            {
                b.Hop += (OverCrates * b.Size - b.Hop) * (1 - (float)Math.Exp(-RiseRate * h));
                return;
            }
            if (b.Hop <= 0 && b.Vy <= 0) return;
            b.Vy -= Gravity * h;
            b.Hop += b.Vy * h;
            if (b.Hop > 0) return;
            b.Hop = 0;
            var hit = -b.Vy;
            b.Vy = hit * HopKept > LeastHop ? hit * HopKept : 0;
            Knock(hit * .5f);
        }

        private void Roll(Ball b, float h)
        {
            if (b == leader)
            {
                float dx = -b.X, dz = NeckTopZ + .1f - b.Z, d = Math.Max(.05f, (float)Math.Sqrt(dx * dx + dz * dz));
                b.Vx += dx / d * LeadPush * h; b.Vz += dz / d * LeadPush * h;
                Cap(b, LeadSpeed);
            }
            else if (InMouth(b)) // Down the middle of the neck.
            {
                b.Vz += LeadPush * h;
                b.Vx -= (b.X * LeadCentre + b.Vx) * 8 * h;
            }
            else b.Vz += (b.Held ? QueuedTilt : Tilt) * h;
            var drag = (float)Math.Exp(-(b.Held && b != leader ? RestDrag : Drag) * h);
            b.Vx *= drag; b.Vz *= drag;
            b.X += b.Vx * h; b.Z += b.Vz * h;
        }
    }
}
