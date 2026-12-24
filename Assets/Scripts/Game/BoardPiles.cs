using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    /// <summary>
    /// The piles behind the board's columns (<see cref="GameSession.PileCount"/>): a stack of plain crate
    /// lids in a column's back place, one layer per crate still in it, so the player sees how many are left
    /// but not their colors, with a white dot for each on the top one. A pile that gave a crate loses a layer; an empty one pops away.
    /// </summary>
    public sealed class BoardPiles
    {
        private const float Width = 1.03f, Depth = LidDepth - .03f, Layer = .085f, Gap = .022f;
        private static Mesh layer, panel;
        private readonly Transform parent;
        private readonly Dictionary<int, (GameObject Root, int Count)> shown = new Dictionary<int, (GameObject, int)>();

        public BoardPiles(Transform parent) => this.parent = parent;

        /// <summary>The floor point of a column's pile: its back place.</summary>
        public static Vector3 Place(int column) => World(CratePoint(column, 0, CrateRowZ.Length), MachineView.FloorTop);

        /// <summary>The top middle of a column's pile, in world space.</summary>
        public static Vector3 Top(GameSession session, int column) =>
            Place(column) + Vector3.up * session.PileCount(column) * (Layer + Gap);

        /// <summary>Forgets the piles of the last level; their objects go with the board's.</summary>
        public void Reset() => shown.Clear();

        /// <summary>Brings the piles in line with the session; returns, per column, whether its pile gave a crate since.</summary>
        public bool[] Rebuild(GameSession session)
        {
            if (layer == null) layer = ToyMesh.Slab(Outline.RoundedRect(Width, Depth, .15f), Layer, .03f);
            if (panel == null) panel = ToyMesh.Slab(Outline.RoundedRect(Width - .26f, Depth - .26f, .09f), .04f, .02f);
            var gave = new bool[session.CrateColumnCount];
            for (var c = 0; c < session.CrateColumnCount; c++)
            {
                var count = session.PileCount(c);
                var had = shown.TryGetValue(c, out var s);
                if (had && s.Count == count) continue;
                gave[c] = had && count < s.Count;
                if (had)
                {
                    shown.Remove(c);
                    if (count == 0)
                    {
                        Motion.PopOut(s.Root);
                        continue;
                    }
                    Object.Destroy(s.Root);
                }
                if (count > 0) shown[c] = (Build(c, count), count);
            }
            return gave;
        }

        // Layers in two shades, so each one reads as a crate of its own.
        private GameObject Build(int column, int count)
        {
            var root = new GameObject("Pile").transform;
            root.SetParent(parent, false);
            root.localPosition = Place(column);
            for (var i = 0; i < count; i++)
            {
                var shade = i % 2 == 0 ? Palette.Hidden : Palette.Dim(Palette.Hidden, .12f);
                Shapes.Place(layer, root, Vector3.up * i * (Layer + Gap), Palette.Toy(shade, .6f), "Layer");
            }
            var top = Vector3.up * ((count - 1) * (Layer + Gap) + Layer);
            var lid = Shapes.Place(panel, root, top, Palette.Toy(Color.Lerp(Palette.Hidden, Color.white, .3f), .8f), "Panel");
            CrateMark.Dots(lid.transform, .04f, count);
            return root.gameObject;
        }
    }
}
