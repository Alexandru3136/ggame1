using System;
using System.Linq;
using CatConveyor.Core;
using UnityEngine.UIElements;

namespace CatConveyor.Game
{
    /// <summary>
    /// Which lesson the HUD points at (<see cref="HudTip"/>): a booster not used yet while it would help
    /// (<see cref="Tutorials.BoosterDue"/>), else a meta screen's button (<see cref="MetaTips"/>). A screen's
    /// arrow shows for one level: it is learned when the screen opens or that level ends.
    /// </summary>
    internal sealed class HudTips
    {
        private readonly HudTip tip = new HudTip();
        private Profile profile;
        private GameSession level;
        private Booster? booster;
        private Tutorial? screen;
        private bool shown; // The screen's arrow was on during this level.

        public VisualElement Root => tip.Root;

        /// <summary>Shows the lesson due on level <paramref name="number"/>; call every frame of play.</summary>
        public void Step(GameSession session, int number, Profile player, HudActions actions, HudBooster[] boosters,
            Func<Tutorial, VisualElement> button, float dt)
        {
            profile = player;
            var lessons = player.SeenTutorials;
            if (session != level)
            {
                if (shown && screen is Tutorial last) Learned(last);
                (level, booster, screen, shown) = (session, null, null, false);
            }
            var below = boosters[0].Root.worldBound.yMax;
            // The booster due now wins (a nearly full belt wants Add Slots over the magnet); the last stays while it can act.
            booster = Tutorials.BoosterDue(session, lessons) ?? booster;
            if (booster is Booster b && actions.IsFree(b) && actions.CanUse(b))
            {
                tip.Show(boosters.First(x => x.Booster == b).Root, Texts.BoosterTip(b), below, dt);
                return;
            }
            // A screen's arrow holds for the level, until that screen is opened and the next one may come.
            if (screen is Tutorial opened && lessons.Contains(opened)) (screen, shown) = (null, false);
            screen = screen ?? MetaTips.Due(session, number, player.Wallet, player.Collection, player.Boosters, lessons,
                Chapters.Ready(player.Reached, player.ChapterPrizes));
            var on = screen is Tutorial s && !lessons.Contains(s) && session.Status == GameStatus.Playing;
            shown |= on;
            tip.Show(on ? button(screen.Value) : null, on ? Texts.ScreenTip(screen.Value) : null, below, dt);
        }

        /// <summary>The player opened a meta screen: its arrow is not needed any more.</summary>
        public void Opened(Tutorial screenTip)
        {
            if (profile != null && !profile.SeenTutorials.Contains(screenTip)) Learned(screenTip);
        }

        private void Learned(Tutorial lesson)
        {
            if (!profile.SeenTutorials.Add(lesson)) return;
            profile.Save();
        }
    }
}
