using System;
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
    /// The crate grid: rounded glossy crates on the tray, nine pockets each. Open crates show their
    /// cats as <see cref="CatBall"/>s, asleep in a sleepy crate; a hidden crate shows a "?" instead, and a
    /// padlocked one, in its color, a padlock with a dot for each crate still to open.
    /// Each crate keeps its object while it stays: an opened crate empties (its cats jump out as
    /// <see cref="BallView"/> balls), then pops away while the ones behind slide forward; a crate whose
    /// look changed is rebuilt in place and a revealed one grows in. A crate out of a pile
    /// (<see cref="BoardPiles"/>) slides from the pile to its place.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const float Width = 1.1f, Height = .3f, Depth = .92f, Grid = .3f;
        /// <summary>The size of a cat ball in a crate pocket, and the height of its middle.</summary>
        public const float CatScale = .27f, CatY = MachineView.FloorTop + Height + CatScale / 2;
        private const float MarkY = Height + CatScale + .06f; // The signs on a crate's cats: clear of their ears.
        // An opened crate pops away once its last cat has jumped out; then the crates behind it move up.
        private const float EmptyDelay = MachineDriver.PourTime + .1f;
        private static Mesh crate, pocket;

        private sealed class Shown
        {
            public GameObject Root;
            public int Column;
            public (bool Front, bool Hidden, bool Sleepy, int Lock, bool Frozen, int Fuse, Coat Coat, Coat? Next, bool Glass, int Clock, Coat? Under) Look;
        }

        private readonly Dictionary<Crate, Shown> shown = new Dictionary<Crate, Shown>();
        private BoardPiles piles;
        private GameSession current; // The session being drawn, for the ties between columns.
        private BoardPiles Piles => piles ?? (piles = new BoardPiles(transform));

        /// <summary>The face sprite printed on balls of a color, in a mood; no faces while unset.</summary>
        public Func<Coat, Mood, Sprite> FaceOf { get; set; }

        /// <summary>The top middle of crate <paramref name="index"/> in a column, in world space.</summary>
        public static Vector3 CrateTop(GameSession session, int column, int index) =>
            World(CratePoint(column, index, session.CrateColumn(column).Count), MachineView.FloorTop + Height);

        /// <summary>Drops every crate object, for a new level or new faces.</summary>
        public void Reset()
        {
            Clear(transform);
            shown.Clear();
            Piles.Reset();
        }

        /// <summary>Brings the board in line with the session's crates.</summary>
        public void Rebuild(GameSession session)
        {
            if (crate == null) crate = ToyMesh.Slab(Outline.RoundedRect(Width, Depth, .22f), Height, .08f);
            if (pocket == null) pocket = ToyMesh.Slab(Outline.RoundedRect(.26f, .26f, .13f), .01f, .004f);
            current = session;
            var present = new HashSet<Crate>();
            for (var c = 0; c < session.CrateColumnCount; c++)
                foreach (var crate in session.CrateColumn(c)) present.Add(crate);
            var emptied = new HashSet<int>();
            foreach (var gone in shown.Keys.Where(k => !present.Contains(k)).ToList())
            {
                Empty(shown[gone].Root);
                emptied.Add(shown[gone].Column);
                shown.Remove(gone);
            }
            var gave = Piles.Rebuild(session);
            for (var c = 0; c < session.CrateColumnCount; c++)
            {
                var column = session.CrateColumn(c);
                var delay = emptied.Contains(c) ? EmptyDelay : 0;
                for (var k = 0; k < column.Count; k++)
                    Show(column[k], c, k == column.Count - 1, World(CratePoint(c, k, column.Count), MachineView.FloorTop), delay,
                        gave[c] && k == 0 ? BoardPiles.Place(c) : (Vector3?)null);
            }
        }

        // Its cats are balls now, waiting in the pockets for their turn to jump out; then the box pops away.
        private static void Empty(GameObject root)
        {
            foreach (Transform child in root.transform)
                if (child.name == "Cat") child.gameObject.SetActive(false);
            Motion.PopOut(root, EmptyDelay);
        }

        /// <summary>Rocks the front crate of a column: it is asleep or padlocked, or the funnel is full, and it did not open.</summary>
        public void Wobble(GameSession session, int column)
        {
            var front = session.FrontCrate(column);
            if (front != null && shown.TryGetValue(front, out var s)) Motion.Wobble(s.Root.transform);
        }

        // A new crate is built in its place, or at from (its pile) and slid there.
        private void Show(Crate data, int column, bool front, Vector3 at, float delay, Vector3? from = null)
        {
            var hidden = data.Hidden && !front;
            var look = (front, hidden, data.Sleepy, data.Lock, data.Frozen, data.Fuse, data.Coat, front ? current.NextCoat(column) : null, data.Glass, data.Clock, data.Under);
            if (!shown.TryGetValue(data, out var s))
            {
                var root = Build(data, column, front, hidden, from ?? at);
                shown[data] = new Shown { Root = root, Column = column, Look = look };
                if (from != null) Motion.Slide(root.transform, at, delay);
                return;
            }
            if (s.Look != look)
            {
                var was = s.Root.transform.localPosition;
                // Was a "?", a padlock or ice, and shows its cats now; or a chameleon crate took a new color.
                var revealed = (s.Look.Hidden && !hidden) || (s.Look.Lock > 0 && data.Lock == 0) || (s.Look.Frozen && !data.Frozen) || (s.Look.Glass && !data.Glass) || s.Look.Clock != data.Clock || s.Look.Coat != data.Coat;
                var poured = s.Look.Under != null && data.Under == null; // Its top layer: the lower one comes up from under it.
                if (poured) Empty(s.Root);
                else Destroy(s.Root);
                s.Root = Build(data, column, front, hidden, poured ? was + Vector3.down * Height : was);
                s.Look = look;
                if (poured) Motion.Slide(s.Root.transform, at, EmptyDelay);
                else if (revealed) Motion.PopIn(s.Root.transform, .6f);
            }
            Motion.Slide(s.Root.transform, at, delay);
        }

        private GameObject Build(Crate data, int column, bool front, bool hidden, Vector3 at)
        {
            var root = new GameObject("Crate").transform;
            root.SetParent(transform, false);
            root.localPosition = at;
            var look = data.Masked ? Palette.MaskedCrate : Palette.Crate(data.Coat);
            var color = hidden ? Palette.Hidden : front ? look.Front : look.Back;
            var pocketColor = look.Pocket;
            if (data.Sleepy)
            {
                color = Palette.Dim(color, .35f);
                pocketColor = Palette.Dim(pocketColor, .35f);
            }
            var box = Place(crate, root, Vector3.zero, Palette.Toy(color, .75f), "Box");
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
                CrateMark.Question(box.transform, Height);
                return root.gameObject;
            }
            if (data.Lock > 0)
            {
                CrateMark.Padlock(box.transform, Height, data.Lock);
                return root.gameObject;
            }
            if (data.Frozen)
            {
                CrateMark.Ice(box.transform, Height, Width, Depth);
                return root.gameObject;
            }
            if (data.Fuse > 0) CrateMark.Fuse(box.transform, Height, data.Fuse, Width / 2);
            if (data.Key) CrateMark.Key(box.transform, Height, Width / 2);
            if (data.Twin > 0) CrateMark.Twin(box.transform, MarkY, Width / 2, data.Twin);
            if (data.Turn) CrateMark.Turn(box.transform, MarkY, Width / 2);
            if (data.Timed) CrateMark.Clock(box.transform, MarkY, Width / 2, data.Clock);
            if (data.Under is Coat under) CrateMark.Layer(box.transform, MarkY, Width, Depth, Palette.Crate(under).Front, CoatMarkSprites.Of(under));
            if (data.Portal > 0) CrateMark.Portal(box.transform, MarkY, Width / 2, Side * (data.Portal - 1 - column));
            var next = front ? current.NextCoat(column) : null;
            if (next != null) CrateMark.Chameleon(box.transform, MarkY, Palette.Of(next.Value), Width / 2);
            if (data.Masked) CrateMark.Mask(box.transform, MarkY);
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
            return root.gameObject;
        }
    }
}
