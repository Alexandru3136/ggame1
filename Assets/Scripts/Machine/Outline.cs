using System;
using System.Collections.Generic;

namespace CatConveyor.Machine
{
    /// <summary>
    /// Closed 2D outlines on the machine's floor plane, counter-clockwise (x right, z toward the
    /// player), for the rounded toy shapes of the machine: crates, baskets, belt and funnel rim.
    /// </summary>
    public static class Outline
    {
        /// <summary>A w x d rectangle centred on the origin, its corners rounded with radius r.</summary>
        public static P2[] RoundedRect(float w, float d, float r, int arc = 6)
        {
            r = Math.Max(0, Math.Min(r, Math.Min(w, d) / 2));
            float x = w / 2 - r, z = d / 2 - r;
            var points = new List<P2>();
            Arc(points, x, -z, r, -90, 90, arc);
            Arc(points, x, z, r, 0, 90, arc);
            Arc(points, -x, z, r, 90, 90, arc);
            Arc(points, -x, -z, r, 180, 90, arc);
            return Dedupe(points);
        }

        /// <summary>The belt's shape: two half circles of radius r joined by straights of length <paramref name="straight"/>.</summary>
        public static P2[] Stadium(float straight, float r, int arc = 16)
        {
            var points = new List<P2>();
            Arc(points, straight / 2, 0, r, -90, 180, arc);
            Arc(points, -straight / 2, 0, r, 90, 180, arc);
            return Dedupe(points);
        }

        /// <summary>Twice the signed area: positive when the outline runs counter-clockwise.</summary>
        public static float Area2(IReadOnlyList<P2> points)
        {
            var sum = 0f;
            for (int i = 0, n = points.Count; i < n; i++)
            {
                P2 a = points[i], b = points[(i + 1) % n];
                sum += a.X * b.Z - b.X * a.Z;
            }
            return sum;
        }

        /// <summary>The same outline running counter-clockwise.</summary>
        public static P2[] CounterClockwise(IReadOnlyList<P2> points)
        {
            var copy = new List<P2>(points);
            if (Area2(copy) < 0) copy.Reverse();
            return copy.ToArray();
        }

        /// <summary>
        /// Moves every edge of a counter-clockwise outline inward by <paramref name="inset"/> (outward
        /// when negative); corners follow the meeting point of their two edges.
        /// </summary>
        public static P2[] Inset(IReadOnlyList<P2> points, float inset)
        {
            var n = points.Count;
            var result = new P2[n];
            for (var i = 0; i < n; i++)
            {
                var (ax, az) = InwardNormal(points[(i + n - 1) % n], points[i]);
                var (bx, bz) = InwardNormal(points[i], points[(i + 1) % n]);
                float mx = ax + bx, mz = az + bz, dot = ax * mx + az * mz;
                var scale = Math.Abs(dot) < 1e-4f ? 0 : inset / dot; // Miter: keeps both edges `inset` away.
                result[i] = new P2(points[i].X + mx * scale, points[i].Z + mz * scale);
            }
            return result;
        }

        /// <summary>
        /// The same outline with round corners: each starts <paramref name="r"/> before the point and ends as far after it, or
        /// at half a shorter edge. With <paramref name="only"/>, just those points' corners.
        /// </summary>
        public static P2[] Rounded(IReadOnlyList<P2> points, float r, int arc = 4, params int[] only)
        {
            var result = new List<P2>();
            for (int i = 0, n = points.Count; i < n; i++)
            {
                P2 a = points[(i + n - 1) % n], p = points[i], b = points[(i + 1) % n];
                if (only.Length > 0 && Array.IndexOf(only, i) < 0) { result.Add(p); continue; }
                P2 from = Toward(p, a, r), to = Toward(p, b, r);
                for (var k = 0; k <= arc; k++)
                {
                    float t = k / (float)arc, u = 1 - t;
                    result.Add(new P2(u * u * from.X + 2 * u * t * p.X + t * t * to.X, u * u * from.Z + 2 * u * t * p.Z + t * t * to.Z));
                }
            }
            return Dedupe(result);
        }

