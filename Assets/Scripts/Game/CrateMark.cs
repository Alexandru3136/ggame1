using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    /// <summary>Raised marks printed on top of a crate: a "?", a padlock, ice, a fuse, a chameleon's next color, a key, a twin's sign and a turn sign, and the rope of a tied crate.</summary>
    public static partial class CrateMark
    {
        private const float Radius = .13f, Tube = .05f, CentreZ = -.1f;
        // A badge lies on the cat of a crate's top corner, which would hide it on the crate itself. The camera looks from the
        // funnel's side, so at that height it shows further up the screen than it is: hence nearer the crate's middle.
        private const float BadgeIn = .22f, BadgeZ = -.12f, BadgeSize = .34f;
        private static readonly Color Dark = new Color(.2f, .18f, .3f);
        private static Mesh hook;
        private static readonly System.Collections.Generic.Dictionary<float, Mesh> Ices = new System.Collections.Generic.Dictionary<float, Mesh>(); // By depth.

        /// <summary>
        /// A white "?" on a hidden crate: the hook is three quarters of a torus, then a short stem
        /// and a dot. Laid out on the machine's floor plane, so it reads upright from the camera.
        /// </summary>
        public static void Question(Transform crate, float top)
        {
            if (hook == null) hook = ToyMesh.Torus(Radius, Tube, 180, 270, 24, 8);
            var y = top + Tube * .6f;
            var white = Palette.Toy(Color.white, .6f);
            Place(hook, crate, World(new P2(0, CentreZ), y), white, "Question hook");
            Dot(crate, new P2(-Radius, CentreZ), y, Tube);
            var stemTop = CentreZ + Radius;
            var stem = Make(PrimitiveType.Capsule, crate, World(new P2(0, stemTop + .05f), y), new Vector3(2 * Tube, .1f, 2 * Tube), Color.white);
            stem.transform.localRotation = Quaternion.Euler(90, 0, 0);
            Dot(crate, new P2(0, stemTop + .22f), y, Tube * 1.35f);
        }

        /// <summary>The pile under a crate: a dark bar over its near edge with a white dot for each crate still to come up there.</summary>
        public static void Pile(Transform crate, float top, float halfDepth, int count)
        {
            const float gap = .15f;
            var bar = ToyMesh.Slab(Outline.RoundedRect(count * gap + .1f, .19f, .09f), .06f, .025f);
            Place(bar, crate, World(new P2(0, halfDepth - .02f), top), Palette.Toy(Dark, .5f), "Pile");
            for (var i = 0; i < count; i++) Dot(crate, new P2((i - (count - 1) / 2f) * gap, halfDepth - .02f), top + .06f, .055f);
        }

        /// <summary>
        /// A gold padlock on a padlocked crate, with a white dot under it for each crate still to open
        /// elsewhere: a body, a shackle of three capsules over it and a dark keyhole.
        /// </summary>
        public static void Padlock(Transform crate, float top, int left)
        {
            LockMark.Padlock(crate, new P2(0, -.02f), top, .95f);
            const float gap = .12f;
            for (var i = 0; i < left; i++) Dot(crate, new P2((i - (left - 1) / 2f) * gap, .26f), top + Tube * .6f, Tube * .9f);
        }

        /// <summary>
        /// The rope from a tied crate across the gap to the crate on its right: two bands along the top
        /// edges, each with a knot in the gap, so it reads from the camera above.
        /// </summary>
        public static void Rope(Transform crate, float top, float halfWidth, float pitch)
        {
            var rope = new Color(.82f, .6f, .36f);
            float from = halfWidth - .2f, to = pitch - halfWidth + .2f;
            foreach (var z in new[] { -.25f, .25f })
            {
                var band = Make(PrimitiveType.Capsule, crate, World(new P2((from + to) / 2, z), top), new Vector3(.1f, (to - from) / 2, .1f), rope);
                band.transform.localRotation = Quaternion.Euler(0, 0, 90);
                Make(PrimitiveType.Sphere, crate, World(new P2(pitch / 2, z), top + .02f), Vector3.one * .19f, Palette.Dim(rope, .15f));
            }
        }

        /// <summary>
        /// The glass over a glass crate (<see cref="CrateSpec.Glass"/>): a pale frame around the top with two white glints
        /// across it, the cats still showing through.
        /// </summary>
        public static void Glass(Transform crate, float top, float width, float depth)
        {
            var frame = new Color(.82f, .94f, 1f);
            var (w, d) = (width * .86f, depth * .84f);
            foreach (var (x, z, sx, sz) in new[] { (0f, d / 2, w, .05f), (0f, -d / 2, w, .05f), (w / 2, 0f, .05f, d), (-w / 2, 0f, .05f, d) })
                Make(PrimitiveType.Cube, crate, World(new P2(x, z), top), new Vector3(sx, .05f, sz), frame);
            foreach (var (x, z, length) in new[] { (-.12f, .05f, .3f), (.12f, -.08f, .18f) })
            {
                var glint = Make(PrimitiveType.Capsule, crate, World(new P2(x, z), top + .03f), new Vector3(.04f, length, .02f), Color.white);
                glint.transform.localRotation = Quaternion.Euler(90, 40, 0);
            }
        }

        /// <summary>
        /// A clear block of ice over a frozen crate, with a few white glints on it: its cats, or its lid, show through.
        /// </summary>
        public static void Ice(Transform crate, P2 at, float top, float width, float depth)
        {
            const float thick = .12f;
            if (!Ices.TryGetValue(depth, out var ice)) Ices[depth] = ice = ToyMesh.Slab(Outline.RoundedRect(width * .94f, depth * .93f, .18f), thick, .05f);
            var block = Place(ice, crate, World(at, top), Palette.Clear(Palette.Hex(Look.Rgb("ice", 0x86bedd)), Look.Number("iceclear", .55f)), "Ice");
            block.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            foreach (var (x, z, length, angle) in new[] { (-.28f, -.14f, .16f, 35f), (-.14f, -.12f, .09f, 35f), (.3f, .16f, .09f, 35f) })
            {
                var glint = Make(PrimitiveType.Capsule, block.transform, World(new P2(x, z * depth), thick), new Vector3(.045f, length, .02f), Color.white);
                glint.transform.localRotation = Quaternion.Euler(90, angle, 0);
            }
        }

        /// <summary>
        /// A lit fuse down the right edge of a fuse crate, past its cats: a dark dot in a cream ring for each step left,
        /// from the bottom up, and a yellow spark on the top one, so it reads shorter with every crate opened elsewhere.
        /// </summary>
        public static void Fuse(Transform crate, float top, int left, float halfWidth)
        {
            const float gap = .155f, bottom = .34f; // +z is down on the screen.
            var x = halfWidth - .09f; // Over the outer edge of the cats' last column: the crates stand too close for more.
            var y = top + Tube * .6f;
            for (var i = 0; i < left; i++)
            {
                var at = World(new P2(x, bottom - i * gap), y);
                Make(PrimitiveType.Sphere, crate, at, new Vector3(.14f, .04f, .14f), new Color(1f, .94f, .8f));
                Make(PrimitiveType.Sphere, crate, at + Vector3.up * .02f, Vector3.one * .1f, new Color(.32f, .22f, .16f));
            }
            var spark = World(new P2(x, bottom - (left - 1) * gap), y + .05f);
            Make(PrimitiveType.Sphere, crate, spark, Vector3.one * .17f, new Color(1f, .55f, .15f));
            Make(PrimitiveType.Sphere, crate, spark + Vector3.up * .04f, Vector3.one * .1f, new Color(1f, .93f, .4f));
        }

        /// <summary>
        /// The color a chameleon crate takes next, as a colored bead in a white ring, on a badge at its top right
        /// corner.
        /// </summary>
        public static void Chameleon(Transform crate, float top, Color next, float halfWidth)
        {
            var at = World(new P2(halfWidth - BadgeIn, BadgeZ), top);
            Make(PrimitiveType.Sphere, crate, at, new Vector3(.3f, .06f, .3f), Color.white);
            Make(PrimitiveType.Sphere, crate, at + Vector3.up * .02f, new Vector3(.22f, .07f, .22f), next);
        }

        /// <summary>
        /// A gold key down the right edge of a key crate, beside its cats: a ring with a dark hole at the top, a shaft
        /// down from it and two teeth at its foot, turned in towards the cats.
        /// </summary>
        public static void Key(Transform crate, float top, float halfWidth)
        {
            LockMark.Key(crate, new P2(halfWidth - BadgeIn + .05f, BadgeZ + .06f), top, 1.05f);
        }

        /// <summary>
        /// The sign of a twin crate's pair at its top right corner, as on its twin: a white diamond with a dark dot for each
        /// step of the pair's number (one for the first pair, two for the second), so the two of a pair read alike.
        /// </summary>
        public static void Twin(Transform crate, float top, float halfWidth, int pair)
        {
            var at = World(new P2(halfWidth - BadgeIn, BadgeZ), top);
            Make(PrimitiveType.Cube, crate, at + Vector3.down * .01f, new Vector3(.31f, .05f, .31f), Dark).transform.localRotation = Quaternion.Euler(0, 45, 0); // Seen on white too.
            Make(PrimitiveType.Cube, crate, at, new Vector3(.25f, .05f, .25f), Color.white).transform.localRotation = Quaternion.Euler(0, 45, 0);
            const float gap = .085f;
            for (var i = 0; i < pair; i++)
                Make(PrimitiveType.Sphere, crate, at + new Vector3((i - (pair - 1) / 2f) * gap, .03f, 0), new Vector3(.075f, .03f, .075f), Dark);
        }

        /// <summary>
        /// The turn sign of a crate that turns the belt round, on a dark badge at its top right corner: a white ring of
        /// beads, open at one end, with an orange head showing the way round.
        /// </summary>
        public static void Turn(Transform crate, float top, float halfWidth)
        {
            var centre = new P2(halfWidth - BadgeIn, BadgeZ);
            var y = top + .03f;
            const float radius = .1f;
            Make(PrimitiveType.Sphere, crate, World(centre, top), new Vector3(BadgeSize, .05f, BadgeSize), Dark);
            for (var i = 0; i < 7; i++)
            {
                var angle = (30 + i * 45) * Mathf.Deg2Rad;
                Make(PrimitiveType.Sphere, crate, World(new P2(centre.X + radius * Mathf.Cos(angle), centre.Z + radius * Mathf.Sin(angle)), y),
                    new Vector3(.06f, .04f, .06f), Color.white);
            }
            Make(PrimitiveType.Sphere, crate, World(new P2(centre.X + radius, centre.Z - .015f), y + .01f), new Vector3(.1f, .05f, .1f), new Color(1f, .6f, .2f));
        }

        private static void Dot(Transform crate, P2 at, float y, float radius) =>
            Make(PrimitiveType.Sphere, crate, World(at, y), Vector3.one * 2 * radius, Color.white);
    }
}
