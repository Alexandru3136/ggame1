using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    // The wooden crates over the board, and the crates in sacks.
    public sealed partial class BoardView
    {
        private readonly Dictionary<int, WoodenCrate> woods = new Dictionary<int, WoodenCrate>(); // By number; those burst are out.
        private readonly HashSet<int> burst = new HashSet<int>(); // The places uncovered since the last rebuild.

        private void Woods(GameSession session)
        {
            burst.Clear();
            foreach (var number in session.Boxes)
            {
                var left = session.BoxLeft(number);
                if (!woods.TryGetValue(number, out var wood))
                {
                    if (left > 0) woods[number] = WoodenCrate.Cover(transform, session, number);
                    continue;
                }
                if (wood.Left == left) continue;
                wood.Show(left, true);
                if (left > 0) continue;
                woods.Remove(number);
                burst.UnionWith(session.BoxPlaces(number));
            }
        }

        // A sack lies as a cushion while it is shut in, and stands up tied once a tap can open it.
        private static GameObject Sack(Transform root, int place, bool front)
        {
            var sack = front ? CrateMark.Bag(root) : CrateMark.Pillow(root);
            var hit = sack.gameObject.AddComponent<BoxCollider>();
            hit.center = Vector3.up * Height / 2;
            hit.size = new Vector3(Width, Height, Depth);
            sack.gameObject.AddComponent<CrateColumn>().Column = place;
            return root.gameObject;
        }
    }
}
