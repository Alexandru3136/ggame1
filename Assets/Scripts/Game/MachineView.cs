using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    /// <summary>
    /// The static machine as a rounded plastic toy (a base under the belt and baskets, the funnel's
    /// floor with a 5 x 3 tray of crate tiles and a thick bevelled rim, the belt band around its hub)
    /// and the outlined belt pockets that move with the belt, a padlocked lid on every locked one.
    /// </summary>
    public sealed class MachineView : MonoBehaviour
    {
        public const float BeltTop = .28f, FloorTop = .06f;
        private const float BeltHalfWidth = .38f;
        private readonly Transform[] pockets = new Transform[Slots];
        private readonly GameObject[] lids = new GameObject[Slots];

        private void Awake()
        {
            var t = transform;
            Place(ToyMesh.Slab(Outline.RoundedRect(8f, 6.4f, .75f), .5f, .2f), t, World(new P2(0, .75f), -.5f), Palette.Toy(Palette.Machine, .7f), "Base");
            Place(ToyMesh.Slab(FunnelFloor, FloorTop, .02f), t, Vector3.zero, Palette.Toy(Palette.Floor, .3f), "Funnel floor");
            Place(ToyMesh.Slab(FunnelRim, .5f, .12f), t, Vector3.zero, Palette.Toy(Palette.Rim, .8f), "Funnel rim");
            Tray(t);
            var lane = ToyMesh.Slab(Outline.RoundedRect(1.44f, BasketRowZ[4] - BasketRowZ[0] + .72f, .34f), .02f, .01f);
            foreach (var x in BasketX) // A groove under each column of baskets.
                Place(lane, t, World(new P2(x, (BasketRowZ[0] + BasketRowZ[4]) / 2), 0), Palette.Toy(Palette.Lane, .35f), "Lane");
            Belt(t);
        }

        public void Follow(MachineDriver driver)
        {
            for (var i = 0; i < Slots; i++)
            {
                pockets[i].localPosition = World(driver.SlotPoint(i), BeltTop);
                var locked = !driver.Session.IsOpen(i);
                if (lids[i].activeSelf != locked) lids[i].SetActive(locked);
            }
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
            Place(band, parent, centre, Palette.Toy(Palette.Belt, .65f), "Belt");
            Place(ToyMesh.Slab(Outline.Stadium(BeltStraight, BeltRadius - BeltHalfWidth - .04f), BeltTop + .03f, .05f), parent, centre, Palette.Toy(Palette.Hub, .75f), "Hub");
            var rim = ToyMesh.Torus(.24f, .035f);
            var hole = ToyMesh.Slab(Outline.RoundedRect(.48f, .48f, .24f), .012f, .004f);
            Material rimMaterial = Palette.Toy(Palette.PocketRim, .7f), holeMaterial = Palette.Toy(Palette.Pocket, .1f);
            for (var i = 0; i < Slots; i++)
            {
                pockets[i] = new GameObject("Pocket").transform;
                pockets[i].SetParent(parent, false);
                Place(rim, pockets[i], Vector3.zero, rimMaterial, "Rim");
                Place(hole, pockets[i], Vector3.down * .01f, holeMaterial, "Hole");
                lids[i] = Lid(pockets[i]);
            }
        }

        // A lavender lid over the hole with a gold padlock on it, its shackle away from the player.
        private static Mesh lid, lockBody, shackle;

        private static GameObject Lid(Transform pocket)
        {
            if (lid == null)
            {
                lid = ToyMesh.Slab(Outline.RoundedRect(.44f, .44f, .22f), .07f, .03f);
                lockBody = ToyMesh.Slab(Outline.RoundedRect(.2f, .15f, .04f), .05f, .015f);
                shackle = ToyMesh.Torus(.06f, .022f, 180, 180, 16, 8);
            }
            var root = new GameObject("Lid");
            root.transform.SetParent(pocket, false);
            Place(lid, root.transform, Vector3.down * .02f, Palette.Toy(Palette.Lid, .6f), "Cap");
            var gold = Palette.Toy(Palette.Lock, .7f);
            Place(lockBody, root.transform, World(new P2(0, .04f), .05f), gold, "Lock");
            Place(shackle, root.transform, World(new P2(0, -.035f), .08f), gold, "Shackle");
            root.SetActive(false);
            return root;
        }
    }
}
