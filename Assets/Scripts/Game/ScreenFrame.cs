using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>The shared frame of the full-screen meta screens: backdrop, title and a close button.</summary>
    public static class ScreenFrame
    {
        /// <summary>The UI scale: 1 on an 800-pixel-tall screen, as in the HUD.</summary>
        public static float Unit => Mathf.Max(1f, Screen.height / 800f);

        /// <summary>Draws the frame; returns false when the player closed the screen.</summary>
        public static bool Draw(string title)
        {
            var u = Unit;
            GUI.skin.label.fontSize = GUI.skin.button.fontSize = Mathf.RoundToInt(18 * u);
            var screen = new Rect(0, 0, Screen.width, Screen.height);
            GUI.Box(screen, "");
            GUI.Box(screen, "");
            GUI.Label(new Rect(16 * u, 12 * u, Screen.width - 160 * u, 30 * u), title);
            return !GUI.Button(new Rect(Screen.width - 126 * u, 8 * u, 110 * u, 36 * u), "Închide");
        }
    }
}
