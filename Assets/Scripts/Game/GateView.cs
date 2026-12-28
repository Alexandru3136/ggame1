using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    /// <summary>
    /// The gate of a board (<see cref="CrateSpec.Gate"/>), across two places: a green banner with "x2" between two darker
    /// posts, over a green lane. The cats of the crates behind it pass under the banner and come out two for one.
    /// </summary>
    public sealed class GateView : MonoBehaviour
    {
        private static readonly Color Green = Palette.Hex(Look.Rgb("gate", 0x35b24a)), Post = Palette.Hex(Look.Rgb("gatepost", 0x1f7d3a)), Lane = Palette.Hex(Look.Rgb("gatelane", 0x3f7d55));
        private static Mesh banner, post, lane;
        private Transform sign;
        private int splits;

        /// <summary>Stands a gate on two places side by side.</summary>
        public static GateView Make(Transform parent, GameSession session, int place, int other)
        {
            if (banner == null)
            {
                banner = ToyMesh.Slab(Outline.RoundedRect(1.62f, .62f, .14f), .1f, .04f);
                post = ToyMesh.Slab(Outline.RoundedRect(.24f, .74f, .1f), 1, .05f);
                lane = ToyMesh.Slab(Outline.RoundedRect(1.94f, .94f, .16f), .045f, .015f);
            }
            P2 a = MachineDriver.PlacePoint(session, place), b = MachineDriver.PlacePoint(session, other);
            var gate = new GameObject("Gate").AddComponent<GateView>();
            var t = gate.transform;
            t.SetParent(parent, false);
            t.localPosition = World(new P2((a.X + b.X) / 2, a.Z), MachineView.FloorTop);
            t.localScale = Vector3.one * MachineDriver.PlaceSize(session);
            Place(lane, t, Vector3.zero, Palette.Toy(Lane, .3f), "Lane");
            var high = Look.Number("gatehigh", 1.0f);
            foreach (var side in new[] { -1, 1 })
                Place(post, t, World(new P2(side * .88f, Look.Number("gatepostz", .15f)), 0), Palette.Toy(Post, .6f), "Post").transform.localScale = new Vector3(1, high + .06f, 1);
            gate.sign = new GameObject("Sign").transform;
            gate.sign.SetParent(t, false);
            gate.sign.localPosition = World(new P2(0, Look.Number("gatez", .3f)), high);
            Place(banner, gate.sign, Vector3.zero, Palette.Toy(Green, .7f), "Banner");
            CrateMark.TimesTwo(gate.sign, .12f);
            return gate;
        }

        /// <summary>The sign bounces as balls split under it; call every frame.</summary>
        public void Follow(FunnelSim funnel)
        {
            if (funnel.Splits != splits && !Motion.Calm) Motion.PopIn(sign, .9f);
            splits = funnel.Splits;
        }
    }
}
