using System;
using System.Collections.Generic;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Machine
{
    /// <summary>
    /// Top-down physics of the balls waiting in the funnel, ported from the mockup: a ball poured
    /// from a crate flies to the upper funnel, then rolls down the tilted floor toward the neck,
    /// colliding with the walls and the other balls, until the gate at the bottom of the neck stops
    /// it. Deterministic for a given seed and step sequence.
    /// </summary>
    public sealed class FunnelSim
    {
        public const float Step = 1f / 240, FlightTime = .4f, Tilt = 12f, AtGateMargin = .12f;
        private const float Spread = 1.7f, Scatter = 1.2f;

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
            internal float Vx, Vz, Wait, FromX, FromZ, ToX, ToZ, KickX, KickZ;
        }

        private readonly List<Ball> balls = new List<Ball>();
        private readonly Random rng;

        public FunnelSim(int seed) { rng = new Random(seed); }

        public IReadOnlyList<Ball> Balls => balls;

        /// <summary>
        /// Pours a ball from (x, z) after <paramref name="delay"/> seconds. <paramref name="spread"/> is
        /// its place in the crate's grid, from the middle: the balls of a crate land in the same pattern,
        /// wider, so they do not land on each other.
        /// </summary>
        public void Pour(int id, P2 from, float delay, P2 spread = default)
        {
            var b = new Ball(id) { X = from.X, Z = from.Z, FromX = from.X, FromZ = from.Z, Wait = delay };
            b.ToX = (from.X - spread.X) * .45f + spread.X * Spread + ((float)rng.NextDouble() - .5f) * .4f;
            b.ToZ = -4.6f + spread.Z * Spread + ((float)rng.NextDouble() - .5f) * .3f;
            // Each lands with its own push, so a crate's balls do not roll down in formation.
            b.KickX = ((float)rng.NextDouble() - .5f) * Scatter;
            b.KickZ = (float)rng.NextDouble() * Scatter * .5f;
            balls.Add(b);
        }

        public bool Remove(int id) => balls.RemoveAll(b => b.Id == id) > 0;

        /// <summary>True once the ball rests against the gate at the bottom of the neck.</summary>
        public static bool AtGate(Ball b) => b.Flight >= 1 && b.Z > GateZ - BallRadius - AtGateMargin;

        public void Advance(float seconds)
        {
            for (var t = seconds; t > 1e-6f; t -= Step) Integrate(Math.Min(Step, t));
        }

        private void Integrate(float h)
        {
            foreach (var b in balls)
            {
                if (b.Wait > 0) { b.Wait -= h; continue; }
                if (b.Flight < 1) { Fly(b, h); continue; }
                Roll(b, h);
            }
            for (var pass = 0; pass < 2; pass++)
                for (var i = 0; i < balls.Count; i++)
                    for (var j = i + 1; j < balls.Count; j++)
                        Collide(balls[i], balls[j]);
        }

        private static void Fly(Ball b, float h)
        {
            b.Flight = Math.Min(1, b.Flight + h / FlightTime);
            b.X = b.FromX + (b.ToX - b.FromX) * b.Flight;
            b.Z = b.FromZ + (b.ToZ - b.FromZ) * b.Flight;
            if (b.Flight < 1) return;
            b.Vx = b.KickX;
            b.Vz = (b.ToZ - b.FromZ) / FlightTime * .3f + b.KickZ;
        }

        private void Roll(Ball b, float h)
        {
            b.Vz += Tilt * h;
            // Light vibration and a pull toward the neck lanes, so balls never arch and jam.
            var lane = Neck - BallRadius;
            var outside = Math.Max(0, Math.Abs(b.X) - lane);
            b.Vx += (-Math.Sign(b.X) * outside * 12 - b.X * 1.5f + ((float)rng.NextDouble() - .5f) * 4) * h;
            if (b.Z > -3.8f && b.Z < -3f && Math.Sqrt(b.Vx * b.Vx + b.Vz * b.Vz) < .4f) { b.Vz += 6 * h; b.Vx += -Math.Sign(b.X) * 4 * h; }
            var roll = (float)Math.Exp(-.9 * h);
            b.Vx *= roll; b.Vz *= roll;
            b.X += b.Vx * h; b.Z += b.Vz * h;
            foreach (var w in Walls) CollideWall(b, w);
            if (b.Z > GateZ - BallRadius) { b.Z = GateZ - BallRadius; if (b.Vz > 0) b.Vz *= -.25f; }
            if (b.Z < FunnelBackZ + BallRadius) { b.Z = FunnelBackZ + BallRadius; b.Vz = Math.Abs(b.Vz) * .3f; }
        }

        private static void CollideWall(Ball b, float[] w)
        {
            float dx = w[2] - w[0], dz = w[3] - w[1];
            var u = Math.Max(0, Math.Min(1, ((b.X - w[0]) * dx + (b.Z - w[1]) * dz) / (dx * dx + dz * dz)));
            float cx = w[0] + dx * u, cz = w[1] + dz * u, nx = b.X - cx, nz = b.Z - cz;
            var d = (float)Math.Sqrt(nx * nx + nz * nz);
            if (d >= BallRadius || d < 1e-6f) return;
            nx /= d; nz /= d;
            b.X = cx + nx * BallRadius; b.Z = cz + nz * BallRadius;
            var vn = b.Vx * nx + b.Vz * nz;
            if (vn < 0) { b.Vx -= 1.45f * vn * nx; b.Vz -= 1.45f * vn * nz; }
        }

        private static void Collide(Ball a, Ball b)
        {
            if (a.Flight < 1 || b.Flight < 1) return;
            float dx = b.X - a.X, dz = b.Z - a.Z;
            var d = (float)Math.Sqrt(dx * dx + dz * dz);
            if (d >= 2 * BallRadius || d < 1e-6f) return;
            dx /= d; dz /= d;
            var o = (2 * BallRadius - d) / 2;
            a.X -= dx * o; a.Z -= dz * o; b.X += dx * o; b.Z += dz * o;
            var rv = (b.Vx - a.Vx) * dx + (b.Vz - a.Vz) * dz;
            if (rv >= 0) return;
            var imp = -rv * .68f; // restitution .36, equal masses
            a.Vx -= imp * dx; a.Vz -= imp * dz; b.Vx += imp * dx; b.Vz += imp * dz;
        }
    }
}
