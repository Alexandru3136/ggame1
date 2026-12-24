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
    /// The crate grid. A column's front crate is open: nine pockets with its
    /// cats as <see cref="CatBall"/>s, asleep in a sleepy crate; the ones behind are closed, a lid
    /// in their color. A hidden crate shows a "?" instead, and a padlocked one, in its color, a padlock with a dot for each crate still to open.
    /// Each crate keeps its object while it stays: an opened crate empties (its cats jump out as
    /// <see cref="BallView"/> balls), then pops away while the ones behind slide forward; a crate whose
    /// look changed is rebuilt in place and a revealed one grows in. A crate out of a pile
    /// (<see cref="BoardPiles"/>) slides from the pile to its place.
    /// </summary>
    public sealed partial class BoardView : MonoBehaviour
    {
        private const float Width = 1.03f, Height = .3f, Depth = .88f, Grid = MachineDriver.CrateGrid;
        /// <summary>The size of a cat ball in a crate pocket, and the height of its middle.</summary>
        public const float CatScale = .275f, CatY = MachineView.FloorTop + Height + CatScale / 2;
        private const float MarkY = Height + CatScale + .06f; // The signs on a crate's cats: clear of their ears.
        // An opened crate pops away once its last cat has jumped out; then the crates behind it move up.
        private const float EmptyDelay = MachineDriver.PourTime + .1f;
        private static Mesh crate, lid, lidTop, lidHalf, pocket;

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
            Meshes();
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
                var revealed = (front && !s.Look.Front) || (s.Look.Hidden && !hidden) || (s.Look.Lock > 0 && data.Lock == 0) || (s.Look.Frozen && !data.Frozen) || (s.Look.Glass && !data.Glass) || s.Look.Clock != data.Clock || s.Look.Coat != data.Coat;
                var poured = s.Look.Under != null && data.Under == null; // Its top layer: the lower one comes up from under it.
                if (poured) Empty(s.Root);
                else Destroy(s.Root);
                s.Root = Build(data, column, front, hidden, poured ? was + Vector3.down * Height : was);
                s.Look = look;
                if (poured) Motion.Slide(s.Root.transform, at, EmptyDelay);
                else if (revealed) Motion.PopIn(s.Root.transform, .8f);
            }
            Motion.Slide(s.Root.transform, at, delay);
        }
    }
}
