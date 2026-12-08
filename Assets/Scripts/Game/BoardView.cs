using System;
using CatConveyor.Core;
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
    /// The crate grid, rebuilt from the session whenever a crate changes. Open crates show their nine
    /// cats as <see cref="CatBall"/>s, asleep in a sleepy crate.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const float Width = 1.1f, Height = .3f, Depth = .92f, Grid = .3f, CatScale = .27f;

        /// <summary>The face sprite printed on balls of a color, in a mood; no faces while unset.</summary>
        public Func<Coat, Mood, Sprite> FaceOf { get; set; }

        /// <summary>The top middle of crate <paramref name="index"/> in a column, in world space.</summary>
        public static Vector3 CrateTop(GameSession session, int column, int index) =>
            World(CratePoint(column, index, session.CrateColumn(column).Count), Height);

        public void Rebuild(GameSession session)
        {
            Clear(transform);
            for (var c = 0; c < session.CrateColumnCount; c++)
            {
                var column = session.CrateColumn(c);
                for (var k = 0; k < column.Count; k++) Build(column[k], c, k, column.Count);
            }
        }

        private void Build(Crate crate, int column, int k, int count)
        {
            var front = k == count - 1;
            var hidden = crate.Hidden && !front;
            var color = hidden ? Palette.Hidden : Palette.Dim(Palette.Of(crate.Coat), front ? .28f : .5f);
            if (crate.Sleepy) color = Palette.Dim(color, .35f);
            var box = Make(PrimitiveType.Cube, transform, World(CratePoint(column, k, count), Height / 2), new Vector3(Width, Height, Depth), color, collider: front);
            if (front) box.AddComponent<CrateColumn>().Column = column;
            if (hidden) return;
            var cat = crate.Sleepy ? Palette.Dim(Palette.Of(crate.Coat), .4f) : Palette.Of(crate.Coat);
            var face = FaceOf?.Invoke(crate.Coat, crate.Sleepy ? Mood.Sleepy : Mood.Normal);
            var view = Camera.main;
            // Balls sit on the board itself, not inside the stretched crate cube, so they stay round.
            var top = box.transform.localPosition + Vector3.up * (Height / 2 + CatScale / 2);
            for (var i = 0; i < Crate.CatCount; i++)
            {
                var ball = CatBall.Make(transform, top + new Vector3((i % 3 - 1) * Grid, 0, (i / 3 - 1) * Grid), CatScale, cat);
                ball.name = "Cat";
                if (face == null || view == null) continue;
                CatBall.Face(ball).sprite = face;
                CatBall.TurnTo(ball, view);
                CatBall.Show(ball, true);
            }
        }
    }
}
