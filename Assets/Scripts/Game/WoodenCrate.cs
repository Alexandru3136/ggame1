using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    /// <summary>
    /// A wooden crate over four places (<see cref="CrateSpec.Box"/>): boards in a frame with two planks nailed across. Each
    /// crate opened beside it throws a plank off; the third hit throws the boards apart and leaves the four crates.
    /// </summary>
    public sealed class WoodenCrate : MonoBehaviour
    {
        private const float Side = 1.94f, Height = .34f, HitDelay = .12f; // Two places of size 1.
        /// <summary>How long after the last hit its boards are off the crates under it.</summary>
        public const float OpenDelay = HitDelay + .04f;
        private const int Boards = 5;
        private static readonly Color Wood = Palette.Hex(Look.Rgb("wood", 0xb9742f)), Light = Palette.Hex(Look.Rgb("woodlight", 0xd9964a)), Nail = Palette.Hex(0x6b3d18);
        private static Mesh inside, board, rail, plank;
        private GameObject body;
        private readonly List<Transform> planks = new List<Transform>(), parts = new List<Transform>();
        /// <summary>The hits it still takes.</summary>
        public int Left { get; private set; }

        /// <summary>Lays the wood over a wooden crate's places, as it is now.</summary>
        public static WoodenCrate Cover(Transform parent, GameSession session, int number)
        {
            Meshes();
            var places = session.BoxPlaces(number);
            P2 a = MachineDriver.PlacePoint(session, places[0]), b = MachineDriver.PlacePoint(session, places[3]);
            var crate = new GameObject("Wooden crate").AddComponent<WoodenCrate>();
            crate.transform.SetParent(parent, false);
            crate.transform.localPosition = World(new P2((a.X + b.X) / 2, (a.Z + b.Z) / 2), MachineView.FloorTop);
            crate.transform.localScale = Vector3.one * MachineDriver.PlaceSize(session);
            crate.Build(places[0]);
            crate.Show(session.BoxLeft(number), false);
            return crate;
        }

        /// <summary>Shows how many hits it still takes: thrown planks fly when <paramref name="moving"/>. At 0 it flies apart and is gone.</summary>
        public void Show(int hits, bool moving)
        {
            Left = hits;
            while (planks.Count > Mathf.Max(0, Left - 1))
            {
                var off = planks[planks.Count - 1];
                planks.RemoveAt(planks.Count - 1);
                if (moving) Fling.Off(off, new Vector3(Random.Range(-1.6f, 1.6f), 4.2f, -2.2f), HitDelay);
                else Destroy(off.gameObject);
            }
            if (moving && Left > 0) Rock();
            if (Left > 0) return;
            foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
            Destroy(body, HitDelay); // The dark inside only shows between the boards: it does not fly.
            foreach (var part in parts)
                Fling.Off(part, new Vector3(part.localPosition.x * 2.4f + Random.Range(-.6f, .6f), Random.Range(3f, 5f), part.localPosition.z * 2.4f + Random.Range(-.6f, .6f)), HitDelay);
            Destroy(gameObject, 1);
        }

        /// <summary>Rocks it a little: it is wide, and a crate's own twist would swing its corners over its neighbors.</summary>
        public void Rock() => Motion.Wobble(transform, .35f);

        private static void Meshes()
        {
            if (inside != null) return;
            inside = ToyMesh.Slab(Outline.RoundedRect(Side, Side, .16f), Height - .08f, .05f);
            board = ToyMesh.Slab(Outline.RoundedRect((Side - .2f) / Boards - .025f, Side - .2f, .04f), .09f, .025f);
            rail = ToyMesh.Slab(Outline.RoundedRect(Side, .2f, .07f), .17f, .04f);
            plank = ToyMesh.Slab(Outline.RoundedRect(2.02f, .27f, .07f), .09f, .03f);
        }

        private void Build(int place)
        {
            body = Place(inside, transform, Vector3.zero, Palette.Toy(Palette.Dim(Wood, .35f), .2f), "Body");
            var hit = body.AddComponent<BoxCollider>();
            hit.center = Vector3.up * Height / 2;
            hit.size = new Vector3(Side, Height, Side);
            body.AddComponent<CrateColumn>().Column = place;
            var step = (Side - .2f) / Boards;
            for (var i = 0; i < Boards; i++)
                Part(board, new P2((i - (Boards - 1) / 2f) * step, 0), Height - .1f, 0, Palette.Dim(Wood, i % 2 * .1f));
            foreach (var side in new[] { -1, 1 })
            {
                Part(rail, new P2(side * (Side / 2 - .1f), 0), Height - .12f, 90, Light);
                Part(rail, new P2(0, side * (Side / 2 - .1f)), Height - .12f, 0, Light);
            }
            foreach (var turn in new[] { -45f, 45f }) // The one on top goes first.
            {
                var bar = Place(plank, transform, Vector3.up * (Height + .03f + planks.Count * .07f), Palette.Toy(Color.Lerp(Light, Color.white, .14f), .25f), "Plank").transform;
                bar.localRotation = Quaternion.Euler(0, turn, 0);
                foreach (var end in new[] { -1, 1 }) Make(PrimitiveType.Sphere, bar, World(new P2(end * .86f, 0), .09f), new Vector3(.11f, .05f, .11f), Nail);
                planks.Add(bar);
            }
        }

        private void Part(Mesh mesh, P2 at, float y, float turn, Color color)
        {
            var part = Place(mesh, transform, World(at, y), Palette.Toy(color, .25f), "Board").transform;
            part.localRotation = Quaternion.Euler(0, turn, 0);
            parts.Add(part);
        }
    }
}
