using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    /// <summary>
    /// The basket columns in front of the belt, rebuilt when a basket clears or moves: glossy pastel
    /// pills with three dimples, the ones waiting behind the active basket a little darker.
    /// </summary>
    public sealed class BasketView : MonoBehaviour
    {
        public const float Height = .3f;
        private const float Width = 1.5f, Depth = .62f, Dimple = .36f;
        private static Mesh pill, dimple;

        public void Rebuild(GameSession session)
        {
            Clear(transform);
            if (pill == null) pill = ToyMesh.Slab(Outline.RoundedRect(Width - .04f, Depth - .04f, (Depth - .04f) / 2), Height, .09f);
            if (dimple == null) dimple = ToyMesh.Slab(Outline.RoundedRect(Dimple, Dimple, Dimple / 2), .012f, .005f);
            for (var c = 0; c < session.BasketColumnCount; c++)
            {
                var column = session.BasketColumn(c);
                for (var k = 0; k < column.Count && k < BasketRowZ.Length; k++)
                {
                    var color = Palette.Pastel(Palette.Of(column[k].Coat));
                    if (k > 0) color = Palette.Dim(color, .12f); // More turns pastel yellow khaki.
                    var basket = Place(pill, transform, World(BasketPoint(c, k), 0), Palette.Toy(color, .8f), "Basket");
                    var hole = Palette.Toy(Palette.Dim(color, .35f), .3f);
                    for (var i = 0; i < Basket.PerCrate; i++)
                        Place(dimple, basket.transform, World(new P2((i - 1) * BasketHole, 0), Height - .004f), hole, "Dimple");
                }
            }
        }
    }
}
