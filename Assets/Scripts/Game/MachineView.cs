using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    /// <summary>
    /// The static machine as a rounded plastic toy (a base under the belt and baskets, the funnel's
    /// floor with a 5 x 3 tray of crate tiles and a thick bevelled rim, the belt band around its hub)
    /// and the outlined belt pockets that move with the belt.
    /// </summary>
    public sealed class MachineView : MonoBehaviour
    {
        public const float BeltTop = .28f, FloorTop = .06f;
        private const float BeltHalfWidth = .38f;
        private readonly Transform[] pockets = new Transform[Slots];

        private void Awake()
        {
            var t = transform;
            Place(ToyMesh.Slab(Outline.RoundedRect(8f, 6.4f, .6f), .3f, .1f), t, World(new P2(0, .75f), -.3f), Palette.Toy(Palette.Machine, .5f), "Base");
            Place(ToyMesh.Slab(FunnelFloor, FloorTop, .02f), t, Vector3.zero, Palette.Toy(Palette.Floor, .3f), "Funnel floor");
            Place(ToyMesh.Slab(FunnelRim, .42f, .07f), t, Vector3.zero, Palette.Toy(Palette.Rim, .6f), "Funnel rim");
            Tray(t);
            Belt(t);
        }

        public void Follow(MachineDriver driver)
        {
            for (var i = 0; i < Slots; i++) pockets[i].localPosition = World(driver.SlotPoint(i), BeltTop);
        }

        // One rounded tile under every crate place, 5 columns by 3 rows.
        private static void Tray(Transform parent)
        {
            var tile = ToyMesh.Slab(Outline.RoundedRect(1.2f, 1.02f, .14f), .05f, .02f);
            var material = Palette.Toy(Palette.Tile, .35f);
            for (var column = 0; column < 5; column++)
                for (var row = 0; row < CrateRowZ.Length; row++)
                    Place(tile, parent, World(CratePoint(column, row, CrateRowZ.Length), FloorTop), material, "Tile");
        }

        // The band between two stadiums, the hub inside it, and a ringed pocket per slot.
        private void Belt(Transform parent)
        {
            var centre = World(new P2(0, BeltZ), 0);
            var band = ToyMesh.Ring(Outline.Stadium(BeltStraight, BeltRadius + BeltHalfWidth), Outline.Stadium(BeltStraight, BeltRadius - BeltHalfWidth), BeltTop - .01f, .05f);
            Place(band, parent, centre, Palette.Toy(Palette.Belt, .4f), "Belt");
            Place(ToyMesh.Slab(Outline.Stadium(BeltStraight, BeltRadius - BeltHalfWidth - .04f), BeltTop + .03f, .05f), parent, centre, Palette.Toy(Palette.Rim, .6f), "Hub");
            var rim = ToyMesh.Torus(.24f, .035f);
            var hole = ToyMesh.Slab(Outline.RoundedRect(.48f, .48f, .24f), .012f, .004f);
            Material rimMaterial = Palette.Toy(Palette.PocketRim, .7f), holeMaterial = Palette.Toy(Palette.Pocket, .1f);
            for (var i = 0; i < Slots; i++)
            {
                pockets[i] = new GameObject("Pocket").transform;
                pockets[i].SetParent(parent, false);
                Place(rim, pockets[i], Vector3.zero, rimMaterial, "Rim");
                Place(hole, pockets[i], Vector3.down * .01f, holeMaterial, "Hole");
            }
        }
    }
}
