using UnityEngine;
using UnityEngine.UIElements;

namespace CatConveyor.Game
{
    /// <summary>
    /// What the game's UI Toolkit documents share: one panel laid out 360 units across, as in the
    /// mockup, and the step from a world point to that panel's units.
    /// </summary>
    public static class UiPanel
    {
        public const float Width = 360;
        private static PanelSettings settings;

        /// <summary>The panel settings the build made; every document uses them, so they share one panel.</summary>
        public static PanelSettings Settings()
        {
            if (settings != null) return settings;
            settings = Resources.Load<PanelSettings>("Hud Panel");
            if (settings == null) settings = ScriptableObject.CreateInstance<PanelSettings>(); // Outside a CI build.
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int((int)Width, 740);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0; // Width: the layout is the mockup's 360 units across.
            return settings;
        }

        /// <summary>A world point in layout units, or null before the panel or camera exist.</summary>
        public static Vector2? ToPanel(VisualElement root, Camera view, Vector3 world)
        {
            if (view == null || root?.panel == null) return null;
            var screen = view.WorldToScreenPoint(world);
            return RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screen.x, Screen.height - screen.y));
        }

        /// <summary>The notch or status bar inset at the top, in layout units.</summary>
        public static float SafeTop() => (Screen.height - Screen.safeArea.yMax) * Width / Mathf.Max(1, Screen.width);
    }
}
