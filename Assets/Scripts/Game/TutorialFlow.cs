using System;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Runs the one-time tutorials (<see cref="Tutorials"/>): at a level's start it picks the one due,
    /// shows the first-tap arrow until the first crate opens, or opens a crate-kind panel as a
    /// screen that pauses the game, and records each tutorial in the profile once shown.
    /// </summary>
    public sealed class TutorialFlow
    {
        private readonly TutorialView view = new TutorialView();
        private readonly Profile profile;
        private readonly Camera camera;
        private TutorialHint? firstTap;

        public TutorialFlow(Profile profile, Camera camera)
        {
            this.profile = profile;
            this.camera = camera;
        }

        /// <summary>Call as level <paramref name="number"/> starts; returns the panel screen to open, or null.</summary>
        public Func<bool> Start(GameSession session, int number)
        {
            firstTap = null;
            var due = Tutorials.Due(session, number, profile.SeenTutorials);
            if (due == null) return null;
            var hint = due.Value;
            if (hint.Tutorial == Tutorial.FirstTap)
            {
                firstTap = hint;
                return null;
            }
            return () =>
            {
                if (view.Draw(hint, CrateOnScreen(session, hint))) return true;
                Seen(hint.Tutorial);
                return false;
            };
        }

        /// <summary>The first opened crate ends the first-tap hint.</summary>
        public void Apply(GameEvent e)
        {
            if (firstTap == null || e.Type != GameEventType.CrateOpened) return;
            firstTap = null;
            Seen(Tutorial.FirstTap);
        }

        /// <summary>Draws the first-tap arrow while it is due; call from OnGUI over the HUD.</summary>
        public void DrawHint(GameSession session)
        {
            if (firstTap != null) view.Draw(firstTap.Value, CrateOnScreen(session, firstTap.Value));
        }

        private void Seen(Tutorial tutorial)
        {
            profile.SeenTutorials.Add(tutorial);
            profile.Save();
        }

        private Vector2 CrateOnScreen(GameSession session, TutorialHint hint)
        {
            var point = camera.WorldToScreenPoint(BoardView.CrateTop(session, hint.Column, hint.Index));
            return new Vector2(point.x, Screen.height - point.y);
        }
    }
}
