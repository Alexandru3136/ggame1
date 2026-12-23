using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    /// <summary>Raised marks on top of a basket: the chain of a chained one, the arrow of a moving one, the stripes of a rainbow one, the padlock of a locked one.</summary>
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
        /// A gold padlock in the middle of a locked basket, over its holes: a body with a dark keyhole and a grey shackle
        /// above it, as on the key crate that opens it.
        /// </summary>
        public static void Padlock(Transform basket, float top)
        {
            var y = top + .05f;
            Make(PrimitiveType.Cube, basket, World(new P2(0, .04f), y), new Vector3(.36f, .09f, .28f), new Color(1f, .8f, .28f));
            var grey = new Color(.62f, .64f, .68f);
            foreach (var side in new[] { -1, 1 })
                Make(PrimitiveType.Capsule, basket, World(new P2(side * .11f, -.15f), y), new Vector3(.06f, .07f, .06f), grey)
                    .transform.localRotation = Quaternion.Euler(90, 0, 0);
            Make(PrimitiveType.Capsule, basket, World(new P2(0, -.21f), y), new Vector3(.06f, .14f, .06f), grey)
                .transform.localRotation = Quaternion.Euler(0, 0, 90);
            Make(PrimitiveType.Sphere, basket, World(new P2(0, .01f), y + .05f), new Vector3(.08f, .03f, .08f), new Color(.3f, .22f, .1f));
            Make(PrimitiveType.Cube, basket, World(new P2(0, .08f), y + .05f), new Vector3(.035f, .03f, .08f), new Color(.3f, .22f, .1f));
        }

        /// <summary>
        /// The bow of a linked basket at its end towards its partner (<paramref name="side"/>, 1 right or -1 left): two pink
        /// loops and a knot on a dark plate, and a ribbon over the edge that meets the partner's when they stand side by side.
        /// </summary>
        public static void Bow(Transform basket, float top, float width, int side)
        {
            var (pink, dark, x) = (new Color(1f, .42f, .68f), new Color(.2f, .18f, .3f), side * (width / 2 - .1f));
            Make(PrimitiveType.Cube, basket, World(new P2(side * width / 2, 0), top + .01f), new Vector3(.26f, .04f, .15f), dark);
            Make(PrimitiveType.Cube, basket, World(new P2(side * width / 2, 0), top + .025f), new Vector3(.26f, .04f, .09f), pink);
            foreach (var end in new[] { -1, 1 })
            {
                Make(PrimitiveType.Sphere, basket, World(new P2(x, end * .115f), top + .03f), new Vector3(.21f, .05f, .23f), dark);
                Make(PrimitiveType.Sphere, basket, World(new P2(x, end * .115f), top + .05f), new Vector3(.15f, .06f, .17f), pink);
            }
            Make(PrimitiveType.Sphere, basket, World(new P2(x, 0), top + .07f), new Vector3(.12f, .07f, .12f), Color.white);
        }

        /// <summary>
        /// The swirl of an empty color basket at each end: a white ring of beads on a dark disc, open at one end with an
        /// orange head, the way its color turns, so it reads as a basket whose color moves on.
        /// </summary>
        public static void Swirl(Transform basket, float top, float width)
        {
            const float radius = .065f;
            foreach (var end in new[] { -1, 1 })
            {
                var centre = new P2(end * (width / 2 - .11f), 0);
                Make(PrimitiveType.Sphere, basket, World(centre, top + .015f), new Vector3(.22f, .04f, .22f), new Color(.2f, .18f, .3f));
                for (var i = 0; i < 6; i++)
                {
                    var angle = (40 + i * 52) * Mathf.Deg2Rad;
                    Make(PrimitiveType.Sphere, basket, World(new P2(centre.X + radius * Mathf.Cos(angle), centre.Z + radius * Mathf.Sin(angle)), top + .04f),
                        new Vector3(.05f, .03f, .05f), Color.white);
                }
                Make(PrimitiveType.Sphere, basket, World(new P2(centre.X + radius, centre.Z - .01f), top + .05f), new Vector3(.07f, .04f, .07f), new Color(1f, .6f, .2f));
            }
        }

        /// <summary>
        /// The patience an empty impatient basket has left: a row of orange beads on dark ones along its near edge, one for
        /// each tap it still waits.
        /// </summary>
        public static void Patience(Transform basket, float top, int left)
        {
            for (var i = 0; i < left; i++)
            {
                var at = World(new P2((i - (left - 1) / 2f) * .22f, .225f), top + .02f); // +z is down on the screen.
                Make(PrimitiveType.Sphere, basket, at, new Vector3(.19f, .05f, .19f), new Color(.2f, .18f, .3f));
                Make(PrimitiveType.Sphere, basket, at + Vector3.up * .03f, new Vector3(.13f, .05f, .13f), new Color(1f, .6f, .2f));
            }
        }

        /// <summary>
        /// The eye of a blinking basket at its middle: open, white with a dark pupil; shut, a dark lid line with a grey
        /// shutter across the basket, so a shut one reads as closed to cats.
        /// </summary>
        public static void Eye(Transform basket, float top, float width, bool shut)
        {
            var y = top + .05f;
            if (shut)
            {
                Make(PrimitiveType.Cube, basket, World(new P2(0, 0), y - .03f), new Vector3(width * .92f, .02f, .34f), new Color(.55f, .57f, .62f));
                Make(PrimitiveType.Capsule, basket, World(new P2(0, 0), y), new Vector3(.05f, .13f, .05f), new Color(.2f, .18f, .3f))
                    .transform.localRotation = Quaternion.Euler(0, 0, 90);
                return;
            }
            Make(PrimitiveType.Sphere, basket, World(new P2(0, 0), y), new Vector3(.3f, .04f, .18f), Color.white);
            Make(PrimitiveType.Sphere, basket, World(new P2(0, 0), y + .025f), new Vector3(.1f, .03f, .1f), new Color(.2f, .18f, .3f));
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
        /// A white arrow at the end of a moving basket that it goes to next, past its holes: two thick strokes of a chevron
        /// pointing that way, each on a dark outline so it reads on any color, so the player can tell where its color will be
        /// after the next basket clears.
        /// </summary>
        public static void Arrow(Transform basket, float top, float width, int way)
        {
            var outline = new Color(.2f, .18f, .3f);
            var tip = way * (width / 2 - .05f);
            foreach (var side in new[] { -1, 1 })
                foreach (var (thick, length, y, color) in new[] { (.13f, .16f, top + .02f, outline), (.085f, .13f, top + .06f, Color.white) })
                {
                    var stroke = Make(PrimitiveType.Capsule, basket, World(new P2(tip - way * .1f, side * .1f), y),
                        new Vector3(thick, length, thick), color);
                    stroke.transform.localRotation = Quaternion.Euler(90, way * side * 45f, 0);
                }
        }
    }
}
