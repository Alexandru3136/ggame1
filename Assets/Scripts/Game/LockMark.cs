using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    /// <summary>
    /// The gold things of the crates' and baskets' signs, one look for all: a padlock with a rounded body and a grey shackle,
    /// and the key that opens it, both on a dark edge so they read on any color.
    /// </summary>
    internal static class LockMark
    {
        private static readonly Color Gold = new Color(.82f, .56f, .13f), Steel = new Color(.5f, .52f, .58f), Dark = new Color(.2f, .15f, .22f);
        private static Mesh body, edge, shackle, bow, bowEdge, stick, stickEdge;

        /// <summary>A padlock around <paramref name="at"/>; without its keyhole where a count goes on it.</summary>
        public static void Padlock(Transform parent, P2 at, float y, float size, bool keyhole = true)
        {
            if (body == null)
            {
                body = ToyMesh.Slab(Outline.RoundedRect(.38f, .3f, .08f), .09f, .035f);
                edge = ToyMesh.Slab(Outline.RoundedRect(.45f, .37f, .115f), .05f, .02f);
                shackle = ToyMesh.Torus(.115f, .035f, 0, 360, 28, 8);
            }
            var root = Root(parent, at, y, size);
            Place(edge, root, Vector3.zero, Palette.Toy(Dark, .4f), "Edge");
            Place(shackle, root, World(new P2(0, -.17f), .05f), Palette.Toy(Steel, .8f), "Shackle");
            Place(body, root, Vector3.up * .03f, Palette.Toy(Gold, .8f), "Body");
            if (!keyhole) return;
            Make(PrimitiveType.Sphere, root, World(new P2(0, -.03f), .12f), new Vector3(.1f, .02f, .1f), Dark);
            Make(PrimitiveType.Cube, root, World(new P2(0, .05f), .12f), new Vector3(.045f, .015f, .11f), Dark);
        }

        /// <summary>A key, its bow away from the player and its teeth to the left.</summary>
        public static void Key(Transform parent, P2 at, float y, float size)
        {
            if (bow == null)
            {
                bow = ToyMesh.Torus(.085f, .034f, 0, 360, 28, 8);
                bowEdge = ToyMesh.Torus(.085f, .062f, 0, 360, 28, 8);
                stick = ToyMesh.Slab(Outline.RoundedRect(.065f, .3f, .03f), .05f, .02f);
                stickEdge = ToyMesh.Slab(Outline.RoundedRect(.125f, .36f, .06f), .03f, .01f);
            }
            var root = Root(parent, at, y, size);
            foreach (var gold in new[] { false, true })
            {
                var look = gold ? Palette.Toy(Gold, .8f) : Palette.Toy(Dark, .4f);
                var up = gold ? .035f : 0;
                Place(gold ? bow : bowEdge, root, World(new P2(0, -.15f), up), look, "Bow");
                Place(gold ? stick : stickEdge, root, World(new P2(0, .09f), up), look, "Stick");
                foreach (var z in new[] { .12f, .2f })
                    Make(PrimitiveType.Cube, root, World(new P2(-.06f, z), up + .02f), gold ? new Vector3(.1f, .05f, .045f) : new Vector3(.15f, .03f, .1f), gold ? Gold : Dark);
            }
        }

        private static Transform Root(Transform parent, P2 at, float y, float size)
        {
            var root = new GameObject("Mark").transform;
            root.SetParent(parent, false);
            root.localPosition = World(at, y);
            root.localScale = Vector3.one * size;
            return root;
        }
    }
}
