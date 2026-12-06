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

    /// <summary>The crate grid, rebuilt from the session whenever a crate changes.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const float Width = 1.1f, Height = .3f, Depth = .92f, Grid = .3f, CatScale = .27f;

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
            for (var i = 0; i < Crate.CatCount; i++)
            {
                var offset = new Vector3((i % 3 - 1) * Grid / Width, .5f + CatScale / 2 / Height, (i / 3 - 1) * Grid / Depth);
                var ball = Make(PrimitiveType.Sphere, box.transform, offset, new Vector3(CatScale / Width, CatScale / Height, CatScale / Depth), cat);
                ball.name = "Cat";
            }
        }
    }
}
