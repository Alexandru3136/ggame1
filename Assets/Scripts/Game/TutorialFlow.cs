using System.Linq;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Runs the one-time tutorials (<see cref="Tutorials"/>): at a level's start it picks the one due,
    /// points at the crate to tap until the first crate opens, or opens a crate-kind card that pauses
    /// the game with an arrow on its crate, and records each tutorial in the profile once shown. The first
    /// full belt with no drop opens the loss-rule card, its arrow on the belt.
    /// </summary>
    public sealed class TutorialFlow
    {
        private readonly Profile profile;
        private readonly Camera camera;
        private readonly ScreenHost host;
        // The arrow of the loss-rule card points at the middle of the belt's run under the gate.
        private static readonly Vector3 BeltTop = Shapes.World(new P2(0, MachineGeometry.BeltZ - MachineGeometry.BeltRadius), MachineView.BeltTop);
        // The arrow's point stops above the spot it is given (ScreenHost.Hint), about a basket row on the screen. Aimed this
        // far below the middle of a basket's first row, it stops on that basket's top edge, not on the basket above.
        private const float BasketArrowDrop = .2f;
        private TutorialHint? firstTap, explained;
        private bool beltCard;

        public TutorialFlow(Profile profile, Camera camera, ScreenHost host)
        {
            this.profile = profile;
            this.camera = camera;
            this.host = host;
        }

        /// <summary>Call as level <paramref name="number"/> starts; returns the card to open, or null.</summary>
        public MetaScreen Start(GameSession session, int number)
        {
            firstTap = explained = null;
            var due = Tutorials.Due(session, number, profile.SeenTutorials);
            if (due == null) return null;
            var hint = due.Value;
            if (hint.Tutorial == Tutorial.FirstTap)
            {
                firstTap = hint;
                return null;
            }
            explained = hint;
            return new TutorialView(hint.Tutorial, () =>
            {
                explained = null;
                Seen(hint.Tutorial);
            });
        }

        /// <summary>Returns the loss-rule card the first time the belt is full with no drop, else null; call every frame of play.</summary>
        public MetaScreen Watch(GameSession session)
        {
            if (beltCard || !Tutorials.FullBeltDue(session, profile.SeenTutorials)) return null;
            beltCard = true;
            return new TutorialView(Tutorial.FullBelt, () =>
            {
                beltCard = false;
                Seen(Tutorial.FullBelt);
            });
        }

        /// <summary>The first opened crate ends the first-tap hint.</summary>
        public void Apply(GameEvent e)
        {
            if (firstTap == null || e.Type != GameEventType.CrateOpened) return;
            firstTap = null;
            Seen(Tutorial.FirstTap);
        }

        /// <summary>Keeps the arrow on its crate, or hides it; the first-tap one shows only while the game is <paramref name="free"/>.</summary>
        public void Step(GameSession session, bool free)
        {
            if (beltCard)
            {
                host.Hint("", BeltTop, camera);
                return;
            }
            if (explained?.Index == TutorialHint.Puppy)
            {
                // As MachineDriver.SlotPoint before the belt moves: the card opens at the level's start.
                host.Hint("", Shapes.World(MachineGeometry.BeltPoint(session.PuppySlot - 1), MachineView.BeltTop), camera);
                return;
            }
            var hint = explained ?? (free ? firstTap : null);
            var at = hint == null ? (Vector3?)null : Target(session, hint.Value);
            if (at == null)
            {
                host.Hint(null, default, camera); // Its crate, pile or covered basket is gone.
                return;
            }
            host.Hint(hint.Value.Tutorial == Tutorial.FirstTap ? Texts.TapTheCrate : "", at.Value, camera);
        }

        // Where the arrow points: the hint's crate, the top of its pile or its column's first basket of the hint's kind in sight; null once gone.
        private static Vector3? Target(GameSession session, TutorialHint hint)
        {
            var column = hint.Column;
            if (hint.Index == TutorialHint.Pile) return session.PileCount(column) > 0 ? BoardView.CrateTop(session, column) : (Vector3?)null;
            if (hint.Index == TutorialHint.Gate) return Over(session, column, session.Gates[session.Gates.ToList().IndexOf(column) ^ 1], MachineView.FloorTop + MachineDriver.PlaceSize(session));
            if (hint.Tutorial == Tutorial.WoodenCrate)
                return session.Boxed(column) ? Over(session, column, session.BoxPlaces(session.Boxes.First(n => session.BoxPlaces(n).Contains(column)))[3], BoardView.CrateTop(session, column).y) : (Vector3?)null;
            if (hint.Index >= 0)
                return hint.Index < session.CrateColumn(column).Count ? BoardView.CrateTop(session, column) : (Vector3?)null;
            var row = 0;
            foreach (var basket in session.BasketColumn(column))
            {
                var rows = BasketView.Rows(basket);
                if (row + rows > MachineGeometry.BasketRowZ.Length) break;
                if (Tutorials.Shows(hint.Tutorial, basket))
                {
                    var first = MachineGeometry.BasketPoint(column, row, 1);
                    return Shapes.World(new P2(first.X, first.Z + BasketArrowDrop), BasketView.Height);
                }
                row += rows;
            }
            return null;
        }

        // The middle of a piece that spans the places between these two.
        private static Vector3 Over(GameSession session, int one, int other, float y)
        {
            P2 a = MachineDriver.PlacePoint(session, one), b = MachineDriver.PlacePoint(session, other);
            return Shapes.World(new P2((a.X + b.X) / 2, (a.Z + b.Z) / 2), y);
        }

        private void Seen(Tutorial tutorial)
        {
            profile.SeenTutorials.Add(tutorial);
            profile.Save();
        }
    }
}
