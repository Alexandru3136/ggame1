using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    /// <summary>Raised marks on top of a basket: the chain of a chained one, the arrow of a moving one, the stripes of a rainbow one.</summary>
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

        /// <summary>
        /// A stripe of beads at each end of a rainbow basket, one in each cat color from front to back, so it reads as
        /// a basket for any color.
        /// </summary>
        public static void Rainbow(Transform basket, float top, float width, float rows)
        {
            var coats = (Coat[])System.Enum.GetValues(typeof(Coat));
            var span = rows + .1f;
            foreach (var end in new[] { -1, 1 })
                for (var i = 0; i < coats.Length; i++)
                {
                    var z = coats.Length == 1 ? 0 : (i / (coats.Length - 1f) - .5f) * span;
                    Make(PrimitiveType.Sphere, basket, World(new P2(end * (width / 2 - .1f), z), top + .02f), Vector3.one * .1f, Palette.Of(coats[i]));
                }
        }

        /// <summary>
        /// A white arrow at the end of a moving basket that it goes to next, past its holes: two strokes of a chevron
        /// pointing that way, so the player can tell where its color will be after the next basket clears.
        /// </summary>
        public static void Arrow(Transform basket, float top, float width, int way)
        {
            var tip = way * (width / 2 - .06f);
            foreach (var side in new[] { -1, 1 })
            {
                var stroke = Make(PrimitiveType.Capsule, basket, World(new P2(tip - way * .07f, side * .09f), top + .03f),
                    new Vector3(.07f, .11f, .07f), Color.white);
                stroke.transform.localRotation = Quaternion.Euler(90, way * side * 45f, 0);
            }
        }
    }
}
