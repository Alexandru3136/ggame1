using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    // The pieces of the board: arrows on lids, sacks, and the sign of a gate.
    public static partial class CrateMark
    {
        private static readonly Color Cloth = Palette.Hex(Look.Rgb("sack", 0x5f7196)), Ribbon = Palette.Hex(Look.Rgb("ribbon", 0xff9a2e));
        private static Mesh arrow, arrowEdge, pillow, tie, two;

        /// <summary>A big arrow on a closed lid, white in a darker edge of the crate's color, pointing to the crate it waits for.</summary>
        public static void Arrow(Transform crate, float top, Color color, Way way)
        {
            if (arrow == null)
            {
                P2[] Points(float grow) => Outline.Rounded(Outline.CounterClockwise(new[]
                {
                    new P2(-.115f - grow, -.3f - grow), new P2(.115f + grow, -.3f - grow), new P2(.115f + grow, .0f - grow), new P2(.31f + 1.6f * grow, .0f - grow),
                    new P2(0, .33f + 1.4f * grow), new P2(-.31f - 1.6f * grow, .0f - grow), new P2(-.115f - grow, .0f - grow)
                }), .05f);
                arrow = ToyMesh.Slab(Points(0), .07f, .03f);
                arrowEdge = ToyMesh.Slab(Points(.05f), .03f, .01f);
            }
            var pivot = new GameObject("Arrow").transform; // Drawn toward the funnel, then turned.
            pivot.SetParent(crate, false);
            pivot.localPosition = Vector3.up * top;
            var right = MachineGeometry.Side; // The next column is on this side of the screen.
            pivot.localRotation = Quaternion.Euler(0, way == Way.Front ? 0 : way == Way.Back ? 180 : way == Way.Right ? -90 * right : 90 * right, 0);
            Place(arrowEdge, pivot, Vector3.zero, Palette.Toy(Palette.Dim(color, .45f), .4f), "Edge");
            Place(arrow, pivot, Vector3.up * .01f, Palette.Toy(Color.white, .5f), "Arrow");
        }

        /// <summary>A sack lying shut in: a lumpy cushion of dark cloth with its corners pinched and small question marks on it.</summary>
        public static Transform Pillow(Transform parent)
        {
            if (pillow == null)
            {
                var points = new P2[48];
                for (var i = 0; i < points.Length; i++)
                {
                    var a = 2 * Mathf.PI * i / points.Length;
                    var square = Mathf.Pow(Mathf.Pow(Mathf.Abs(Mathf.Cos(a)), 5) + Mathf.Pow(Mathf.Abs(Mathf.Sin(a)), 5), -.2f);
                    var r = .435f * square * (1 - .075f * Mathf.Cos(4 * a));
                    points[i] = new P2(r * Mathf.Cos(a), r * Mathf.Sin(a));
                }
                pillow = ToyMesh.Slab(Outline.CounterClockwise(points), .3f, .17f);
            }
            var cloth = Place(pillow, parent, Vector3.zero, Palette.Toy(Cloth, .15f), "Sack").transform;
            foreach (var (x, z, turn, size) in new[] { (-.17f, -.17f, -18f, .42f), (.19f, -.05f, 14f, .5f), (-.12f, .2f, 8f, .46f) }) Print(cloth, new P2(x, z), .29f, turn, size);
            return cloth;
        }

        /// <summary>A sack that can be opened: it stands up full, its neck tied with an orange ribbon and a bow, a "?" on its belly.</summary>
        public static Transform Bag(Transform parent)
        {
            var bag = new GameObject("Bag").transform;
            bag.SetParent(parent, false);
            var cloth = Palette.Toy(Cloth, .2f);
            GameObject Ball(P2 at, float y, Vector3 size, Material material)
            {
                var part = Make(PrimitiveType.Sphere, bag, World(at, y), size, Color.white);
                part.GetComponent<Renderer>().sharedMaterial = material;
                return part;
            }
            Ball(new P2(0, .1f), .3f, new Vector3(.96f, .72f, .8f), cloth);
            Ball(new P2(-.25f, .2f), .2f, new Vector3(.46f, .4f, .5f), cloth);
            Ball(new P2(.25f, .2f), .2f, new Vector3(.46f, .4f, .5f), cloth);
            foreach (var (x, z) in new[] { (-.17f, -.34f), (0f, -.39f), (.17f, -.34f) }) Ball(new P2(x, z), .62f, new Vector3(.24f, .22f, .26f), cloth); // The ruffle over the ribbon.
            if (tie == null) tie = ToyMesh.Torus(.17f, .05f, 0, 360, 24, 8);
            var ribbon = Palette.Toy(Ribbon, .5f);
            Place(tie, bag, World(new P2(0, -.23f), .6f), ribbon, "Ribbon").transform.localScale = new Vector3(1.1f, 1.2f, .62f);
            foreach (var side in new[] { -1, 1 })
                Ball(new P2(side * .13f, -.14f), .68f, new Vector3(.24f, .1f, .15f), ribbon).transform.localRotation = Quaternion.Euler(0, side * -22, 0);
            Ball(new P2(0, -.15f), .7f, Vector3.one * .12f, ribbon);
            Print(bag, new P2(0, .17f), .64f, 0, .95f);
            return bag;
        }

        // A question mark printed flat at a spot, turned and scaled.
        private static void Print(Transform on, P2 at, float y, float turn, float size)
        {
            var print = new GameObject("Print").transform;
            print.SetParent(on, false);
            print.localPosition = World(at, y);
            print.localRotation = Quaternion.Euler(0, turn, 0);
            print.localScale = new Vector3(size, size * .5f, size);
            Question(print, 0);
        }

        /// <summary>"x2" in white strokes, its middle at the parent's own, a letter about .5 high.</summary>
        public static void TimesTwo(Transform parent, float y)
        {
            void Stroke(P2 at, float length, float turn)
            {
                var stroke = Make(PrimitiveType.Capsule, parent, World(at, y), new Vector3(.11f, length / 2, .07f), Color.white);
                stroke.transform.localRotation = Quaternion.Euler(90, turn, 0);
            }
            Stroke(new P2(-.25f, .07f), .42f, 42);
            Stroke(new P2(-.25f, .07f), .42f, -42);
            if (two == null) two = ToyMesh.Torus(.125f, .052f, 180, 215, 20, 8);
            Place(two, parent, World(new P2(.22f, -.1f), y), Palette.Toy(Color.white, .5f), "Two");
            Stroke(new P2(.22f, .1f), .33f, 47);
            Stroke(new P2(.225f, .23f), .36f, 90);
        }
    }
}
