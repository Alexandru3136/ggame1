using System.Collections.Generic;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Meshes for the machine's rounded toy look: outlines (see <see cref="Outline"/>) raised into
    /// slabs with a rounded top edge, the belt's ring, and tori. Open at the bottom, which the camera
    /// never sees.
    /// </summary>
    public static class ToyMesh
    {
        private const int BevelSteps = 3;

        /// <summary>The outline raised to <paramref name="height"/>, its top edge rounded with radius <paramref name="bevel"/>.</summary>
        public static Mesh Slab(P2[] outline, float height, float bevel)
        {
            var build = new Builder();
            build.Wall(outline, height, bevel, 1);
            var top = Outline.Inset(outline, bevel);
            build.Cap(top, Outline.Triangulate(top), height);
            return build.Finish("Slab");
        }

        /// <summary>A band between two outlines with the same point count (the belt between two stadiums).</summary>
        public static Mesh Ring(P2[] outer, P2[] inner, float height, float bevel)
        {
            var build = new Builder();
            build.Wall(outer, height, bevel, 1);
            build.Wall(inner, height, bevel, -1);
            var triangles = new List<int>();
            for (int i = 0, n = outer.Length; i < n; i++)
            {
                int j = (i + 1) % n;
                triangles.AddRange(new[] { i, j, n + j, i, n + j, n + i });
            }
            var points = new List<P2>(Outline.Inset(outer, bevel));
            points.AddRange(Outline.Inset(inner, -bevel));
            build.Cap(points, triangles.ToArray(), height);
            return build.Finish("Ring");
        }

        /// <summary>A tube of radius <paramref name="tube"/> around a flat circle of radius <paramref name="radius"/>; an arc when span &lt; 360.</summary>
        public static Mesh Torus(float radius, float tube, float from = 0, float span = 360, int around = 32, int sides = 10)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            for (var i = 0; i <= around; i++)
            {
                var a = (from + span * i / around) * Mathf.Deg2Rad;
                var dir = Shapes.World(new P2(Mathf.Cos(a), Mathf.Sin(a)), 0);
                for (var k = 0; k <= sides; k++)
                {
                    var b = 2 * Mathf.PI * k / sides;
                    var normal = dir * Mathf.Cos(b) + Vector3.up * Mathf.Sin(b);
                    vertices.Add(dir * radius + normal * tube);
                    normals.Add(normal);
                }
            }
            for (var i = 0; i < around; i++)
                for (var k = 0; k < sides; k++)
                {
                    int v = i * (sides + 1) + k, w = v + sides + 1;
                    Builder.Face(triangles, vertices, normals, v, w, w + 1);
                    Builder.Face(triangles, vertices, normals, v, w + 1, v + 1);
                }
            var mesh = new Mesh { name = "Torus" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private sealed class Builder
        {
            private readonly List<Vector3> vertices = new List<Vector3>();
            private readonly List<Vector3> normals = new List<Vector3>();
            private readonly List<int> triangles = new List<int>();

            /// <summary>
            /// Side wall and rounded edge of an outline: side 1 for an outer edge (rounding inward),
            /// -1 for a hole's edge.
            /// </summary>
            public void Wall(P2[] outline, float height, float bevel, int side)
            {
                var n = outline.Length;
                var outward = new Vector3[n];
                for (var i = 0; i < n; i++)
                {
                    var (ax, az) = Outline.InwardNormal(outline[(i + n - 1) % n], outline[i]);
                    var (bx, bz) = Outline.InwardNormal(outline[i], outline[(i + 1) % n]);
                    outward[i] = Shapes.World(new P2(-(ax + bx) * side, -(az + bz) * side), 0).normalized;
                }
                bevel = Mathf.Min(bevel, height);
                var start = vertices.Count;
                var rings = BevelSteps + 2;
                for (var r = 0; r < rings; r++)
                {
                    var angle = r == 0 ? 0 : (r - 1) * 90f / BevelSteps * Mathf.Deg2Rad;
                    var y = r == 0 ? 0 : height - bevel + bevel * Mathf.Sin(angle);
                    var ring = Outline.Inset(outline, side * bevel * (1 - Mathf.Cos(angle)));
                    for (var i = 0; i < n; i++)
                    {
                        vertices.Add(Shapes.World(ring[i], y));
                        normals.Add((outward[i] * Mathf.Cos(angle) + Vector3.up * Mathf.Sin(angle)).normalized);
                    }
                }
                for (var r = 0; r + 1 < rings; r++)
                    for (var i = 0; i < n; i++)
                    {
                        int a = start + r * n + i, b = start + r * n + (i + 1) % n;
                        Face(triangles, vertices, normals, a, b, b + n);
                        Face(triangles, vertices, normals, a, b + n, a + n);
                    }
            }

            /// <summary>A flat top at <paramref name="height"/> over the given points, facing up.</summary>
            public void Cap(IReadOnlyList<P2> points, int[] cap, float height)
            {
                var start = vertices.Count;
                for (var i = 0; i < points.Count; i++)
                {
                    vertices.Add(Shapes.World(points[i], height));
                    normals.Add(Vector3.up);
                }
                for (var i = 0; i < cap.Length; i += 3) Face(triangles, vertices, normals, start + cap[i], start + cap[i + 1], start + cap[i + 2]);
            }

            public Mesh Finish(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(vertices);
                mesh.SetNormals(normals);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateBounds();
                return mesh;
            }

            /// <summary>Adds a triangle wound so it faces the way its vertex normals point.</summary>
            public static void Face(List<int> triangles, List<Vector3> vertices, List<Vector3> normals, int a, int b, int c)
            {
                var facing = Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]);
                var wanted = normals[a] + normals[b] + normals[c];
                if (Vector3.Dot(facing, wanted) < 0) (b, c) = (c, b);
                triangles.Add(a);
                triangles.Add(b);
                triangles.Add(c);
            }
        }
    }
}
