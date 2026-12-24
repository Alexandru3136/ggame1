using System;
using System.Collections.Generic;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Machine
{
    /// <summary>
    /// Top-down physics of the balls waiting in the funnel, ported from the mockup: a ball poured
    /// from a crate flies to the upper funnel, then rolls down the tilted floor toward the neck,
    /// colliding with the walls and the other balls, until the gate at the bottom of the neck stops
    /// it. A ball lands with the speed it was thrown with, hops a few times, lower each time, and flies over
    /// low neighbours while it is up; hard knocks throw a ball up a little too. An overlap is pushed apart
    /// a little per step instead of all at once. The gate's lip has a shallow cup over each of the
    /// three entry lanes, so the front balls settle one per lane. The simulation runs in fixed steps,
    /// whatever the frame time, so the same pours give the same paths for any split of the same time.
    /// </summary>
    public sealed partial class FunnelSim
    {
        public const float Step = 1f / 240, FlightTime = .36f, Tilt = 21f, QueuedTilt = 12f, AtGateMargin = .12f;
        /// <summary>Top speed on the floor, and the most of its jump a landing ball keeps.</summary>
        public const float MaxSpeed = 7.5f, MaxLandSpeed = 4.2f;
        /// <summary>Restitution between two balls, off a wall and off the gate.</summary>
        public const float BallBounce = .5f, WallBounce = .55f, GateBounce = .2f;
        /// <summary>The pull on a ball in the air, its first hop's speed after a landing, what each touch keeps of it, and the least that still hops.</summary>
        public const float Gravity = 30f, LandHop = 4.4f, HopKept = .5f, LeastHop = .9f;
        /// <summary>Over this height a ball passes over the others and the gate does not hold it.</summary>
        public const float Clear = .3f;
        /// <summary>Where the slanted walls meet the straight neck.</summary>
        public const float NeckTopZ = -3.1f;
        /// <summary>The cups in the gate's lip are at -LaneX, 0 and LaneX (the outer two along the walls), CupDepth deep.</summary>
        public const float LaneX = Neck - BallRadius, CupDepth = .08f;
        private const float Spread = 1.8f, Scatter = 3.2f;
        // The most overlap one pass pushes apart, so a ball landing on another nudges it instead of popping.
        private const float MaxPush = .01f;
        // Collision passes per step: enough for a pile of 18 pressing on the gate not to sink into itself.
        private const int Passes = 4;
        // Rolling friction along the gate's lip, so a ball settles in its cup without rocking; and the shake
        // that keeps loose balls above the neck from locking into an arch.
        private const float GateFriction = 4f, Jitter = 4f;

        public sealed class Ball
        {
            internal Ball(int id) { Id = id; }
            public int Id { get; }
            public float X { get; internal set; }
            public float Z { get; internal set; }
            /// <summary>0..1 while flying from the crate (for the view's arc), then 1.</summary>
            public float Flight { get; internal set; }
            /// <summary>Still in its crate pocket, waiting for its turn to jump out.</summary>
            public bool InCrate => Wait > 0;
            /// <summary>How high a hop has it over the floor (or over where it rolls), after the flight.</summary>
            public float Hop { get; internal set; }
            public float Speed => (float)Math.Sqrt(Vx * Vx + Vz * Vz);
            internal float Vx, Vz, Wait, FromX, FromZ, ToX, ToZ, KickX, KickZ, PrevX, PrevZ, PrevFlight, PrevHop, Vy;
            internal bool Held; // Rests on the gate or on a ball ahead of it: queued, not jammed.
        }

        private readonly List<Ball> balls = new List<Ball>();
        private readonly Random rng;
        private double carry; // Time not yet simulated, under one step. A double, so frame splits add up exactly.

        public FunnelSim(int seed) { rng = new Random(seed); }

        public IReadOnlyList<Ball> Balls => balls;

        /// <summary>How far time has run into the next step, 0..1, for drawing between steps.</summary>
        public float Alpha => (float)Math.Max(0, Math.Min(1, carry / Step));

        /// <summary>Where to draw a ball now: between its last two steps, so the motion stays smooth at any frame rate.</summary>
        public P2 DrawPoint(Ball b) => new P2(b.PrevX + (b.X - b.PrevX) * Alpha, b.PrevZ + (b.Z - b.PrevZ) * Alpha);

        /// <summary>The ball's <see cref="Ball.Flight"/> between its last two steps.</summary>
        public float DrawFlight(Ball b) => b.PrevFlight + (b.Flight - b.PrevFlight) * Alpha;

        /// <summary>The ball's <see cref="Ball.Hop"/> between its last two steps.</summary>
        public float DrawHop(Ball b) => b.PrevHop + (b.Hop - b.PrevHop) * Alpha;

        /// <summary>The furthest a ball's centre goes at <paramref name="x"/>: the gate's lip, deepest in the cups.</summary>
        public static float GateLimit(float x) => GateZ - BallRadius - Lip(x, out _);

        /// <summary>
        /// Pours a ball from (x, z) after <paramref name="delay"/> seconds. <paramref name="spread"/> is
        /// its place in the crate's grid, from the middle: the balls of a crate land in the same pattern,
        /// wider, so they do not land on each other.
        /// </summary>
        public void Pour(int id, P2 from, float delay, P2 spread = default)
        {
            var b = new Ball(id) { X = from.X, Z = from.Z, PrevX = from.X, PrevZ = from.Z, FromX = from.X, FromZ = from.Z, Wait = delay };
            b.ToX = (from.X - spread.X) * .45f + spread.X * Spread + ((float)rng.NextDouble() - .5f) * .4f;
            b.ToZ = -4.6f + spread.Z * Spread + ((float)rng.NextDouble() - .5f) * .3f;
            // Each lands with its own push, so a crate's balls do not roll down in formation.
            b.KickX = ((float)rng.NextDouble() - .5f) * Scatter;
            b.KickZ = (float)rng.NextDouble() * Scatter * .5f;
            balls.Add(b);
        }

        public bool Remove(int id) => balls.RemoveAll(b => b.Id == id) > 0;

        /// <summary>True once the ball rests against the gate at the bottom of the neck.</summary>
        public static bool AtGate(Ball b) => b.Flight >= 1 && b.Hop < Clear && b.Z > GateZ - BallRadius - AtGateMargin;

        public void Advance(float seconds)
        {
            carry += seconds;
            while (carry >= Step - 1e-9)
            {
                carry -= Step;
                foreach (var b in balls) { b.PrevX = b.X; b.PrevZ = b.Z; b.PrevFlight = b.Flight; b.PrevHop = b.Hop; }
                Integrate(Step);
            }
        }

        private void Integrate(float h)
        {
            foreach (var b in balls)
            {
                if (b.Wait > 0) { b.Wait -= h; continue; }
                if (b.Flight < 1) { Fly(b, h); continue; }
                Roll(b, h);
                b.Held = false;
            }
            // Walls inside every pass, so the pushes settle against them; none leaves a ball over the speed cap.
            for (var pass = 0; pass < Passes; pass++)
            {
                for (var i = 0; i < balls.Count; i++)
                    for (var j = i + 1; j < balls.Count; j++)
                        Collide(balls[i], balls[j]);
                foreach (var b in balls) if (b.Flight >= 1) Confine(b, h / Passes);
            }
            foreach (var b in balls) if (b.Flight >= 1) Cap(b, MaxSpeed);
        }

        private void Fly(Ball b, float h)
        {
            b.Flight = Math.Min(1, b.Flight + h / FlightTime);
            b.X = b.FromX + (b.ToX - b.FromX) * b.Flight;
            b.Z = b.FromZ + (b.ToZ - b.FromZ) * b.Flight;
            if (b.Flight < 1) return;
            b.Vx = b.KickX;
            b.Vz = (b.ToZ - b.FromZ) / FlightTime * .55f + b.KickZ;
            Cap(b, MaxLandSpeed);
            b.Vy = LandHop * (.8f + .4f * (float)rng.NextDouble());
            Knock(LandImpact);
        }

        // Up and down over the floor, lower each time; a small hop ends on the floor.
        private void Bounce(Ball b, float h)
        {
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
            Bounce(b, h);
            b.Vz += (b.Held ? QueuedTilt : Tilt) * h; // A queue presses less, so its balls do not sink into each other.
            if (b.Z <= NeckTopZ)
            {
                // Above the neck: pulled in from outside its width. A loose ball (nothing ahead holds it) gets a
                // little shake, and a nudge when it is slow near the mouth, so arches break; queued balls lie still.
                var outside = Math.Max(0, Math.Abs(b.X) - (Neck - BallRadius));
                b.Vx -= Math.Sign(b.X) * outside * 12 * h;
                if (!b.Held)
                {
                    b.Vx += ((float)rng.NextDouble() - .5f) * Jitter * h;
                    if (b.Z > -3.8f && b.Speed < .4f) { b.Vz += 6 * h; b.Vx -= Math.Sign(b.X) * 4 * h; }
                }
            }
            var roll = (float)Math.Exp(-.9 * h);
            b.Vx *= roll; b.Vz *= roll;
            Cap(b, MaxSpeed);
            b.X += b.Vx * h; b.Z += b.Vz * h;
            Confine(b, 0);
        }
    }
}
