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
    /// The machine's layout in world units: crates on a grid at the back, as big as the board's columns and rows
    /// let them, a wide shallow funnel with a neck one ball wide, the stadium belt, and the baskets in
    /// front. Core's <see cref="Core.BeltLayout.Default"/> is derived from this geometry.
    /// </summary>
    public static class MachineGeometry
    {
        public const int Slots = 36;
        /// <summary>How much bigger the belt, its balls and the baskets are than in the mockup, which the numbers times this come from.</summary>
        public const float Big = 1.15f;
        public const float BeltStraight = 5.7f * Big, BeltRadius = .62f * Big, BeltZ = -1f, BeltHalfWidth = .31f * Big;
        public const float BallRadius = .2f * Big; // the ball's radius at belt scale
        /// <summary>Half the neck, one ball wide with a little play; the gate at its end, over the belt; and the board's back wall.</summary>
        public const float Neck = .25f * Big, GateZ = BeltZ - .98f * Big, FunnelBackZ = BoardEdgeZ - BoardDepth - .1f;
        /// <summary>Where the funnel's shallow walls start, under the board's front edge, and where they end, at the neck.</summary>
        public const float NeckTopZ = BeltZ - 1.55f * Big, FunnelTopZ = NeckTopZ - (HalfWidth - Neck) * .36f, BoardEdgeZ = FunnelTopZ - .1f, HalfWidth = 4.05f;
        public const float BasketHole = .45f; // Before the baskets are drawn Big.
        /// <summary>The room the board has, side to side and front to back, and a crate's most size (1 is its size on a board of six rows).</summary>
        public const float BoardWidth = 2 * HalfWidth - .3f, BoardDepth = 6f, MostPitch = 1.3f;
        /// <summary>The share of the room a low board leaves free that is under it, toward the funnel.</summary>
        private const float Lift = .3f;
        public static readonly float[] BasketX = { 2.28f * Big, .76f * Big, -.76f * Big, -2.28f * Big };
        /// <summary>
        /// Which way Core's columns run on the machine, 1 to the right or -1 to the left. The belt turns against the
        /// clock, so the cats pass the baskets from left to right; Core counts both columns and slots the other way,
        /// so the levels play as they were tuned and only their picture is mirrored.
        /// </summary>
        public const int Side = -1;
        public static readonly float[] BasketRowZ = { BeltZ + 1.75f * Big, BeltZ + 2.39f * Big, BeltZ + 3.03f * Big, BeltZ + 3.67f * Big };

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

        /// <summary>The funnel's thick rim: a U around the floor, round at the back, open where the neck meets the belt.</summary>
        public static readonly P2[] FunnelRim = Outline.CounterClockwise(Outline.Rounded(Outline.Rounded(new[]
        {
            new P2(-Neck - RimWidth, NeckEndZ), new P2(-Neck - RimWidth, NeckTopZ + RimDrop), new P2(-HalfWidth - RimWidth, FunnelTopZ + RimDrop),
            new P2(-HalfWidth - RimWidth, FunnelBackZ - RimWidth), new P2(HalfWidth + RimWidth, FunnelBackZ - RimWidth), new P2(HalfWidth + RimWidth, FunnelTopZ + RimDrop),
            new P2(Neck + RimWidth, NeckTopZ + RimDrop), new P2(Neck + RimWidth, NeckEndZ), new P2(Neck, NeckEndZ), new P2(Neck, NeckTopZ),
            new P2(HalfWidth, FunnelTopZ), new P2(HalfWidth, FunnelBackZ), new P2(-HalfWidth, FunnelBackZ), new P2(-HalfWidth, FunnelTopZ), new P2(-Neck, NeckTopZ), new P2(-Neck, NeckEndZ)
        }, .5f, 6, 11, 12), .7f, 6, 3, 4));

        public const float RimWidth = .26f;
        private const float RimDrop = .22f, NeckEndZ = BeltZ - 1.02f * Big; // The rim is as thick along the slant, and the neck stops short of the belt.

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

        /// <summary>The middle distance between two places, both ways, of a board of that many columns and rows; its crates are drawn this much bigger.</summary>
        public static float CratePitch(int across, int rows) => Math.Min(MostPitch, Math.Min(BoardWidth / across, BoardDepth / rows));

        /// <summary>Where the place in a column and row of a board of <paramref name="across"/> columns and <paramref name="rows"/> rows is; row 0 is nearest the funnel.</summary>
        public static P2 CratePoint(int column, int row, int across, int rows)
        {
            var pitch = CratePitch(across, rows);
            return new P2(Side * (column - (across - 1) / 2f) * pitch, BoardEdgeZ - (BoardDepth - rows * pitch) * Lift - (row + .5f) * pitch);
        }

        /// <summary>Where basket k of a column sits; baskets past the last row stack on it, hidden.</summary>
        public static P2 BasketPoint(int column, int k) =>
            new P2(BasketX[column], BasketRowZ[Math.Min(k, BasketRowZ.Length - 1)]);

        /// <summary>The middle of a basket that starts on <paramref name="row"/> and takes <paramref name="rows"/> rows (2 for a double one).</summary>
        public static P2 BasketPoint(int column, int row, int rows) =>
            new P2(BasketX[column], (BasketRowZ[row] + BasketRowZ[row + rows - 1]) / 2);
    }
}
