using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>Builds the prototype's primitives and meshes, and maps the machine's floor plane into the scene.</summary>
    public static class Shapes
    {
        /// <summary>
        /// The machine's z points toward the player; Unity's camera looks along +z, so z is flipped to
        /// keep the mockup's left and right.
        /// </summary>
        public static Vector3 World(P2 p, float y) => new Vector3(p.X, y, -p.Z);

        public static GameObject Make(PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Color color, bool collider = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = Palette.Material(color);
            if (!collider) Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        /// <summary>A shared mesh placed under <paramref name="parent"/>, casting and receiving shadows.</summary>
        public static GameObject Place(Mesh mesh, Transform parent, Vector3 position, Material material, string name = "Part")
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        private static Mesh cone;

        /// <summary>A cone: base circle of radius 1 at y = 0, tip at y = 1, sides only (for the ears).</summary>
        public static Mesh Cone => cone != null ? cone : cone = BuildCone(20);

        private static Mesh BuildCone(int sides)
        {
            var vertices = new Vector3[sides * 3];
            var triangles = new int[sides * 3];
            for (var i = 0; i < sides; i++)
            {
                float a0 = 2 * Mathf.PI * i / sides, a1 = 2 * Mathf.PI * (i + 1) / sides;
                vertices[3 * i] = new Vector3(Mathf.Cos(a0), 0, Mathf.Sin(a0));
                vertices[3 * i + 1] = Vector3.up;
                vertices[3 * i + 2] = new Vector3(Mathf.Cos(a1), 0, Mathf.Sin(a1));
                for (var k = 0; k < 3; k++) triangles[3 * i + k] = 3 * i + k; // Clockwise seen from outside.
            }
            var mesh = new Mesh { name = "Cone", vertices = vertices, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static void Clear(Transform parent)
        {
            for (var i = parent.childCount - 1; i >= 0; i--) Object.Destroy(parent.GetChild(i).gameObject);
        }
    }
}
