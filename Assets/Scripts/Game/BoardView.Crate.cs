using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    // One crate: open with its cats at the front, a closed box with a lid behind.
    public sealed partial class BoardView
    {
        // A closed crate is lower than an open one, its signs smaller; a panel stands out of its lid.
        private const float LidHeight = .24f, LidTop = LidHeight + .035f, LidSigns = .8f, Panel = .13f;

        private static void Meshes()
        {
            if (crate != null) return;
            crate = ToyMesh.Slab(Outline.RoundedRect(Width, Depth, .2f), Height, .08f);
            lid = ToyMesh.Slab(Outline.RoundedRect(Width, LidDepth - .03f, .15f), LidHeight, .07f);
            lidTop = ToyMesh.Slab(Outline.RoundedRect(Width - 2 * Panel, LidDepth - .03f - 2 * Panel, .09f), .04f, .02f);
            lidHalf = ToyMesh.Slab(Outline.RoundedRect(Width / 2 - .06f, LidDepth - .13f, .1f), .055f, .025f);
            pocket = ToyMesh.Slab(Outline.RoundedRect(.27f, .27f, .135f), .01f, .004f);
        }

        // The panel on a closed crate's lid: lighter than the crate, half of it in a two-color crate's second color, with the
        // color-blind symbol when it is on. Returns what its signs hang on, scaled down to the lid.
        private static Transform Closed(Transform box, Crate data, Color color, bool hidden)
        {
            Place(lidTop, box, Vector3.up * (LidHeight - .005f), Palette.Toy(Color.Lerp(color, Color.white, .16f), .8f), "Panel");
            if (!hidden && data.Second is Coat second)
                Place(lidHalf, box, new Vector3(Width / 4 - .03f, LidHeight, 0), Palette.Toy(Palette.Crate(second).Front, .8f), "Second half");
            var symbol = hidden || data.Masked ? null : CoatMarkSprites.Of(data.Coat);
            if (symbol != null)
            {
                var mark = new GameObject("Symbol", typeof(SpriteRenderer)).transform; // Flat on the lid, its top away from the camera.
                mark.SetParent(box, false);
                mark.localPosition = World(new P2(-Width / 4, 0), LidTop + .02f);
                mark.localRotation = Quaternion.Euler(90, 0, 0);
                mark.localScale = Vector3.one * .3f;
                mark.GetComponent<SpriteRenderer>().sprite = symbol;
            }
            var signs = new GameObject("Signs").transform;
            signs.SetParent(box, false);
            signs.localPosition = Vector3.up * LidTop * (1 - LidSigns); // Keeps the lid's top where it is.
            signs.localScale = Vector3.one * LidSigns;
            return signs;
        }

        private GameObject Build(Crate data, int column, bool front, bool hidden, Vector3 at)
        {
            var root = new GameObject("Crate").transform;
            root.SetParent(transform, false);
            root.localPosition = at;
            var look = data.Masked ? Palette.MaskedCrate : Palette.Crate(data.Coat);
            var color = hidden ? Palette.Hidden : look.Front;
            var pocketColor = look.Pocket;
            if (data.Sleepy)
            {
                color = Palette.Dim(color, .35f);
                pocketColor = Palette.Dim(pocketColor, .35f);
            }
            var box = Place(front ? crate : lid, root, Vector3.zero, Palette.Toy(color, .75f), front ? "Box" : "Lid");
            var signs = front ? box.transform : Closed(box.transform, data, color, hidden);
            var top = front ? MarkY : LidTop + .02f;
            if (front && data.Tie != null && current.TiedColumn(column) == column + Side) CrateMark.Rope(box.transform, Height, Width / 2, CratePitch);
            if (front)
            {
                var hit = box.AddComponent<BoxCollider>();
                hit.center = Vector3.up * Height / 2;
                hit.size = new Vector3(Width, Height, Depth);
                box.AddComponent<CrateColumn>().Column = column;
            }
            if (hidden)
            {
                CrateMark.Question(signs, front ? Height : LidTop);
                return root.gameObject;
            }
            if (data.Lock > 0)
            {
                CrateMark.Padlock(box.transform, Height, data.Lock);
                return root.gameObject;
            }
            if (data.Fuse > 0) CrateMark.Fuse(box.transform, Height, data.Fuse, Width / 2);
            if (data.Key) CrateMark.Key(signs, top, Width / 2);
            if (data.Twin > 0) CrateMark.Twin(signs, top, Width / 2, data.Twin);
            if (data.Turn) CrateMark.Turn(signs, top, Width / 2);
            if (data.Timed) CrateMark.Clock(signs, top, Width / 2, data.Clock);
            if (data.Under is Coat under) CrateMark.Layer(box.transform, signs, top, Width, front ? Depth : LidDepth, Palette.Crate(under).Front, CoatMarkSprites.Of(under));
            if (data.Portal > 0) CrateMark.Portal(signs, top, Width / 2, Side * (data.Portal - 1 - column));
            var next = front ? current.NextCoat(column) : null;
            if (next != null) CrateMark.Chameleon(box.transform, MarkY, Palette.Of(next.Value), Width / 2);
            if (data.Masked) CrateMark.Mask(signs, top);
            if (!front)
            {
                if (data.Frozen) CrateMark.Ice(box.transform, new P2(0, .02f), LidTop, Width, LidDepth);
                if (data.Glass) CrateMark.Glass(box.transform, LidTop, Width, LidDepth);
                return root.gameObject;
            }
            var cat = data.Masked ? Palette.Hidden : data.Sleepy ? Palette.Dim(Palette.Of(data.Coat), .4f) : Palette.Of(data.Coat);
            var view = Camera.main;
            var hole = Palette.Toy(pocketColor, .2f);
            for (var i = 0; i < Crate.CatCount; i++)
            {
                var offset = new Vector3((i % 3 - 1) * Grid, 0, (1 - i / 3) * Grid); // The last row nearest the funnel, where it pours from.
                Place(pocket, box.transform, offset + Vector3.up * Height, hole, "Pocket");
                var ball = CatBall.Make(root, offset + Vector3.up * (Height + CatScale / 2), CatScale, data.Second != null ? Palette.Of(data.CoatAt(i)) : cat);
                ball.name = "Cat";
                if (view != null && !data.Masked) CatBall.Mark(ball, CoatMarkSprites.Of(data.CoatAt(i)), view.transform.rotation);
                var face = data.Masked ? null : FaceOf?.Invoke(data.CoatAt(i), data.Sleepy ? Mood.Sleepy : Mood.Normal);
                if (face == null || view == null) continue;
                CatBall.Face(ball).sprite = face;
                if (!data.Sleepy) CatBall.NoEars(ball); // Drawn on; a sleepy crate's ears are dark, as its balls.
                CatBall.TurnTo(ball, view);
                CatBall.Show(ball, true);
            }
            if (data.Glass) CrateMark.Glass(box.transform, MarkY, Width, Depth);
            if (data.Frozen) CrateMark.Ice(box.transform, new P2(0, .11f), MarkY - .04f, Width, Depth); // Nearer the player: up there it shows further up the screen.
            return root.gameObject;
        }
    }
}
