using System;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// The game's analytics: every event goes to <see cref="LocalAnalytics"/>, and to the remote
    /// service only with the player's consent, asked once on first launch and changed in Settings.
    /// </summary>
    public sealed class AnalyticsConsent : IAnalytics
    {
        private readonly ConsentGate gate;
        private readonly Profile profile;

        public AnalyticsConsent(Profile profile)
        {
            this.profile = profile;
            gate = new ConsentGate(new LocalAnalytics(), Remote?.Invoke());
            Refresh();
        }

        /// <summary>Set before the first scene by the assembly of an installed analytics SDK; null without one.</summary>
        public static Func<IRemoteAnalytics> Remote { get; set; }

        public void Log(AnalyticsEvent e) => gate.Log(e);

        /// <summary>Applies the profile's consent; call after Settings changed it.</summary>
        public void Refresh() => gate.SetConsent(profile.AnalyticsConsent == true);

        /// <summary>A screen that asks for consent and then shows <paramref name="next"/>; just <paramref name="next"/> once asked.</summary>
        public Func<bool> Before(Func<bool> next)
        {
            if (profile.AnalyticsConsent != null) return next;
            return () =>
            {
                if (profile.AnalyticsConsent == null) return Ask();
                return next != null && next();
            };
        }

        private bool Ask()
        {
            var u = ScreenFrame.Unit;
            GUI.skin.label.fontSize = GUI.skin.button.fontSize = Mathf.RoundToInt(18 * u);
            var panel = new Rect(Screen.width / 2f - 170 * u, Screen.height / 2f - 130 * u, 340 * u, 260 * u);
            GUI.Box(panel, "");
            GUI.Box(panel, "Statistici de joc");
            var text = new GUIStyle(GUI.skin.label) { wordWrap = true, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(panel.x + 16 * u, panel.y + 30 * u, panel.width - 32 * u, 110 * u),
                "Ne ajuți să facem jocul mai bun? Trimitem date despre cum joci (niveluri, boostere), fără nume sau date de contact. Poți schimba oricând din Setări.", text);
            var button = new Rect(panel.x + 30 * u, panel.y + 148 * u, panel.width - 60 * u, 44 * u);
            if (GUI.Button(button, "Da, sunt de acord")) Answer(true);
            button.y += 54 * u;
            if (GUI.Button(button, "Nu, mulțumesc")) Answer(false);
            return true;
        }

        private void Answer(bool consent)
        {
            profile.AnalyticsConsent = consent;
            profile.Save();
            Refresh();
        }
    }
}
