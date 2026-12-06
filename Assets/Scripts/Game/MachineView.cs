using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    /// <summary>The static machine (base, funnel walls, belt) and the belt pockets that move with the belt.</summary>
    public sealed class MachineView : MonoBehaviour
    {
        public const float BeltTop = .28f;
        private readonly Transform[] pockets = new Transform[Slots];

        private void Awake()
        {
            var t = transform;
            Make(PrimitiveType.Cube, t, new Vector3(0, -.15f, 3f), new Vector3(8f, .3f, 13f), Palette.Machine);
            Make(PrimitiveType.Cube, t, World(new P2(0, -6.4f), .02f), new Vector3(6.8f, .04f, 5.2f), Palette.Floor);
            foreach (var w in Walls) Wall(t, new P2(w[0], w[1]), new P2(w[2], w[3]));
            var beltWidth = 2 * (BeltRadius + .38f);
            Make(PrimitiveType.Cube, t, World(new P2(0, BeltZ), .12f), new Vector3(BeltStraight, .24f, beltWidth), Palette.Belt);
            foreach (var side in new[] { -1, 1 })
                Make(PrimitiveType.Cylinder, t, World(new P2(side * BeltStraight / 2, BeltZ), .12f), new Vector3(beltWidth, .12f, beltWidth), Palette.Belt);
            for (var i = 0; i < Slots; i++)
                pockets[i] = Make(PrimitiveType.Cylinder, t, Vector3.zero, new Vector3(.48f, .01f, .48f), Palette.Pocket).transform;
        }

        public void Follow(MachineDriver driver)
        {
            for (var i = 0; i < Slots; i++) pockets[i].localPosition = World(driver.SlotPoint(i), BeltTop);
        }

        private static void Wall(Transform parent, P2 a, P2 b)
        {
            Vector3 from = World(a, .2f), to = World(b, .2f), d = to - from;
            var wall = Make(PrimitiveType.Cube, parent, (from + to) / 2, new Vector3(.12f, .4f, d.magnitude + .12f), Palette.Dim(Palette.Machine, .3f));
            wall.transform.localRotation = Quaternion.Euler(0, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0);
        }
    }
}
