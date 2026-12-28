using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    public static partial class CrateMark
    {
        private static readonly System.Collections.Generic.Dictionary<float, Mesh> Rims = new System.Collections.Generic.Dictionary<float, Mesh>(); // By depth.

        /// <summary>
        /// The lower layer of a two-layer crate (<see cref="Core.CrateSpec.Under"/>): a slightly wider, lower box of its color under the
        /// crate, and in a corner, on a dark badge, a ball of its color, with its symbol if there is one.
        /// </summary>
        public static void Layer(Transform crate, Transform signs, float top, float width, float depth, Color under, Sprite symbol)
        {
            if (!Rims.TryGetValue(depth, out var rim)) Rims[depth] = rim = ToyMesh.Slab(Outline.RoundedRect(width + .03f, depth + .03f, .2f), .14f, .05f);
            Place(rim, crate, Vector3.zero, Palette.Toy(under, .75f), "Lower layer");
            var at = World(new P2(width / 2 - BadgeIn, BadgeZ), top);
            Make(PrimitiveType.Sphere, signs, at, new Vector3(BadgeSize, .05f, BadgeSize), Dark);
            Make(PrimitiveType.Sphere, signs, at + Vector3.up * .02f, new Vector3(.25f, .07f, .25f), under);
            if (symbol == null) return;
            var mark = new GameObject("Symbol", typeof(SpriteRenderer)).transform; // Flat on the ball, its top away from the camera.
            mark.SetParent(signs, false);
            mark.localPosition = at + Vector3.up * .07f;
            mark.localRotation = Quaternion.Euler(90, 0, 0);
            mark.localScale = Vector3.one * .2f;
            mark.GetComponent<SpriteRenderer>().sprite = symbol;
        }
    }
}