        private static P2 Toward(P2 from, P2 to, float distance)
        {
            float dx = to.X - from.X, dz = to.Z - from.Z;
            var share = Math.Min(.5f, distance / Math.Max(1e-6f, (float)Math.Sqrt(dx * dx + dz * dz)));
            return new P2(from.X + dx * share, from.Z + dz * share);
        }

        /// <summary>Unit normal of edge a→b pointing into a counter-clockwise outline.</summary>
        public static (float X, float Z) InwardNormal(P2 a, P2 b)
        {
            float dx = b.X - a.X, dz = b.Z - a.Z, length = (float)Math.Sqrt(dx * dx + dz * dz);
            return length < 1e-6f ? (0, 0) : (-dz / length, dx / length);
        }

        /// <summary>
        /// Splits a simple counter-clockwise outline into triangles by ear clipping; each triple
        /// indexes <paramref name="points"/> and runs counter-clockwise.
        /// </summary>
        public static int[] Triangulate(IReadOnlyList<P2> points)
        {
            var left = new List<int>();
            for (var i = 0; i < points.Count; i++) left.Add(i);
            var triangles = new List<int>();
            for (var guard = 0; left.Count > 3 && guard < 4 * points.Count * points.Count; guard++)
            {
                var ear = FindEar(points, left);
                if (ear < 0) break; // Not a simple polygon: fall back to a fan for what is left.
                var n = left.Count;
                triangles.AddRange(new[] { left[(ear + n - 1) % n], left[ear], left[(ear + 1) % n] });
                left.RemoveAt(ear);
            }
            for (var i = 1; i + 1 < left.Count; i++) triangles.AddRange(new[] { left[0], left[i], left[i + 1] });
            return triangles.ToArray();
        }

        private static int FindEar(IReadOnlyList<P2> points, List<int> left)
        {
            var n = left.Count;
            for (var k = 0; k < n; k++)
            {
                P2 a = points[left[(k + n - 1) % n]], b = points[left[k]], c = points[left[(k + 1) % n]];
                if (Cross(a, b, c) <= 1e-7f) continue; // Reflex or flat corner.
                var empty = true;
                for (var j = 0; j < n && empty; j++)
                {
                    var p = points[left[j]];
                    if (j == k || j == (k + n - 1) % n || j == (k + 1) % n) continue;
                    empty = !(Cross(a, b, p) >= 0 && Cross(b, c, p) >= 0 && Cross(c, a, p) >= 0);
                }
                if (empty) return k;
            }
            return -1;
        }

        private static float Cross(P2 a, P2 b, P2 c) => (b.X - a.X) * (c.Z - a.Z) - (b.Z - a.Z) * (c.X - a.X);

        // An arc of radius r around (cx, cz), counter-clockwise from `from` degrees over `span` degrees.
        private static void Arc(List<P2> points, float cx, float cz, float r, float from, float span, int steps)
        {
            for (var i = 0; i <= steps; i++)
            {
                var a = (from + span * i / (float)steps) * Math.PI / 180;
                points.Add(new P2(cx + r * (float)Math.Cos(a), cz + r * (float)Math.Sin(a)));
            }
        }

        private static P2[] Dedupe(List<P2> points)
        {
            var result = new List<P2>();
            foreach (var p in points)
            {
                if (result.Count > 0 && Near(result[result.Count - 1], p)) continue;
                result.Add(p);
            }
            if (result.Count > 1 && Near(result[0], result[result.Count - 1])) result.RemoveAt(result.Count - 1);
            return result.ToArray();
        }

        private static bool Near(P2 a, P2 b) => Math.Abs(a.X - b.X) < 1e-5f && Math.Abs(a.Z - b.Z) < 1e-5f;
    }
}
