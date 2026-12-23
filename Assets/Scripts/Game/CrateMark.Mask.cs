using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    public static partial class CrateMark
    {
        /// <summary>
        /// The mask on a crate of masked cats (<see cref="Core.CrateSpec.Masked"/>), across the middle of its cats: two dark
        /// lenses with white eye holes, and a gold bead at each outer tip.
        /// </summary>
        public static void Mask(Transform crate, float top)
        {
            Make(PrimitiveType.Cube, crate, World(new P2(0, BadgeZ), top), new Vector3(.24f, .05f, .14f), Dark);
            foreach (var side in new[] { -1, 1 })
            {
                var lens = Make(PrimitiveType.Sphere, crate, World(new P2(side * .19f, BadgeZ), top), new Vector3(.42f, .07f, .3f), Dark);
                lens.transform.localRotation = Quaternion.Euler(0, -side * 14, 0);
                Make(PrimitiveType.Sphere, crate, World(new P2(side * .18f, BadgeZ), top + .03f), new Vector3(.17f, .05f, .12f), Color.white);
                Make(PrimitiveType.Sphere, crate, World(new P2(side * .39f, BadgeZ - .07f), top + .02f), new Vector3(.09f, .07f, .09f), new Color(1f, .8f, .25f));
            }
        }
    }
}
