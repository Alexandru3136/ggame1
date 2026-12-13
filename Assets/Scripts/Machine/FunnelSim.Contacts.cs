using System;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Machine
{
    /// <summary>The funnel's contacts: the walls, the gate's lip with its three cups, and ball against ball.</summary>
    public sealed partial class FunnelSim
    {
        // How far the lip sits back from the gate line at x (0 in a cup, CupDepth on a ridge), and its slope.
        private static float Lip(float x, out float slope)
        {
            var k = 2 * Math.PI / LaneX;
            slope = CupDepth * (float)(k * Math.Sin(k * x)) / 2;
            return CupDepth * (1 - (float)Math.Cos(k * x)) / 2;
        }

        private static void Cap(Ball b, float max)
        {
            var s = b.Speed;
            if (s <= max) return;
            b.Vx *= max / s; b.Vz *= max / s;
        }

        // Keeps a ball inside the walls, off the back wall and behind the gate's lip, with soft bounces. On the
        // lip it slides into the nearest cup, slowed by friction (h of it per call), and a slow one stops dead.
        private static void Confine(Ball b, float h)
        {
            foreach (var w in Walls) CollideWall(b, w);
            if (b.Z < FunnelBackZ + BallRadius) { b.Z = FunnelBackZ + BallRadius; b.Vz = Math.Abs(b.Vz) * WallBounce; }
            var limit = GateZ - BallRadius - Lip(b.X, out var slope);
            if (b.Z < limit) return;
            b.Z = limit;
            b.Held = true;
            var length = (float)Math.Sqrt(slope * slope + 1);
            float nx = slope / length, nz = 1 / length, vn = b.Vx * nx + b.Vz * nz; // n points into the lip.
            if (vn > 0) { var k = vn > .5f ? 1 + GateBounce : 1; b.Vx -= k * vn * nx; b.Vz -= k * vn * nz; }
            var friction = (float)Math.Exp(-GateFriction * h);
            b.Vx *= friction;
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
            if (vn < 0) { b.Vx -= (1 + WallBounce) * vn * nx; b.Vz -= (1 + WallBounce) * vn * nz; }
        }

        private static void Collide(Ball a, Ball b)
        {
            if (a.Flight < 1 || b.Flight < 1) return;
            float dx = b.X - a.X, dz = b.Z - a.Z;
            var d = (float)Math.Sqrt(dx * dx + dz * dz);
            if (d >= 2 * BallRadius + .01f || d < 1e-6f) return;
            if (dz > .1f) a.Held = true; else if (dz < -.1f) b.Held = true; // The one behind rests on the other.
            if (d >= 2 * BallRadius) return;
            dx /= d; dz /= d;
            var o = Math.Min((2 * BallRadius - d) / 2, MaxPush);
            a.X -= dx * o; a.Z -= dz * o; b.X += dx * o; b.Z += dz * o;
            var rv = (b.Vx - a.Vx) * dx + (b.Vz - a.Vz) * dz;
            if (rv >= 0) return;
            var imp = -rv * (1 + BallBounce) / 2; // Equal masses.
            a.Vx -= imp * dx; a.Vz -= imp * dz; b.Vx += imp * dx; b.Vz += imp * dz;
        }
    }
}
