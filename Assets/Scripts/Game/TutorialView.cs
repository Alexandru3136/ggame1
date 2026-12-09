using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Draws a tutorial: an arrow over its crate, with a caption for the first tap, or a panel that
    /// explains a crate kind and closes with "Am înțeles".
    /// </summary>
    public sealed class TutorialView
    {
        /// <summary>
        /// Draws <paramref name="hint"/>, its crate at <paramref name="crate"/> in GUI coordinates.
        /// Returns false once the player closed the panel; the first-tap hint has none and stays.
        /// </summary>
        public bool Draw(TutorialHint hint, Vector2 crate)
        {
            var u = ScreenFrame.Unit;
            GUI.skin.label.fontSize = GUI.skin.button.fontSize = Mathf.RoundToInt(18 * u);
            var centered = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
            var arrow = new GUIStyle(centered) { fontSize = Mathf.RoundToInt(40 * u) };
            GUI.Label(new Rect(crate.x - 30 * u, crate.y - 70 * u, 60 * u, 50 * u), "▼", arrow);
            if (hint.Tutorial == Tutorial.FirstTap)
            {
                GUI.Label(new Rect(crate.x - 120 * u, crate.y - 110 * u, 240 * u, 40 * u), "Atinge cutia", centered);
                return true;
            }

            var panel = new Rect(Screen.width / 2f - 170 * u, 150 * u, 340 * u, 170 * u);
            GUI.Box(panel, "");
            GUI.Box(panel, Title(hint.Tutorial));
            GUI.Label(new Rect(panel.x + 16 * u, panel.y + 34 * u, panel.width - 32 * u, 70 * u), Text(hint.Tutorial), centered);
            return !GUI.Button(new Rect(panel.x + 70 * u, panel.y + 112 * u, panel.width - 140 * u, 44 * u), "Am înțeles");
        }

        private static string Title(Tutorial tutorial) => tutorial == Tutorial.HiddenCrate ? "Cutie ascunsă" : "Cutie adormită";

        private static string Text(Tutorial tutorial) => tutorial == Tutorial.HiddenCrate
            ? "Nu știi ce pisici are până nu ajunge în față. Atunci îi apare culoarea."
            : "Nu se deschide încă. Se trezește când deschizi o cutie din coloana de lângă ea.";
    }
}
