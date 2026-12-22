using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    public static partial class CrateMark
    {
        /// <summary>
        /// The portal on a portal crate (<see cref="Core.CrateSpec.Portal"/>): a violet ring in a corner, and beside it one
        /// white chevron for each column to the crate it opens (up to three), pointing that way.
        /// </summary>
        public static void Portal(Transform crate, float top, float halfWidth, int offset)
        {
            var way = offset < 0 ? -1 : 1;
            var centre = new P2(-way * (halfWidth - .17f), -.27f);
            var y = top + Tube * .6f + .02f;
            const float radius = .09f;
            for (var i = 0; i < 8; i++)
            {
                var angle = i * 45 * Mathf.Deg2Rad;
                Make(PrimitiveType.Sphere, crate, World(new P2(centre.X + radius * Mathf.Cos(angle), centre.Z + radius * Mathf.Sin(angle)), y),
                    new Vector3(.055f, .04f, .055f), new Color(.55f, .3f, .9f));
            }
            for (var n = 0; n < Mathf.Min(Mathf.Abs(offset), 3); n++)
            {
                var x = centre.X + way * (.17f + n * .09f);
                foreach (var tilt in new[] { 1, -1 })
                {
                    var arm = Make(PrimitiveType.Capsule, crate, World(new P2(x, centre.Z + tilt * .025f), y), new Vector3(.03f, .035f, .03f), Color.white);
                    arm.transform.localRotation = Quaternion.Euler(90, way * tilt * 45, 0);
                }
            }
        }
    }
}
