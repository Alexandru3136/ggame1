using CatConveyor.Core;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    /// <summary>The basket columns in front of the belt, rebuilt when a basket clears or moves.</summary>
    public sealed class BasketView : MonoBehaviour
    {
        public const float Height = .3f;
        private const float Width = 1.5f, Depth = .62f, Dimple = .36f;

        public void Rebuild(GameSession session)
        {
            Clear(transform);
            for (var c = 0; c < session.BasketColumnCount; c++)
            {
                var column = session.BasketColumn(c);
                for (var k = 0; k < column.Count && k < BasketRowZ.Length; k++)
                {
                    var color = Palette.Of(column[k].Coat);
                    if (k > 0) color = Palette.Dim(color, .25f);
                    var box = Make(PrimitiveType.Cube, transform, World(BasketPoint(c, k), Height / 2), new Vector3(Width, Height, Depth), color);
                    for (var hole = 0; hole < Basket.PerCrate; hole++)
                    {
                        var at = new Vector3((hole - 1) * BasketHole / Width, .5f, 0);
                        Make(PrimitiveType.Cylinder, box.transform, at, new Vector3(Dimple / Width, .02f / Height, Dimple / Depth), Palette.Dim(color, .35f));
                    }
                }
            }
        }
    }
}
