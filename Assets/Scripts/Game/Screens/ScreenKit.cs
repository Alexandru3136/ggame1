using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The mockup's pieces for the full-screen panels and cards, in UI Toolkit: the panel with its
    /// title, subtitle and red close button over the game's sky gradient, the big glossy buttons,
    /// the blue card over a dimmed screen, the rarity colors and round textures.
    /// </summary>
    public static class ScreenKit
    {
        public static readonly Color[] RedClose = { Hex(0xff5a6a), Hex(0xe0303f), Hex(0xb81f2d) };
        private static Texture2D sky;

        /// <summary>The rarity tag color: grey, blue, violet, gold.</summary>
        public static Color RarityColor(Rarity rarity) => Hex(new[] { 0x9aa3c0, 0x3d8bff, 0xa64dff, 0xffb21f }[(int)rarity]);

        /// <summary>
        /// A full-screen panel: <paramref name="title"/> with a subtitle under it, a red "×" that calls
        /// <paramref name="close"/>, and a scrolling body.
        /// </summary>
        public static VisualElement Panel(string title, Action close, out Label subtitle, out ScrollView body)
        {
            var root = new VisualElement();
            Place(root, 0, 0, 0, 0);
            if (sky == null) sky = SkyTexture();
            root.style.backgroundImage = new StyleBackground(sky);
            var head = new VisualElement();
            head.style.flexDirection = FlexDirection.Row;
            head.style.alignItems = Align.Center;
            head.style.paddingLeft = head.style.paddingRight = 14;
            UiPanel.BelowNotch(head, 16, padding: true);
            head.style.paddingBottom = 10;
            var titles = new VisualElement { pickingMode = PickingMode.Ignore };
            titles.style.flexGrow = 1;
            var big = Text(title, DisplayFont, 26);
            big.style.unityTextAlign = TextAnchor.MiddleLeft;
            Shadowed(big);
            titles.Add(big);
            subtitle = Text("", BodyFont, 13, new Color(1, 1, 1, .85f));
            subtitle.style.unityTextAlign = TextAnchor.MiddleLeft;
            subtitle.style.whiteSpace = WhiteSpace.Normal;
            titles.Add(subtitle);
            head.Add(titles);
            var x = Pill(Button(close), RedClose, 12, 4);
            x.style.width = x.style.height = 40;
            x.style.flexShrink = 0;
            x.Add(Text("×", DisplayFont, 30));
            Speech.Name(x, () => Texts.Close);
            head.Add(x);
            root.Add(head);
            body = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden, verticalScrollerVisibility = ScrollerVisibility.Hidden };
            body.style.flexGrow = 1;
            body.contentContainer.style.paddingLeft = body.contentContainer.style.paddingRight = 14;
            body.contentContainer.style.paddingBottom = 18 + UiPanel.SafeBottom(); // The last row clears the home indicator.
            root.Add(body);
            return root;
        }

        /// <summary>A big glossy button in <paramref name="colors"/> with a bottom lip.</summary>
        public static Button BigButton(Color[] colors, Action click, float height = 54)
        {
            var button = Pill(Button(click), colors, 16, 6);
            button.style.height = height;
            button.style.flexDirection = FlexDirection.Row;
            return button;
        }

        /// <summary>A plain underlined-looking text button.</summary>
        public static Button Link(string text, Action click)
        {
            var button = Button(click);
            button.style.backgroundColor = Color.clear;
            button.style.borderTopWidth = button.style.borderBottomWidth = button.style.borderLeftWidth = button.style.borderRightWidth = 0;
            button.style.height = 32;
            button.Add(Text(text, BodyFont, 15));
            return button;
        }

        /// <summary>The win card's look: a blue card with a title bar over a dimmed screen, in the middle or near the bottom; fill <paramref name="body"/>.</summary>
        public static VisualElement Card(string title, out VisualElement body, bool low = false)
        {
            var overlay = new VisualElement();
            Place(overlay, 0, 0, 0, 0);
            overlay.style.backgroundColor = Hex(0x100c3c, .7f);
            overlay.style.justifyContent = low ? Justify.FlexEnd : Justify.Center;
            overlay.style.paddingBottom = low ? 40 : 0;
            overlay.style.paddingLeft = overlay.style.paddingRight = 22;
            var card = Pill(new VisualElement(), Sky, 24, 0);
            card.style.overflow = Overflow.Hidden;
            card.style.borderTopWidth = card.style.borderBottomWidth = card.style.borderLeftWidth = card.style.borderRightWidth = 4;
            card.style.borderTopColor = card.style.borderBottomColor = card.style.borderLeftColor = card.style.borderRightColor = Sky[2];
            var head = Text(title, DisplayFont, 26);
            head.style.backgroundColor = Hex(0x3458e0);
            head.style.paddingTop = head.style.paddingBottom = 10;
            head.style.whiteSpace = WhiteSpace.Normal;
            card.Add(head);
            body = new VisualElement();
            body.style.paddingLeft = body.style.paddingRight = 18;
            body.style.paddingTop = 16;
            body.style.paddingBottom = 18;
            card.Add(body);
            overlay.Add(card);
            return overlay;
        }

        /// <summary>A wrapped paragraph for a card.</summary>
        public static Label Paragraph(string text, float size = 15)
        {
            var label = Text(text, BodyBoldFont, size);
            label.style.whiteSpace = WhiteSpace.Normal;
            label.style.marginBottom = 14;
            return label;
        }

        /// <summary>A small rounded rarity tag, white uppercase text on the rarity's color.</summary>
        public static Label RarityTag(Rarity rarity, float size)
        {
            var tag = Text(Texts.RarityName(rarity).ToUpperInvariant(), BodyFont, size);
            tag.style.backgroundColor = RarityColor(rarity);
            tag.style.paddingLeft = tag.style.paddingRight = size * .6f;
            tag.style.paddingTop = tag.style.paddingBottom = 1;
            tag.style.alignSelf = Align.Center;
            Radius(tag, 6);
            return tag;
        }

        /// <summary>Greys out a control that cannot be used now.</summary>
        public static void Usable(VisualElement element, bool usable)
        {
            element.SetEnabled(usable);
            element.style.opacity = usable ? 1 : .5f;
        }

        /// <summary>The soft dark drop under the mockup's big titles.</summary>
        public static void Shadowed(Label label)
        {
            label.style.unityTextOutlineWidth = .6f;
            label.style.unityTextOutlineColor = new Color(.16f, .08f, .35f, .5f);
        }

        /// <summary>A round texture whose color at each distance from the middle (0 to 1) is <paramref name="shade"/>.</summary>
        public static Texture2D Disc(int size, Func<float, Color> shade, string name)
        {
            var colors = new Color[size * size];
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var dx = (x + .5f) / size * 2 - 1;
                var dy = (y + .5f) / size * 2 - 1;
                var d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > 1) continue;
                var c = shade(d);
                c.a *= Mathf.Clamp01((1 - d) * size / 2); // A one-pixel soft rim.
                colors[y * size + x] = c;
            }
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = name };
            texture.SetPixels(colors);
            texture.Apply();
            return texture;
        }

        // The game's sky: #4d93ff, #3c62ea at 45%, #4a37c2 at the bottom.
        private static Texture2D SkyTexture()
        {
            const int height = 64;
            var texture = new Texture2D(1, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "Screen sky" };
            for (var y = 0; y < height; y++)
            {
                var t = 1 - y / (height - 1f); // Rows go bottom up; t runs top down.
                var c = t < .45f ? Color.Lerp(Hex(0x4d93ff), Hex(0x3c62ea), t / .45f) : Color.Lerp(Hex(0x3c62ea), Hex(0x4a37c2), (t - .45f) / .55f);
                texture.SetPixel(0, y, c);
            }
            texture.Apply();
            return texture;
        }
    }
}
