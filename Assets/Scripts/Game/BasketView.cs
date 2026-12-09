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
    /// The basket columns in front of the belt: glossy pastel pills with three dimples, the ones
    /// waiting behind the active basket a little darker. Each basket keeps its object while it
    /// stays: a cleared one pops away once its last cat lands, the rest slide forward after it, a
    /// shuffled one slides to its new place and one that comes into view grows in.
    /// </summary>
    public sealed class BasketView : MonoBehaviour
    {
        public const float Height = .3f;
        /// <summary>When a cleared basket pops: once its last cat has landed (<see cref="BallView"/>).</summary>
        public const float ClearPop = BallView.FlyTime;
        private const float Width = 1.5f, Depth = .62f, Dimple = .36f, MoveUp = ClearPop + .15f;
        private static Mesh pill, dimple;

        private sealed class Shown
        {
            public GameObject Body;
            public bool Waiting;
        }

        private readonly Dictionary<Basket, Shown> shown = new Dictionary<Basket, Shown>();

        /// <summary>Drops every basket object, for a new level.</summary>
        public void Reset()
        {
            Clear(transform);
            shown.Clear();
        }

        /// <summary>Brings the baskets in line with the session; <paramref name="cleared"/> is the column that just cleared, if any.</summary>
        public void Rebuild(GameSession session, int cleared = -1)
        {
            if (pill == null) pill = ToyMesh.Slab(Outline.RoundedRect(Width - .04f, Depth - .04f, (Depth - .04f) / 2), Height, .09f);
            if (dimple == null) dimple = ToyMesh.Slab(Outline.RoundedRect(Dimple, Dimple, Dimple / 2), .012f, .005f);
            var animate = shown.Count > 0; // A new level just lays them out.
            var present = new HashSet<Basket>();
            for (var c = 0; c < session.BasketColumnCount; c++)
            {
                var column = session.BasketColumn(c);
                var delay = c == cleared ? MoveUp : 0;
                for (var k = 0; k < column.Count && k < BasketRowZ.Length; k++)
                {
                    var basket = column[k];
                    present.Add(basket);
                    var at = World(BasketPoint(c, k), 0);
                    if (!shown.TryGetValue(basket, out var s))
                    {
                        s = shown[basket] = new Shown { Body = Build(basket, k > 0, at), Waiting = k > 0 };
                        if (animate) Motion.PopIn(s.Body.transform, 0);
                        continue;
                    }
                    if (s.Waiting != k > 0)
                    {
                        var was = s.Body.transform.localPosition;
                        Destroy(s.Body);
                        s.Body = Build(basket, k > 0, was);
                        s.Waiting = k > 0;
                    }
                    Motion.Slide(s.Body.transform, at, delay);
                }
            }
            foreach (var gone in shown.Keys.Where(b => !present.Contains(b)).ToList())
            {
                if (animate) Motion.PopOut(shown[gone].Body, ClearPop);
                else Destroy(shown[gone].Body);
                shown.Remove(gone);
            }
        }

        private GameObject Build(Basket basket, bool waiting, Vector3 at)
        {
            var color = Palette.Pastel(Palette.Of(basket.Coat));
            if (waiting) color = Palette.Dim(color, .12f); // More turns pastel yellow khaki.
            var body = Place(pill, transform, at, Palette.Toy(color, .8f), "Basket");
            var hole = Palette.Toy(Palette.Dim(color, .35f), .3f);
            for (var i = 0; i < Basket.PerCrate; i++)
                Place(dimple, body.transform, World(new P2((i - 1) * BasketHole, 0), Height - .004f), hole, "Dimple");
            return body;
        }
    }
}
