using System;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    /// <summary>Marks a crate's collider with its column, so a tap can find it.</summary>
    public sealed class CrateColumn : MonoBehaviour
    {
        public int Column;
    }

    /// <summary>
    /// The crate grid, rebuilt from the session whenever a crate changes: rounded glossy crates on
    /// the tray, nine pockets each. Open crates show their cats as <see cref="CatBall"/>s, asleep in
    /// a sleepy crate; a hidden crate shows a "?" instead.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const float Width = 1.1f, Height = .3f, Depth = .92f, Grid = .3f, CatScale = .27f;
        private static Mesh crate, pocket;

        /// <summary>The face sprite printed on balls of a color, in a mood; no faces while unset.</summary>
        public Func<Coat, Mood, Sprite> FaceOf { get; set; }

        /// <summary>The top middle of crate <paramref name="index"/> in a column, in world space.</summary>
        public static Vector3 CrateTop(GameSession session, int column, int index) =>
            World(CratePoint(column, index, session.CrateColumn(column).Count), MachineView.FloorTop + Height);

        public void Rebuild(GameSession session)
        {
            Clear(transform);
            if (crate == null) crate = ToyMesh.Slab(Outline.RoundedRect(Width, Depth, .22f), Height, .08f);
            if (pocket == null) pocket = ToyMesh.Slab(Outline.RoundedRect(.26f, .26f, .13f), .01f, .004f);
            for (var c = 0; c < session.CrateColumnCount; c++)
            {
                var column = session.CrateColumn(c);
                for (var k = 0; k < column.Count; k++) Build(column[k], c, k, column.Count);
            }
        }

        private void Build(Crate data, int column, int k, int count)
        {
            var front = k == count - 1;
            var hidden = data.Hidden && !front;
            var color = hidden ? Palette.Hidden : Palette.Dim(Palette.Of(data.Coat), front ? .28f : .5f);
            if (data.Sleepy) color = Palette.Dim(color, .35f);
            var at = World(CratePoint(column, k, count), MachineView.FloorTop);
            var box = Place(crate, transform, at, Palette.Toy(color, .75f), "Crate");
            if (front)
            {
                var hit = box.AddComponent<BoxCollider>();
                hit.center = Vector3.up * Height / 2;
                hit.size = new Vector3(Width, Height, Depth);
                box.AddComponent<CrateColumn>().Column = column;
            }
            if (hidden)
            {
                CrateMark.Question(box.transform, Height);
                return;
            }
            var cat = data.Sleepy ? Palette.Dim(Palette.Of(data.Coat), .4f) : Palette.Of(data.Coat);
            var face = FaceOf?.Invoke(data.Coat, data.Sleepy ? Mood.Sleepy : Mood.Normal);
            var view = Camera.main;
            var hole = Palette.Toy(Palette.Dim(color, .4f), .2f);
            for (var i = 0; i < Crate.CatCount; i++)
            {
                var offset = new Vector3((i % 3 - 1) * Grid, 0, (i / 3 - 1) * Grid);
                Place(pocket, box.transform, offset + Vector3.up * Height, hole, "Pocket");
                // Balls sit on the board itself, not inside the crate, so they keep their own scale.
                var ball = CatBall.Make(transform, at + offset + Vector3.up * (Height + CatScale / 2), CatScale, cat);
                ball.name = "Cat";
                if (face == null || view == null) continue;
                CatBall.Face(ball).sprite = face;
                CatBall.TurnTo(ball, view);
                CatBall.Show(ball, true);
            }
        }
    }
}
