using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    /// <summary>Raised marks printed on top of a crate.</summary>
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

        private static void Dot(Transform crate, P2 at, float y, float radius) =>
            Make(PrimitiveType.Sphere, crate, World(at, y), Vector3.one * 2 * radius, Color.white);
    }
}
