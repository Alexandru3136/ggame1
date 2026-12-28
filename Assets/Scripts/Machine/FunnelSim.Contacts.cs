using System;
using System.Collections.Generic;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Machine
{
    /// <summary>The funnel's contacts: the walls, the gate, and ball against ball.</summary>
    public sealed partial class FunnelSim
    {
        /// <summary>The softest knock worth a sound, as a speed into the contact (world units per second).</summary>
        public const float MinImpact = .6f;
        /// <summary>A loud knock: about what a ball falling onto the pile makes.</summary>
        public const float LandImpact = 2.5f;
        private const int MaxImpacts = 32; // Kept while nobody takes them.
        private readonly List<float> impacts = new List<float>();

        /// <summary>Moves the knocks since the last call (landings, ball on ball, on a wall or the gate, by speed) into <paramref name="into"/>.</summary>
        public void TakeImpacts(List<float> into)
        {
            into.AddRange(impacts);
            impacts.Clear();
        }

        private void Knock(float speed)
        {
            if (speed >= MinImpact && impacts.Count < MaxImpacts) impacts.Add(speed);
        }

        private static void Cap(Ball b, float max)
        {
            var s = b.Speed;
            if (s <= max) return;
            b.Vx *= max / s; b.Vz *= max / s;
        }

        // Keeps a ball inside the walls and behind the gate, with soft bounces.
        private void Confine(Ball b)
        {
            foreach (var w in Walls) CollideWall(b, w);
            if (b.Z < FunnelBackZ + b.Radius) { b.Z = FunnelBackZ + b.Radius; b.Vz = Math.Abs(b.Vz) * WallBounce; }
            var limit = GateZ - b.Radius;
            if (b.Z < limit) return;
            b.Z = limit;
            b.Held = true;
            if (b.Vz <= 0) return;
            Knock(b.Vz);
            b.Vz = b.Vz > .8f ? -GateBounce * b.Vz : 0;
        }

        private void CollideWall(Ball b, float[] w)
        {
            float dx = w[2] - w[0], dz = w[3] - w[1];
            var u = Math.Max(0, Math.Min(1, ((b.X - w[0]) * dx + (b.Z - w[1]) * dz) / (dx * dx + dz * dz)));
            float cx = w[0] + dx * u, cz = w[1] + dz * u, nx = b.X - cx, nz = b.Z - cz;
            var d = (float)Math.Sqrt(nx * nx + nz * nz);
            if (d >= b.Radius || d < 1e-6f) return;
            nx /= d; nz /= d;
            b.X = cx + nx * b.Radius; b.Z = cz + nz * b.Radius;
            var vn = b.Vx * nx + b.Vz * nz;
            if (vn >= 0) return;
            Knock(-vn);
            var k = -vn > .5f ? 1 + WallBounce : 1;
            b.Vx -= k * vn * nx; b.Vz -= k * vn * nz;
        }

        // Equal balls, but the leader is not pushed aside by those still in the funnel: they make way for it.
        private void Collide(Ball a, Ball b)
        {
            if (a.InCrate || b.InCrate) return;
            float dx = b.X - a.X, dz = b.Z - a.Z, reach = a.Radius + b.Radius;
            if (Math.Abs(dx) > reach + .01f || Math.Abs(dz) > reach + .01f) return;
            var d = (float)Math.Sqrt(dx * dx + dz * dz);
            if (d >= reach + .01f || d < 1e-6f) return;
            if (dz > .1f) a.Held |= b.Held || b.Speed < 1; else if (dz < -.1f) b.Held |= a.Held || a.Speed < 1; // The one behind rests on it.
            if (d >= reach) return;
            dx /= d; dz /= d;
            float shareA = a == leader && !InMouth(b) ? 0 : b == leader && !InMouth(a) ? 1 : .5f, shareB = 1 - shareA;
            var o = Math.Min(reach - d, 2 * MaxPush);
            a.X -= dx * o * shareA; a.Z -= dz * o * shareA; b.X += dx * o * shareB; b.Z += dz * o * shareB;
            var rv = (b.Vx - a.Vx) * dx + (b.Vz - a.Vz) * dz;
            if (rv >= 0) return;
            Knock(-rv);
            var imp = -rv * (-rv > .4f ? 1 + BallBounce : 1);
            a.Vx -= imp * dx * shareA; a.Vz -= imp * dz * shareA; b.Vx += imp * dx * shareB; b.Vz += imp * dz * shareB;
        }
    }
}
