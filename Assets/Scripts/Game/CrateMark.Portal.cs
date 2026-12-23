using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    public static partial class CrateMark
    {
        /// <summary>
        /// The portal on a portal crate (<see cref="Core.CrateSpec.Portal"/>): a violet ring on a dark badge in a
        /// corner, and beside it, on a dark bar, one
        /// white chevron for each column to the crate it opens (up to three), pointing that way.
        /// </summary>
        public static void Portal(Transform crate, float top, float halfWidth, int offset)
        {
            var way = offset < 0 ? -1 : 1;
            var centre = new P2(-way * (halfWidth - BadgeIn), BadgeZ);
            var y = top + .03f;
            const float radius = .1f, step = .13f;
            var steps = Mathf.Min(Mathf.Abs(offset), 3);
            Make(PrimitiveType.Sphere, crate, World(centre, top), new Vector3(BadgeSize, .05f, BadgeSize), Dark);
            Make(PrimitiveType.Cube, crate, World(new P2(centre.X + way * (.14f + steps * step / 2), centre.Z), top - .01f), new Vector3(.06f + steps * step, .03f, .2f), Dark);
            for (var i = 0; i < 8; i++)
            {
                var angle = i * 45 * Mathf.Deg2Rad;
                Make(PrimitiveType.Sphere, crate, World(new P2(centre.X + radius * Mathf.Cos(angle), centre.Z + radius * Mathf.Sin(angle)), y),
                    new Vector3(.07f, .04f, .07f), new Color(.78f, .55f, 1f));
            }
            for (var n = 0; n < steps; n++)
            {
                var x = centre.X + way * (.22f + n * step);
                foreach (var tilt in new[] { 1, -1 })
                {
                    var arm = Make(PrimitiveType.Capsule, crate, World(new P2(x, centre.Z + tilt * .035f), y), new Vector3(.045f, .055f, .045f), Color.white);
                    arm.transform.localRotation = Quaternion.Euler(90, way * tilt * 45, 0);
                }
            }
        }
    }
}
