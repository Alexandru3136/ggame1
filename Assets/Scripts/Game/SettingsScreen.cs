using System;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>Settings: sound, vibrations and analytics on or off, saved with the profile.</summary>
    public sealed class SettingsScreen
    {
        /// <summary>Raised after a setting changed.</summary>
        public event Action Changed;

        /// <summary>Draws the screen; returns false when the player closed it.</summary>
        public bool Draw(Profile profile)
        {
            if (!ScreenFrame.Draw("Setări")) return false;
            var u = ScreenFrame.Unit;
            var row = new Rect(16 * u, 70 * u, Screen.width - 32 * u, 52 * u);
            if (GUI.Button(row, profile.Sound ? "Sunet: pornit" : "Sunet: oprit"))
            {
                profile.Sound = !profile.Sound;
                Changed?.Invoke();
            }
            row.y += row.height + 10 * u;
            if (GUI.Button(row, profile.Haptics ? "Vibrații: pornite" : "Vibrații: oprite"))
            {
                profile.Haptics = !profile.Haptics;
                Changed?.Invoke();
            }
            row.y += row.height + 10 * u;
            var shared = profile.AnalyticsConsent == true;
            if (GUI.Button(row, shared ? "Statistici de joc: trimise" : "Statistici de joc: netrimise"))
            {
                profile.AnalyticsConsent = !shared;
                Changed?.Invoke();
            }
            return true;
        }
    }
}
