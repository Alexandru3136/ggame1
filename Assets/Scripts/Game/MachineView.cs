using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    /// <summary>
    /// The static machine as a rounded plastic toy (a base under the belt and baskets, the funnel's
    /// floor with a tile under each place of the level's board and a thick bevelled rim, the belt band around its hub)
    /// and the outlined belt pockets that move with the belt, every one of them open.
    /// </summary>
    public sealed class MachineView : MonoBehaviour
    {
        public const float BeltTop = .28f, FloorTop = .06f;
        private static Mesh tile;
        private const float BeltHalfWidth = .31f;
        private Transform tray;
        private readonly Transform[] pockets = new Transform[Slots];

        private void Awake()
        {
            var t = transform;
            Place(ToyMesh.Slab(Outline.RoundedRect(8f, 6.4f, .75f), .5f, .2f), t, World(new P2(0, .75f), -.5f), Palette.Toy(Palette.Machine, .7f), "Base");
            Place(ToyMesh.Slab(FunnelFloor, FloorTop, .02f), t, Vector3.zero, Palette.Toy(Palette.Floor, .3f), "Funnel floor");
            Place(ToyMesh.Slab(FunnelRim, .5f, .12f), t, Vector3.zero, Palette.Toy(Palette.Rim, .8f), "Funnel rim");
            var lane = ToyMesh.Slab(Outline.RoundedRect(1.44f, BasketRowZ[4] - BasketRowZ[0] + .72f, .34f), .02f, .01f);
            foreach (var x in BasketX) // A groove under each column of baskets.
                Place(lane, t, World(new P2(x, (BasketRowZ[0] + BasketRowZ[4]) / 2), 0), Palette.Toy(Palette.Lane, .35f), "Lane");
            Belt(t);
        }

        /// <summary>Lays a tile under every place of the level's board, so its shape shows when the crates are gone.</summary>
        public void Lay(GameSession session)
        {
            if (tray != null) Destroy(tray.gameObject);
            tray = new GameObject("Tray").transform;
            tray.SetParent(transform, false);
            if (tile == null) tile = ToyMesh.Slab(Outline.RoundedRect(CratePitch - .06f, CratePitch - .06f, .16f), .04f, .015f);
            for (var place = 0; place < session.CrateColumnCount; place++)
                if (session.IsPlace(place)) Place(tile, tray, World(MachineDriver.PlacePoint(session, place), FloorTop), Palette.Toy(Palette.Tile, .35f), "Tile");
        }

        public void Follow(MachineDriver driver)
        {
            for (var i = 0; i < Slots; i++) pockets[i].localPosition = World(driver.SlotPoint(i), BeltTop);
        }

        // The band between two stadiums, the hub inside it, and a ringed pocket per slot.
        private void Belt(Transform parent)
        {
            var centre = World(new P2(0, BeltZ), 0);
            var band = ToyMesh.Ring(Outline.Stadium(BeltStraight, BeltRadius + BeltHalfWidth), Outline.Stadium(BeltStraight, BeltRadius - BeltHalfWidth), BeltTop - .01f, .05f);
            Place(band, parent, centre, Palette.Toy(Palette.Belt, .65f), "Belt");
            Place(ToyMesh.Slab(Outline.Stadium(BeltStraight, BeltRadius - BeltHalfWidth - .04f), BeltTop + .03f, .05f), parent, centre, Palette.Toy(Palette.Hub, .75f), "Hub");
            var rim = ToyMesh.Torus(.195f, .03f);
            var hole = ToyMesh.Slab(Outline.RoundedRect(.39f, .39f, .195f), .012f, .004f);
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
