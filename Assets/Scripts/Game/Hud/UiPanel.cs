using UnityEngine;
using UnityEngine.UIElements;

namespace CatConveyor.Game
{
    /// <summary>
    /// What the game's UI Toolkit documents share: one panel laid out 360 units across, as in the
    /// mockup, and the step from a world point to that panel's units. On a screen wider than the
    /// mockup (a tablet) the panel keeps the mockup's 740 units of height instead, as the camera keeps
    /// the machine's, and the top bars stay in a 360-unit <see cref="Column"/> over the machine.
    /// </summary>
    public static class UiPanel
    {
        public const float Width = 360, Height = 740;
        private static PanelSettings settings;

        /// <summary>The panel settings the build made; every document uses them, so they share one panel.</summary>
        public static PanelSettings Settings()
        {
            if (settings != null) return settings;
            settings = Resources.Load<PanelSettings>("Hud Panel");
            if (settings == null) settings = ScriptableObject.CreateInstance<PanelSettings>(); // Outside a CI build.
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int((int)Width, (int)Height);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = Wide ? 1 : 0; // Width: the layout is the mockup's 360 units across.
            return settings;
        }

        /// <summary>The screen is wider than the mockup's 360 x 740, as a tablet is.</summary>
        public static bool Wide => Screen.width * Height > Screen.height * Width;

        /// <summary>Layout units per screen pixel.</summary>
        public static float UnitsPerPixel => Wide ? Height / Mathf.Max(1, Screen.height) : Width / Mathf.Max(1, Screen.width);

        /// <summary>
        /// A column 360 units wide, centred in <paramref name="root"/> and as tall as it. It is placed
        /// absolutely, so a document can hold several, each drawn in its own order among its siblings.
        /// </summary>
        public static VisualElement Column(VisualElement root)
        {
            var column = new VisualElement { pickingMode = PickingMode.Ignore };
            column.style.position = Position.Absolute;
            column.style.top = column.style.bottom = 0;
            column.style.left = Length.Percent(50);
            column.style.marginLeft = -Width / 2;
            column.style.width = Width;
            root.Add(column);
            return column;
        }

        /// <summary>A world point in layout units, or null before the panel or camera exist.</summary>
        public static Vector2? ToPanel(VisualElement root, Camera view, Vector3 world)
        {
            if (view == null || root?.panel == null) return null;
            var screen = view.WorldToScreenPoint(world);
            return RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screen.x, Screen.height - screen.y));
        }

        /// <summary>
        /// Keeps <paramref name="element"/> <paramref name="top"/> units under the notch or status bar: its top,
        /// or with <paramref name="padding"/> its top padding. On a cold start Android can give the safe area a
        /// few frames late, so it is checked again while the element is on screen.
        /// </summary>
        public static void BelowNotch(VisualElement element, float top, bool padding = false)
        {
            var inset = float.NaN;
            void Follow()
            {
                var now = SafeTop();
                if (now == inset) return;
                inset = now;
                if (padding) element.style.paddingTop = top + now;
                else element.style.top = top + now;
            }
            Follow();
            element.schedule.Execute(Follow).Every(100);
        }

        /// <summary>The notch or status bar inset at the top, in layout units.</summary>
        public static float SafeTop() => (Screen.height - Screen.safeArea.yMax) * UnitsPerPixel;

        /// <summary>The navigation bar or home indicator inset at the bottom, in layout units.</summary>
        public static float SafeBottom() => Mathf.Max(0, Screen.safeArea.yMin) * UnitsPerPixel;
    }
}
