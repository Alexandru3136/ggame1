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
            var centre = new P2(halfWidth - .19f, -.25f);
            var y = top + Tube * .6f;
            Make(PrimitiveType.Sphere, crate, World(centre, y), new Vector3(.27f, .05f, .27f), left > 0 ? Color.white : new Color(1f, .6f, .2f));
            const float radius = .1f;
            for (var i = 0; i < left; i++)
            {
                var angle = (90 - i * 360f / Mathf.Max(left, 6)) * Mathf.Deg2Rad;
                Make(PrimitiveType.Sphere, crate, World(new P2(centre.X + radius * Mathf.Cos(angle), centre.Z - radius * Mathf.Sin(angle)), y + .02f),
                    Vector3.one * .045f, new Color(.2f, .18f, .3f));
            }
            var hand = Make(PrimitiveType.Capsule, crate, World(new P2(centre.X, centre.Z - .035f), y + .03f), new Vector3(.025f, .04f, .025f), new Color(.2f, .18f, .3f));
            hand.transform.localRotation = Quaternion.Euler(90, 0, 0);
        }
    }
}
