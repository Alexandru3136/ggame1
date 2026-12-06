using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>Builds the prototype's primitives and maps the machine's floor plane into the scene.</summary>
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

        public static void Clear(Transform parent)
        {
            for (var i = parent.childCount - 1; i >= 0; i--) Object.Destroy(parent.GetChild(i).gameObject);
        }
    }
}
