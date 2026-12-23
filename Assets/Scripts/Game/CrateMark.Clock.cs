using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    public static partial class CrateMark
    {
        /// <summary>
        /// The clock on a clock crate (<see cref="Core.CrateSpec.Clock"/>): a white dial in its top right corner with one dark
        /// tick for each crate still to open elsewhere and a hand; orange once it ran down and waits for room in the funnel.
        /// </summary>
        public static void Clock(Transform crate, float top, float halfWidth, int left)
        {
            var centre = new P2(halfWidth - BadgeIn, BadgeZ);
            var y = top + .01f;
            Make(PrimitiveType.Sphere, crate, World(centre, top - .01f), new Vector3(BadgeSize + .05f, .05f, BadgeSize + .05f), Dark);
            Make(PrimitiveType.Sphere, crate, World(centre, y), new Vector3(BadgeSize, .05f, BadgeSize), left > 0 ? Color.white : new Color(1f, .6f, .2f));
            const float radius = .12f;
            for (var i = 0; i < left; i++)
            {
                var angle = (90 - i * 360f / Mathf.Max(left, 6)) * Mathf.Deg2Rad;
                Make(PrimitiveType.Sphere, crate, World(new P2(centre.X + radius * Mathf.Cos(angle), centre.Z - radius * Mathf.Sin(angle)), y + .02f),
                    Vector3.one * .06f, Dark);
            }
            var hand = Make(PrimitiveType.Capsule, crate, World(new P2(centre.X, centre.Z - .03f), y + .03f), new Vector3(.035f, .04f, .035f), Dark);
            hand.transform.localRotation = Quaternion.Euler(90, 0, 0);
        }
    }
}
