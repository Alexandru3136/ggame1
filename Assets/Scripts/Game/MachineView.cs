using System.Collections.Generic;
using System.Linq;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    /// <summary>
    /// The static machine as a rounded plastic toy (a base under the belt and baskets, the funnel's
    /// floor with a tile under each place of the level's board, dark blocks around its shape and a thick bevelled rim, the belt band around its hub)
    /// and the outlined belt pockets that move with the belt, every one of them open.
    /// </summary>
    public sealed class MachineView : MonoBehaviour
    {
        public const float BeltTop = .28f, FloorTop = .06f;
        private static Mesh tile;
        // The base is nearly as wide as a phone's screen, and runs on under its lower edge.
        private const float BaseWidth = 9.4f, BaseDepth = 8.5f;
        private const float BlockHeight = .3f; // As the crates' tops.
        private Transform tray;
        private readonly List<GateView> gates = new List<GateView>();
        private readonly List<Mesh> blocks = new List<Mesh>();
        private readonly Transform[] pockets = new Transform[Slots];

        private void Awake()
        {
            var t = transform;
            Place(ToyMesh.Slab(Outline.RoundedRect(BaseWidth, BaseDepth, .75f), .5f, .2f), t, World(new P2(0, BeltZ - 1.45f + BaseDepth / 2), -.5f), Palette.Toy(Palette.Machine, .7f), "Base");
            Place(ToyMesh.Slab(FunnelFloor, FloorTop, .02f), t, Vector3.zero, Palette.Toy(Palette.Floor, .3f), "Funnel floor");
            Place(ToyMesh.Slab(FunnelRim, .5f, .12f), t, Vector3.zero, Palette.Toy(Palette.Rim, .8f), "Funnel rim");
            var last = BasketRowZ.Length - 1;
            var lane = ToyMesh.Slab(Outline.RoundedRect(1.44f * Big, BasketRowZ[last] - BasketRowZ[0] + .72f * Big, .34f), .02f, .01f);
            foreach (var x in BasketX) // A groove under each column of baskets.
                Place(lane, t, World(new P2(x, (BasketRowZ[0] + BasketRowZ[last]) / 2), 0), Palette.Toy(Palette.Lane, .35f), "Lane");
            Belt(t);
        }

        /// <summary>Lays a tile under every place of the level's board and fills the rest of the machine's back with blocks, so the walls follow its shape.</summary>
        public void Lay(GameSession session)
        {
            if (tray != null) Destroy(tray.gameObject);
            foreach (var mesh in blocks) Destroy(mesh); // Made for one level only.
            blocks.Clear();
            tray = new GameObject("Tray").transform;
            tray.SetParent(transform, false);
            if (tile == null) tile = ToyMesh.Slab(Outline.RoundedRect(.94f, .94f, .16f), .04f, .015f);
            for (var place = 0; place < session.CrateColumnCount; place++)
                if (session.IsPlace(place))
                    Place(tile, tray, World(MachineDriver.PlacePoint(session, place), FloorTop), Palette.Toy(Palette.Tile, .35f), "Tile").transform.localScale =
                        new Vector3(MachineDriver.PlaceSize(session), 1, MachineDriver.PlaceSize(session));
            gates.Clear();
            for (var g = 0; g + 1 < session.Gates.Count; g += 2) gates.Add(GateView.Make(tray, session, session.Gates[g], session.Gates[g + 1]));
            foreach (var shape in BoardShape.Blocks(session.Across, session.Rows, (column, row) => session.IsPlace(row * session.Across + column) || session.Gates.Contains(row * session.Across + column)))
            {
                var mesh = ToyMesh.Slab(shape, BlockHeight, .05f);
                blocks.Add(mesh);
                Place(mesh, tray, Vector3.zero, Palette.Toy(Palette.Block, .3f), "Block");
            }
        }

        public void Follow(MachineDriver driver)
        {
            for (var i = 0; i < Slots; i++) pockets[i].localPosition = World(driver.SlotPoint(i), BeltTop);
            foreach (var gate in gates) gate.Follow(driver.Funnel);
        }

        // The band between two stadiums, the hub inside it, and a ringed pocket per slot.
        private void Belt(Transform parent)
        {
            var centre = World(new P2(0, BeltZ), 0);
            var band = ToyMesh.Ring(Outline.Stadium(BeltStraight, BeltRadius + BeltHalfWidth), Outline.Stadium(BeltStraight, BeltRadius - BeltHalfWidth), BeltTop - .01f, .05f);
            Place(band, parent, centre, Palette.Toy(Palette.Belt, .65f), "Belt");
            Place(ToyMesh.Slab(Outline.Stadium(BeltStraight, BeltRadius - BeltHalfWidth - .04f), BeltTop + .03f, .05f), parent, centre, Palette.Toy(Palette.Hub, .75f), "Hub");
            var rim = ToyMesh.Torus(.195f * Big, .03f);
            var hole = ToyMesh.Slab(Outline.RoundedRect(.39f * Big, .39f * Big, .195f * Big), .012f, .004f);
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
