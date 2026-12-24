using System;
using System.Linq;

namespace CatConveyor.Machine
{
    /// <summary>A point on the machine's floor plane: x to the right, z toward the player.</summary>
    public readonly struct P2
    {
        public P2(float x, float z) { X = x; Z = z; }
        public float X { get; }
        public float Z { get; }
    }

    /// <summary>
    /// The machine's layout in world units, the same numbers as the browser mockup: crates at the
    /// back, the funnel narrowing to a neck three balls wide, the stadium belt, and the baskets in
    /// front. Core's <see cref="Core.BeltLayout.Default"/> is derived from this geometry.
    /// </summary>
    public static class MachineGeometry
    {
        public const int Slots = 36;
        public const float BeltStraight = 5.7f, BeltRadius = .62f, BeltZ = -1f;
        public const float BallRadius = .2f; // the ball's radius at belt scale
        public const float Neck = .78f, GateZ = -2.05f, FunnelBackZ = -9.7f;
        public const float CratePitch = 1.11f, BasketHole = .45f;
        /// <summary>The board's columns, and the depth of an open crate at the front and of a closed one behind it.</summary>
        public const int CrateColumns = 6;
        public const float FrontDepth = .92f, LidDepth = .58f;
        /// <summary>The board's rows from the back to the front one, whose crates are open: the closed ones behind are lower.</summary>
        public static readonly float[] CrateRowZ = { -9.29f, -8.66f, -8.03f, -7.4f, -6.77f, -5.96f };
        public static readonly float[] BasketX = { 2.28f, .76f, -.76f, -2.28f };
        /// <summary>
        /// Which way Core's columns run on the machine, 1 to the right or -1 to the left. The belt turns against the
        /// clock, so the cats pass the baskets from left to right; Core counts both columns and slots the other way,
        /// so the levels play as they were tuned and only their picture is mirrored.
        /// </summary>
        public const int Side = -1;
        public static readonly float[] BasketRowZ = { .75f, 1.39f, 2.03f, 2.67f, 3.31f };

        /// <summary>Funnel walls the waiting balls collide with, as (x1, z1, x2, z2) segments.</summary>
        public static readonly float[][] Walls =
        {
            new[] { 3.4f, FunnelBackZ, 3.4f, -4.8f }, new[] { 3.4f, -4.8f, Neck, -3.1f }, new[] { Neck, -3.1f, Neck, -2.2f },
            new[] { -Neck, -2.2f, -Neck, -3.1f }, new[] { -Neck, -3.1f, -3.4f, -4.8f }, new[] { -3.4f, -4.8f, -3.4f, FunnelBackZ }
        };

        /// <summary>The funnel's floor inside the walls, counter-clockwise.</summary>
        public static readonly P2[] FunnelFloor = Outline.CounterClockwise(new[]
        {
            new P2(-3.4f, FunnelBackZ), new P2(3.4f, FunnelBackZ), new P2(3.4f, -4.8f), new P2(Neck, -3.1f),
            new P2(Neck, -2.2f), new P2(-Neck, -2.2f), new P2(-Neck, -3.1f), new P2(-3.4f, -4.8f)
        });

        /// <summary>The funnel's thick rim: a U around the floor, open where the neck meets the belt.</summary>
        public static readonly P2[] FunnelRim = Outline.CounterClockwise(new[]
        {
            new P2(-Neck - RimWidth, -2.2f), new P2(-Neck - RimWidth, -2.98f), new P2(-3.4f - RimWidth, -4.66f),
            new P2(-3.4f - RimWidth, FunnelBackZ - RimWidth), new P2(3.4f + RimWidth, FunnelBackZ - RimWidth), new P2(3.4f + RimWidth, -4.66f),
            new P2(Neck + RimWidth, -2.98f), new P2(Neck + RimWidth, -2.2f), new P2(Neck, -2.2f), new P2(Neck, -3.1f),
            new P2(3.4f, -4.8f), new P2(3.4f, FunnelBackZ), new P2(-3.4f, FunnelBackZ), new P2(-3.4f, -4.8f), new P2(-Neck, -3.1f), new P2(-Neck, -2.2f)
        });

        public const float RimWidth = .26f;

        public static float BeltLength => 2 * BeltStraight + 2 * (float)Math.PI * BeltRadius;

        /// <summary>Point at belt position t (slot units, wraps): along the top straight to the left, then against the clock.</summary>
        public static P2 BeltPoint(float t)
        {
            var p = Clockwise(t);
            return new P2(Side * p.X, p.Z);
        }

        private static P2 Clockwise(float t)
        {
            float st = BeltStraight, r = BeltRadius, z = BeltZ;
            var d = ((t % Slots + Slots) % Slots) / Slots * BeltLength;
            if (d < st) return new P2(-st / 2 + d, z - r);
            d -= st;
            if (d < Math.PI * r) { var a = -Math.PI / 2 + d / r; return new P2(st / 2 + r * (float)Math.Cos(a), z + r * (float)Math.Sin(a)); }
            d -= (float)Math.PI * r;
            if (d < st) return new P2(st / 2 - d, z + r);
            d -= st;
            var b = Math.PI / 2 + d / r;
            return new P2(-st / 2 + r * (float)Math.Cos(b), z + r * (float)Math.Sin(b));
        }

        /// <summary>The three top-straight slots under the neck, downstream first (the belt moves to higher indices).</summary>
        public static int[] EntrySlots() => Enumerable.Range(0, Slots)
            .Where(i => BeltPoint(i).Z < BeltZ - BeltRadius + .01f)
            .OrderBy(i => Math.Abs(BeltPoint(i).X)).Take(3).OrderByDescending(i => i).ToArray();

        /// <summary>For each basket column, the bottom-straight slot nearest the basket's centre.</summary>
        public static int[] DropSlots() => BasketX
            .Select(x => Enumerable.Range(0, Slots).Where(i => BeltPoint(i).Z > BeltZ + .3f)
                .OrderBy(i => Math.Abs(BeltPoint(i).X - x)).First())
            .ToArray();

        /// <summary>Where crate k of a column of <paramref name="count"/> sits; the front crate is nearest the funnel.</summary>
        public static P2 CratePoint(int column, int k, int count) =>
            new P2(Side * (column - (CrateColumns - 1) / 2f) * CratePitch, CrateRowZ[Math.Max(0, CrateRowZ.Length - count + k)]);

        /// <summary>Where basket k of a column sits; baskets past the last row stack on it, hidden.</summary>
        public static P2 BasketPoint(int column, int k) =>
            new P2(BasketX[column], BasketRowZ[Math.Min(k, BasketRowZ.Length - 1)]);

        /// <summary>The middle of a basket that starts on <paramref name="row"/> and takes <paramref name="rows"/> rows (2 for a double one).</summary>
        public static P2 BasketPoint(int column, int row, int rows) =>
            new P2(BasketX[column], (BasketRowZ[row] + BasketRowZ[row + rows - 1]) / 2);
    }
}
