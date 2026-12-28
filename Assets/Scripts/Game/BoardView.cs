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
    /// The crates of the board, each standing still on its place. One that can come out is open: nine pockets with its
    /// cats as <see cref="CatBall"/>s, asleep in a sleepy crate; the others are closed, a lid
    /// in their color. A hidden crate shows a "?" instead, and a padlocked one, in its color, a padlock with a dot for each crate still to open.
    /// Each crate keeps its object while it stays: an opened crate empties (its cats pour out as
    /// <see cref="BallView"/> balls), then pops away and leaves its place empty; a crate whose
    /// look changed is rebuilt in place and one that can come out now opens its lid. The next crate of a pile
    /// grows in on the same place.
    /// </summary>
    public sealed partial class BoardView : MonoBehaviour
    {
        private const float Width = .97f, Height = .3f, Depth = .97f, Grid = MachineDriver.CrateGrid;
        /// <summary>The size of a cat ball in a pocket of a crate of size 1; all of a crate is built that size and drawn as big as the board lets it.</summary>
        public const float CatScale = .275f;
        private const float MarkY = Height + CatScale + .06f; // The signs on a crate's cats: clear of their ears.
        // An opened crate pops away once its last cat has left; then the next one of its pile comes.
        private const float EmptyDelay = MachineDriver.PourTime + .04f;
        private static Mesh crate, lid, lidTop, lidHalf, pocket;

        private sealed class Shown
        {
            public GameObject Root;
            public int Place;
            public (int Pile, bool Front, bool Hidden, bool Sleepy, int Lock, bool Frozen, int Fuse, Coat Coat, Coat? Next, bool Glass, int Clock, Coat? Under) Look;
        }

        private readonly Dictionary<Crate, Shown> shown = new Dictionary<Crate, Shown>();
        private GameSession current; // The session being drawn, for the ties between crates.

        /// <summary>The face sprite printed on balls of a color, in a mood; no faces while unset.</summary>
        public Func<Coat, Mood, Sprite> FaceOf { get; set; }

        /// <summary>The top middle of a place's crate, in world space.</summary>
        public static Vector3 CrateTop(GameSession session, int place) => World(MachineDriver.PlacePoint(session, place), MachineView.FloorTop + Height * MachineDriver.PlaceSize(session));

        /// <summary>Drops every crate object, for a new level or new faces.</summary>
        public void Reset()
        {
            Clear(transform);
            shown.Clear();
            woods.Clear();
        }

        /// <summary>Brings the board in line with the session's crates.</summary>
        public void Rebuild(GameSession session)
        {
            Meshes();
            current = session;
            var present = new HashSet<Crate>();
            for (var p = 0; p < session.CrateColumnCount; p++)
                if (!session.Boxed(p) && session.CrateAt(p) != null) present.Add(session.CrateAt(p));
            Woods(session);
            var emptied = new HashSet<int>();
            foreach (var gone in shown.Keys.Where(k => !present.Contains(k)).ToList())
            {
                Empty(shown[gone].Root);
                emptied.Add(shown[gone].Place);
                shown.Remove(gone);
            }
            for (var p = 0; p < session.CrateColumnCount; p++)
                if (!session.Boxed(p) && session.CrateAt(p) is Crate crate) Show(crate, p, session.FrontCrate(p) != null, World(MachineDriver.PlacePoint(session, p), MachineView.FloorTop), emptied.Contains(p), burst.Contains(p));
        }

        // Its cats are balls now, waiting in the pockets for their turn to jump out; then the box pops away.
        private static void Empty(GameObject root)
        {
            foreach (Transform child in root.transform)
                if (child.name == "Cat") child.gameObject.SetActive(false);
                else if (child.name == "Bag") CrateMark.Untie(child);
            Motion.PopOut(root, EmptyDelay);
        }

        /// <summary>Rocks the crate of a place: it is shut in, asleep or padlocked, or the funnel is full, and it did not open.</summary>
        public void Wobble(GameSession session, int place)
        {
            foreach (var number in session.Boxes)
                if (session.Boxed(place) && session.BoxPlaces(number).Contains(place)) woods[number].Rock();
            if (session.CrateAt(place) is Crate crate && shown.TryGetValue(crate, out var s)) Motion.Wobble(s.Root.transform);
        }

        // A new crate is built in its place; one out of a pile grows in once the crate over it has gone.
        private void Show(Crate data, int place, bool front, Vector3 at, bool piled, bool unboxed)
        {
            var hidden = data.Hidden && !front;
            var look = (current.PileCount(place), front, hidden, data.Sleepy, data.Lock, data.Frozen, data.Fuse, data.Coat, front ? current.NextCoat(place) : null, data.Glass, data.Clock, data.Under);
            if (!shown.TryGetValue(data, out var s))
            {
                var root = Build(data, place, front, hidden, at);
                shown[data] = new Shown { Root = root, Place = place, Look = look };
                if (piled) Motion.PopIn(root.transform, 0, EmptyDelay);
                else if (unboxed) Motion.PopIn(root.transform, 0, WoodenCrate.OpenDelay);
                return;
            }
            if (s.Look == look) return;
            // Opened its lid, or was a "?", a padlock or ice, and shows its cats now; or a chameleon crate took a new color.
            var revealed = (front && !s.Look.Front) || (s.Look.Hidden && !hidden) || (s.Look.Lock > 0 && data.Lock == 0) || (s.Look.Frozen && !data.Frozen) || (s.Look.Glass && !data.Glass) || s.Look.Clock != data.Clock || s.Look.Coat != data.Coat;
            var poured = s.Look.Under != null && data.Under == null; // Its top layer: the lower one comes up from under it.
            if (poured) Empty(s.Root);
            else Destroy(s.Root);
            s.Root = Build(data, place, front, hidden, poured ? at + Vector3.down * Height * MachineDriver.PlaceSize(current) : at);
            s.Look = look;
            if (poured) Motion.Slide(s.Root.transform, at, EmptyDelay);
            else if (revealed) Motion.PopIn(s.Root.transform, .8f);
        }
    }
}
