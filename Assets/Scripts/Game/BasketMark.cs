using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    /// <summary>Raised marks on top of a basket: the chain of a chained one.</summary>
    public static class BasketMark
    {
        /// <summary>
        /// A grey chain across a chained basket, over its holes, held by a gold padlock in the middle with a white dot
        /// for each basket still to fill elsewhere, as on a padlocked crate.
        /// </summary>
        public static void Chain(Transform basket, float top, float width, int left)
        {
            const int links = 7;
            var pitch = (width - .3f) / (links - 1);
            for (var i = 0; i < links; i++)
            {
                var shade = i % 2 == 0 ? new Color(.42f, .44f, .48f) : new Color(.62f, .64f, .68f);
                var link = Make(PrimitiveType.Capsule, basket, World(new P2(-(width - .3f) / 2 + i * pitch, 0), top + .04f),
                    new Vector3(.09f, .09f, i % 2 == 0 ? .09f : .05f), shade);
                link.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            var y = top + .07f;
            Make(PrimitiveType.Cube, basket, World(new P2(0, .02f), y), new Vector3(.34f, .07f, .26f), new Color(1f, .8f, .28f));
            const float gap = .09f;
            for (var i = 0; i < left; i++)
                Make(PrimitiveType.Sphere, basket, World(new P2((i - (left - 1) / 2f) * gap, .02f), y + .04f), Vector3.one * .07f, Color.white);
        }
    }
}
