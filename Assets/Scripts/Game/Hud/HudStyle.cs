using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CatConveyor.Game
{
    /// <summary>
    /// The mockup's HUD look for UI Toolkit, set from code (the repository holds no style sheets):
    /// its fonts, colors, glossy gradient pills with a darker bottom lip, and the icons.
    /// </summary>
    public static class HudStyle
    {
        public static readonly Color Ink = Hex(0x2a1f6b), Lavender1 = Hex(0xddd2ff), Lavender2 = Hex(0xb9a6ff), Lavender3 = Hex(0x8f77ee);
        public static readonly Color[] Green = { Hex(0x5ff08c), Hex(0x2fc35f), Hex(0x1f9a49) };
        public static readonly Color[] Purple = { Hex(0xa98fff), Hex(0x7c5ce6), Hex(0x5a3fc0) };
        public static readonly Color[] Pink = { Hex(0xff8ad1), Hex(0xe24aa8), Hex(0xb02f82) };
        public static readonly Color[] Gold = { Hex(0xffe36b), Hex(0xffbe1a), Hex(0xe09a00) };
        public static readonly Color[] Red = { Hex(0xff5a6a), Hex(0xe0303f), Hex(0xb81f2d) };
        public static readonly Color[] Violet = { Hex(0xb46bff), Hex(0x7a2fe0), Hex(0x5a1fb0) };
        public static readonly Color[] Orange = { Hex(0xffb04a), Hex(0xff7a1a), Hex(0xd45a00) };
        public static readonly Color[] Sky = { Hex(0x5aa8ff), Hex(0x3b6ff0), Hex(0x2a4bc0) };

        private static readonly Dictionary<(Color, Color), Texture2D> Gradients = new Dictionary<(Color, Color), Texture2D>();
        private static readonly Dictionary<HudIcon, Texture2D> Icons = new Dictionary<HudIcon, Texture2D>();
        private static Font display, body, bodyBold;

        /// <summary>Baloo 2 ExtraBold, for numbers, titles and buttons.</summary>
        public static Font DisplayFont => display != null ? display : display = Resources.Load<Font>("Fonts/Baloo2-ExtraBold");

        /// <summary>Nunito ExtraBold and Bold, for small labels and body text.</summary>
        public static Font BodyFont => body != null ? body : body = Resources.Load<Font>("Fonts/Nunito-ExtraBold");
        public static Font BodyBoldFont => bodyBold != null ? bodyBold : bodyBold = Resources.Load<Font>("Fonts/Nunito-Bold");

        /// <summary>
        /// A label in a font and size, white unless given a color; it never takes taps. Body text grows with
        /// the text size (<see cref="BodyLabel"/>) unless <paramref name="grows"/> is false, for a label in a
        /// box of fixed size over the board or in a row of tiles.
        /// </summary>
        public static Label Text(string text, Font font, float size, Color? color = null, bool grows = true)
        {
            var body = grows && font != null && (font == BodyFont || font == BodyBoldFont);
            var label = body ? new BodyLabel(text, size) : new Label(text);
            label.pickingMode = PickingMode.Ignore;
            var s = label.style;
            if (font != null) s.unityFontDefinition = new StyleFontDefinition(font);
            if (!body) s.fontSize = size;
            s.color = color ?? Color.white;
            s.unityTextAlign = TextAnchor.MiddleCenter;
            s.marginLeft = s.marginRight = s.marginTop = s.marginBottom = 0;
            s.paddingLeft = s.paddingRight = s.paddingTop = s.paddingBottom = 0;
            s.whiteSpace = WhiteSpace.NoWrap;
            return label;
        }

        /// <summary>A glossy pill: top-to-bottom gradient of colors[0] and [1], a bottom lip of colors[2].</summary>
        public static T Pill<T>(T element, Color[] colors, float radius, float lip) where T : VisualElement
        {
            var s = element.style;
            s.backgroundImage = new StyleBackground(Gradient(colors[0], colors[1]));
            s.backgroundColor = colors[1];
            Radius(element, radius);
            s.borderBottomWidth = lip;
            // All four: with the default grey on the sides, grey bleeds into the lip's rounded corners.
            s.borderBottomColor = s.borderTopColor = s.borderLeftColor = s.borderRightColor = colors[2];
            s.borderTopWidth = s.borderLeftWidth = s.borderRightWidth = 0;
            return element;
        }

        public static void Radius(VisualElement element, float radius)
        {
            var s = element.style;
            s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = radius;
        }

        /// <summary>Called at every press of a <see cref="Button"/>, before what it does: its sound.</summary>
        public static System.Action Pressed;

        /// <summary>A plain tappable box (no theme styling), laid out as a centred column.</summary>
        public static Button Button(System.Action clicked)
        {
            var button = new Button(() => Pressed?.Invoke()) { text = "" };
            if (clicked != null) button.clicked += clicked;
            var s = button.style;
            s.marginLeft = s.marginRight = s.marginTop = s.marginBottom = 0;
            s.paddingLeft = s.paddingRight = s.paddingTop = s.paddingBottom = 0;
            s.alignItems = Align.Center;
            s.justifyContent = Justify.Center;
            return button;
        }

        /// <summary>A tall button under the top bar: an icon over its <paramref name="label"/>.</summary>
        public static VisualElement NavButton(string label, HudIcon icon, Color[] colors, System.Action clicked)
        {
            var button = Pill(Button(clicked), colors, 14, 5);
            button.style.width = 58; // Room for "Collection", the longest label.
            button.style.height = 62;
            button.style.marginLeft = button.style.marginRight = 2;
            button.Add(Icon(icon, 28));
            button.Add(Text(label, DisplayFont, 11));
            return button;
        }

        /// <summary>An icon drawn by <see cref="IconArt"/>, <paramref name="size"/> units square.</summary>
        public static VisualElement Icon(HudIcon icon, float size)
        {
            if (!Icons.TryGetValue(icon, out var texture))
                Icons[icon] = texture = PixelTexture.Make(IconArt.Pixels(icon, 96), 96, $"Icon {icon}");
            var image = new VisualElement { pickingMode = PickingMode.Ignore };
            image.style.width = image.style.height = size;
            image.style.backgroundImage = new StyleBackground(texture);
            return image;
        }

        public static void Place(VisualElement element, float? left = null, float? top = null, float? right = null, float? bottom = null)
        {
            var s = element.style;
            s.position = Position.Absolute;
            if (left.HasValue) s.left = left.Value;
            if (top.HasValue) s.top = top.Value;
            if (right.HasValue) s.right = right.Value;
            if (bottom.HasValue) s.bottom = bottom.Value;
        }

        // A vertical two-color gradient, top to bottom, as a small texture stretched over the pill.
        private static Texture2D Gradient(Color top, Color bottom)
        {
            if (Gradients.TryGetValue((top, bottom), out var cached)) return cached;
            const int height = 32;
            var texture = new Texture2D(1, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "Gradient" };
            for (var y = 0; y < height; y++) texture.SetPixel(0, y, Color.Lerp(bottom, top, y / (height - 1f))); // Rows go bottom up.
            texture.Apply();
            Gradients[(top, bottom)] = texture;
            return texture;
        }

        public static Color Hex(int rgb, float alpha = 1) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f, alpha);
    }
}
