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
    /// The machine's layout in world units, the same numbers as the browser mockup: crates on a grid at the
    /// back, a wide shallow funnel with a neck one ball wide, the stadium belt, and the baskets in
    /// front. Core's <see cref="Core.BeltLayout.Default"/> is derived from this geometry.
    /// </summary>
    public static class MachineGeometry
    {
        public const int Slots = 36;
        public const float BeltStraight = 5.7f, BeltRadius = .62f, BeltZ = -1f;
        public const float BallRadius = .2f; // the ball's radius at belt scale
        /// <summary>Half the neck, one ball wide with a little play; the gate at its end, over the belt; and the board's back wall.</summary>
        public const float Neck = .25f, GateZ = -1.98f, FunnelBackZ = -9.95f;
        /// <summary>Where the funnel's shallow walls start, under the board's front edge, and where they end, at the neck.</summary>
        public const float BoardEdgeZ = -3.82f, FunnelTopZ = -3.72f, NeckTopZ = -2.55f, HalfWidth = 3.4f;
        public const float BasketHole = .45f;
        /// <summary>The board's most columns and rows, and the middle distance between two places, both ways.</summary>
        public const int CrateColumns = 6, CrateRows = 6;
        public const float CratePitch = 1f;
        /// <summary>How high a cat's ball sits in its crate over where it rolls in the funnel.</summary>
        public const float PocketHop = .2375f;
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
            new[] { HalfWidth, FunnelBackZ, HalfWidth, FunnelTopZ }, new[] { HalfWidth, FunnelTopZ, Neck, NeckTopZ }, new[] { Neck, NeckTopZ, Neck, GateZ },
            new[] { -Neck, GateZ, -Neck, NeckTopZ }, new[] { -Neck, NeckTopZ, -HalfWidth, FunnelTopZ }, new[] { -HalfWidth, FunnelTopZ, -HalfWidth, FunnelBackZ }
        };

        /// <summary>The funnel's floor inside the walls, counter-clockwise.</summary>
        public static readonly P2[] FunnelFloor = Outline.CounterClockwise(new[]
        {
            new P2(-HalfWidth, FunnelBackZ), new P2(HalfWidth, FunnelBackZ), new P2(HalfWidth, FunnelTopZ), new P2(Neck, NeckTopZ),
            new P2(Neck, NeckEndZ), new P2(-Neck, NeckEndZ), new P2(-Neck, NeckTopZ), new P2(-HalfWidth, FunnelTopZ)
        });

        /// <summary>The funnel's thick rim: a U around the floor, open where the neck meets the belt.</summary>
        public static readonly P2[] FunnelRim = Outline.CounterClockwise(new[]
        {
            new P2(-Neck - RimWidth, NeckEndZ), new P2(-Neck - RimWidth, NeckTopZ + RimDrop), new P2(-HalfWidth - RimWidth, FunnelTopZ + RimDrop),
            new P2(-HalfWidth - RimWidth, FunnelBackZ - RimWidth), new P2(HalfWidth + RimWidth, FunnelBackZ - RimWidth), new P2(HalfWidth + RimWidth, FunnelTopZ + RimDrop),
            new P2(Neck + RimWidth, NeckTopZ + RimDrop), new P2(Neck + RimWidth, NeckEndZ), new P2(Neck, NeckEndZ), new P2(Neck, NeckTopZ),
            new P2(HalfWidth, FunnelTopZ), new P2(HalfWidth, FunnelBackZ), new P2(-HalfWidth, FunnelBackZ), new P2(-HalfWidth, FunnelTopZ), new P2(-Neck, NeckTopZ), new P2(-Neck, NeckEndZ)
        });

        public const float RimWidth = .26f;
        private const float RimDrop = .22f, NeckEndZ = -2.02f; // The rim is as thick along the slant, and the neck stops short of the belt.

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

        /// <summary>The top-straight slot under the neck.</summary>
        public static int[] EntrySlots() => Enumerable.Range(0, Slots)
            .Where(i => BeltPoint(i).Z < BeltZ - BeltRadius + .01f)
            .OrderBy(i => Math.Abs(BeltPoint(i).X)).Take(1).ToArray();

        /// <summary>For each basket column, the bottom-straight slot nearest the basket's centre.</summary>
        public static int[] DropSlots() => BasketX
            .Select(x => Enumerable.Range(0, Slots).Where(i => BeltPoint(i).Z > BeltZ + .3f)
                .OrderBy(i => Math.Abs(BeltPoint(i).X - x)).First())
            .ToArray();

        /// <summary>Where the place in a column and row of a board of <paramref name="across"/> columns is; row 0 is nearest the funnel.</summary>
        public static P2 CratePoint(int column, int row, int across) =>
            new P2(Side * (column - (across - 1) / 2f) * CratePitch, BoardEdgeZ - (row + .5f) * CratePitch);

        /// <summary>Where basket k of a column sits; baskets past the last row stack on it, hidden.</summary>
        public static P2 BasketPoint(int column, int k) =>
            new P2(BasketX[column], BasketRowZ[Math.Min(k, BasketRowZ.Length - 1)]);

        /// <summary>The middle of a basket that starts on <paramref name="row"/> and takes <paramref name="rows"/> rows (2 for a double one).</summary>
        public static P2 BasketPoint(int column, int row, int rows) =>
            new P2(BasketX[column], (BasketRowZ[row] + BasketRowZ[row + rows - 1]) / 2);
    }
}
