using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    /// <summary>Raised marks printed on top of a crate: a "?" and a padlock, and the rope of a tied crate.</summary>
    public static class CrateMark
    {
        private const float Radius = .13f, Tube = .05f, CentreZ = -.1f;
        private static Mesh hook;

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

        /// <summary>
        /// A gold padlock on a padlocked crate, with a white dot under it for each crate still to open
        /// elsewhere: a body, a shackle of three capsules over it and a dark keyhole.
        /// </summary>
        public static void Padlock(Transform crate, float top, int left)
        {
            var gold = new Color(1f, .8f, .28f);
            var y = top + .03f;
            Make(PrimitiveType.Cube, crate, World(new P2(0, -.02f), y), new Vector3(.34f, .06f, .26f), gold);
            Make(PrimitiveType.Sphere, crate, World(new P2(0, -.02f), y + .03f), new Vector3(.07f, .02f, .07f), new Color(.25f, .2f, .15f));
            foreach (var x in new[] { -.11f, .11f })
            {
                var leg = Make(PrimitiveType.Capsule, crate, World(new P2(x, -.2f), y), new Vector3(Tube, .06f, Tube), gold);
                leg.transform.localRotation = Quaternion.Euler(90, 0, 0);
            }
            var bar = Make(PrimitiveType.Capsule, crate, World(new P2(0, -.26f), y), new Vector3(Tube, .13f, Tube), gold);
            bar.transform.localRotation = Quaternion.Euler(0, 0, 90);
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
            float from = halfWidth - .12f, to = pitch - halfWidth + .12f;
            foreach (var z in new[] { -.25f, .25f })
            {
                var band = Make(PrimitiveType.Capsule, crate, World(new P2((from + to) / 2, z), top), new Vector3(.07f, (to - from) / 2, .07f), rope);
                band.transform.localRotation = Quaternion.Euler(0, 0, 90);
                Make(PrimitiveType.Sphere, crate, World(new P2(pitch / 2, z), top + .02f), Vector3.one * .13f, Palette.Dim(rope, .15f));
            }
        }

        private static void Dot(Transform crate, P2 at, float y, float radius) =>
            Make(PrimitiveType.Sphere, crate, World(at, y), Vector3.one * 2 * radius, Color.white);
    }
}
