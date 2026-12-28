using System.Collections.Generic;
using System.Linq;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    /// <summary>
    /// The basket columns in front of the belt: glossy boxes in the mockup's basket colors with three
    /// dimples (with the color-blind option, the color's symbol in each), a double one two rows long with six;
    /// a covered one is a plain lid with a "?", a chained one has a chain and padlock over it, a moving one an arrow its way, a rainbow one is dark with a stripe of every color at each end, a locked one has a padlock, a linked one a bow towards its partner. Each basket keeps its object while it stays: a full one rises, shuts and is gone (<see cref="FullBox"/>) once its last cat lands, the rest slide forward at once, a
    /// shuffled one slides to its new place, one that comes into view grows in and a lid that comes off shows the basket under it.
    /// </summary>
    public sealed class BasketView : MonoBehaviour
    {
        public const float Height = .3f;
        /// <summary>When a full basket leaves: once its last cat has landed (<see cref="BallView"/>).</summary>
        public const float ClearPop = BallView.FlyTime;
        private const float Width = 1.5f, Depth = .62f, Dimple = .36f, MarkSize = .28f, MoveUp = ClearPop + .05f, Corner = .2f;
        private static Mesh pill, longPill, dimple, bottom;
        private static float RowPitch => (BasketRowZ[1] - BasketRowZ[0]) / Big; // Built at the mockup's size and drawn Big.

        private readonly Dictionary<Basket, GameObject> shown = new Dictionary<Basket, GameObject>();
        private readonly Dictionary<Basket, Transform> leaving = new Dictionary<Basket, Transform>(); // Full, on their way out.
        private readonly HashSet<Basket> lidded = new HashSet<Basket>(); // Built under a lid.
        private readonly Dictionary<Basket, (int Chain, int Way, bool Locked, bool Shut, Coat Coat, bool Swirl, int Patience)> marked = new Dictionary<Basket, (int, int, bool, bool, Coat, bool, int)>(); // Built with these marks.

        /// <summary>Drops every basket object, for a new level.</summary>
        public void Reset()
        {
            Clear(transform);
            shown.Clear();
            lidded.Clear();
            marked.Clear();
            leaving.Clear();
        }

        /// <summary>Brings the baskets in line with the session; <paramref name="cleared"/> is the column that just cleared, if any.</summary>
        public void Rebuild(GameSession session, int cleared = -1)
        {
            if (pill == null) pill = ToyMesh.Slab(Outline.RoundedRect(Width - .03f, Depth - .03f, Corner), Height, .09f);
            if (longPill == null) longPill = ToyMesh.Slab(Outline.RoundedRect(Width - .03f, RowPitch + Depth - .03f, Corner), Height, .09f);
            if (dimple == null) dimple = ToyMesh.Slab(Outline.RoundedRect(Dimple, Dimple, Dimple / 2), .012f, .005f);
            if (bottom == null) bottom = ToyMesh.Slab(Outline.RoundedRect(Dimple - .05f, Dimple - .05f, (Dimple - .05f) / 2), .012f, .005f);
            var animate = shown.Count > 0; // A new level just lays them out.
            foreach (var gone in leaving.Keys.Where(b => leaving[b] == null).ToList()) leaving.Remove(gone);
            var present = new HashSet<Basket>();
            for (var c = 0; c < session.BasketColumnCount; c++)
            {
                var column = session.BasketColumn(c);
                var delay = c == cleared ? MoveUp : 0;
                var row = 0;
                foreach (var basket in column)
                {
                    var rows = Rows(basket);
                    if (row + rows > BasketRowZ.Length) break;
                    present.Add(basket);
                    var at = World(BasketPoint(c, row, rows), 0);
                    row += rows;
                    if (!shown.TryGetValue(basket, out var body))
                    {
                        body = shown[basket] = Build(basket, at);
                        if (animate) Motion.PopIn(body.transform, 0, delay); // Once the row over it has moved up.
                        continue;
                    }
                    // An impatient basket that left the front goes out there and comes up at the back, not through the others.
                    if (basket.Patience > 0 && row > rows && (body.transform.localPosition - World(BasketPoint(c, 0, rows), 0)).magnitude < RowPitch / 2)
                    {
                        Motion.PopOut(body, 0);
                        body = shown[basket] = Build(basket, at);
                        Motion.PopIn(body.transform, 0);
                        continue;
                    }
                    // Its lid came off, its chain counted down, its padlock opened or it turned back: the basket shows where it was.
                    if ((lidded.Contains(basket) && !basket.Covered)
                        || (marked.TryGetValue(basket, out var marks) ? marks : (0, 0, false, false, basket.Coat, false, 0)) != Marks(basket))
                    {
                        var was = body.transform.localPosition;
                        Destroy(body);
                        body = shown[basket] = Build(basket, was);
                        Motion.PopIn(body.transform, .7f);
                    }
                    Motion.Slide(body.transform, at, delay);
                }
            }
            foreach (var gone in shown.Keys.Where(b => !present.Contains(b)).ToList())
            {
                if (animate)
                {
                    if (gone.Holes > 0 && gone.Count >= gone.Holes)
                    {
                        FullBox.Send(shown[gone], gone.Double ? longPill : pill, ColorOf(gone), Height, ClearPop);
                        leaving[gone] = shown[gone].transform;
                    }
                    else Motion.PopOut(shown[gone], ClearPop);
                }
                else Destroy(shown[gone]);
                shown.Remove(gone);
                lidded.Remove(gone);
                marked.Remove(gone);
            }
        }

        private static Color ColorOf(Basket basket) => basket.Rainbow ? Palette.RainbowBasket.Body : Palette.Basket(basket.CoatOf(0)).Body;

        /// <summary>A basket's object, also while it leaves full; null past the last row.</summary>
        public Transform BodyOf(Basket basket) =>
            shown.TryGetValue(basket, out var body) && body != null ? body.transform : leaving.TryGetValue(basket, out var gone) && gone != null ? gone : null;

        /// <summary>A hole of a basket, from its middle: three to a row, so a double one's holes 3-5 are on the next row.</summary>
        public static Vector3 HoleOffset(Basket basket, int hole) => World(new P2((hole % 3 - 1) * BasketHole, basket.Double ? (hole / 3 - .5f) * RowPitch : 0), 0);

        /// <summary>The rows a basket takes in its column: two for a double one.</summary>
        public static int Rows(Basket basket) => basket.Double ? 2 : 1;

        private GameObject Build(Basket basket, Vector3 at)
        {
            if (basket.Covered) return Lid(basket, at);
            lidded.Remove(basket);
            marked.Remove(basket);
            var look = basket.Rainbow ? Palette.RainbowBasket
                : basket.Mix != null ? (Body: new Color(.62f, .45f, .26f), Dimple: Color.white) : Palette.Basket(basket.Coat); // Wicker, each hole in its color.
            var body = Place(basket.Double ? longPill : pill, transform, at, Palette.Toy(look.Body, .8f), basket.Double ? "Double basket" : "Basket");
            body.transform.localScale = Vector3.one * Big;
            for (var i = 0; i < basket.Holes; i++)
            {
                var spot = new P2((i % 3 - 1) * BasketHole, basket.Double ? (i / 3 - .5f) * RowPitch : 0);
                // A dark rim with the lit bottom a little nearer the player: it reads as a hollow, the shade under its far edge.
                var color = basket.Mix != null ? Palette.Crate(basket.CoatOf(i)).Front : look.Dimple;
                Place(dimple, body.transform, World(spot, Height - .006f), Palette.Toy(Palette.Dim(color, .34f), .2f), "Dimple");
                Place(bottom, body.transform, World(new P2(spot.X - .006f, spot.Z + .018f), Height - .002f), Palette.Toy(color, .3f), "Bottom");
                var symbol = basket.Rainbow ? null : CoatMarkSprites.Of(basket.CoatOf(i));
                if (symbol == null) continue;
                var mark = new GameObject("Symbol", typeof(SpriteRenderer)).transform; // Flat in the hole, its top away from the camera.
                mark.SetParent(body.transform, false);
                mark.localPosition = World(spot, Height + .012f);
                mark.localRotation = Quaternion.Euler(90, 0, 0);
                mark.localScale = Vector3.one * MarkSize;
                mark.GetComponent<SpriteRenderer>().sprite = symbol;
            }
            if (basket.Rainbow) BasketMark.Rainbow(body.transform, Height, Width, RowPitch);
            if (basket.Partner != null) BasketMark.Bow(body.transform, Height, Width, Side * basket.PartnerSide);
            if (basket.Chain == 0 && basket.Way == 0 && !basket.Locked && !basket.Blink && !basket.Shift && basket.Patience == 0) return body;
            marked[basket] = Marks(basket);
            if (marked[basket].Swirl) BasketMark.Swirl(body.transform, Height, Width);
            if (marked[basket].Patience > 0) BasketMark.Patience(body.transform, Height, basket.Patience);
            if (basket.Blink) BasketMark.Eye(body.transform, Height, Width, basket.Shut);
            if (basket.Locked) BasketMark.Padlock(body.transform, Height);
            if (basket.Chain > 0) BasketMark.Chain(body.transform, Height, Width, basket.Chain);
            if (basket.Way != 0) BasketMark.Arrow(body.transform, Height, Width, Side * basket.Way);
            return body;
        }

        // What a basket shows beside its color: a new look rebuilds it.
        private static (int, int, bool, bool, Coat, bool Swirl, int Patience) Marks(Basket b) =>
            (b.Chain, b.Way, b.Locked, b.Shut, b.Coat, b.Shift && b.Count == 0, b.Count == 0 ? b.Patience : 0);

        // A covered basket: a plain lid in the hidden crates' color with their "?", nothing of its color.
        private GameObject Lid(Basket basket, Vector3 at)
        {
            lidded.Add(basket);
            var body = Place(pill, transform, at, Palette.Toy(Palette.Hidden, .8f), "Covered basket");
            body.transform.localScale = Vector3.one * Big;
            CrateMark.Question(body.transform, Height);
            return body;
        }
    }
}
