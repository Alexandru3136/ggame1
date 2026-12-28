using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>
    /// Colors of the prototype (shells from <see cref="CoatColors"/>) and a cached material per color.
    /// The machine, crates and baskets use the colors the mockup shows on screen, read from its render
    /// (its linear light, studio reflections and ACES tone mapping); <see cref="Shown"/> turns each into
    /// the material color whose top face looks the same in the game. The crates and baskets were read
    /// with the mockup's balls in the game's coat colors, so they keep the balls' color-blind-safe hues.
    /// </summary>
    public static class Palette
    {
        // The machine: neutral dark greys, so the cats, crates and baskets are the only colors on the screen.
        public static readonly Color Machine = Part("machine", 0x4a4e60), Floor = Part("floor", 0x454857), Belt = Part("belt", 0x252732);
        public static readonly Color Pocket = Part("pocket", 0x15171f), Hidden = Part("hidden", 0x8b94b0), Sky = Hex(0x373c43);
        public static readonly Color Rim = Part("rim", 0x62677c), Hub = Part("hub", 0x4a4e60), Tile = Part("tile", 0x2e313d), PocketRim = Part("pocketrim", 0x414557);
        public static readonly Color Lid = Part("lid", 0x8a96b8), Lane = Part("lane", 0x353845), Block = Part("block", 0x292b35), Lock = Hex(0xffc23d);

        // Per coat, in Coat order (red, blue, green, yellow, purple, orange, pink, navy, white).
        private static readonly (Color Front, Color Pocket)[] Crates =
        {
            Pair("crate0", 0xdf1f28, 0x8c1520), Pair("crate1", 0x4fb6f7, 0x3a80b4), Pair("crate2", 0x219a75, 0x14604a),
            Pair("crate3", 0xffe424, 0xc49a12), Pair("crate4", 0xa04ee6, 0x642c98), Pair("crate5", 0xf6901a, 0xa85d0c),
            Pair("crate6", 0xff7ba6, 0xb8486e), Pair("crate7", 0x2440b4, 0x142268), Pair("crate8", 0xf1f5fd, 0x9aa8c6)
        };
        private static readonly (Color Body, Color Dimple)[] Baskets =
        {
            Pair("basket0", 0xe6323a, 0xb01f2c), Pair("basket1", 0x62c0f8, 0x3d92cd), Pair("basket2", 0x2fa882, 0x1b795b),
            Pair("basket3", 0xfbe03a, 0xd0ab1e), Pair("basket4", 0xad62ea, 0x7a36b6), Pair("basket5", 0xf59b30, 0xc26f0e),
            Pair("basket6", 0xff8db2, 0xd3608a), Pair("basket7", 0x3350c4, 0x1c3284), Pair("basket8", 0xf1f5fd, 0xb4c0d8)
        };

        private static readonly Dictionary<Color, Material> Cache = new Dictionary<Color, Material>();
        private static Shader shader;

        public static Color Of(Coat coat) => Hex(Look.Rgb("ball" + (int)coat, CoatColors.Rgb(coat)));

        /// <summary>A crate of a coat, and the pockets its cats sit in.</summary>
        public static (Color Front, Color Pocket) Crate(Coat coat) => Crates[(int)coat];

        /// <summary>A crate of masked cats, which tells nothing of their color; the cats are of the color <see cref="Hidden"/>.</summary>
        public static (Color Front, Color Pocket) MaskedCrate => (Dim(Hidden, .3f), Dim(Hidden, .6f));

        /// <summary>A basket of a coat and its dimples; waiting baskets look the same, as in the mockup.</summary>
        public static (Color Body, Color Dimple) Basket(Coat coat) => Baskets[(int)coat];

        /// <summary>A basket for any color: dark, so no coat's basket looks like it and its beads stand out.</summary>
        public static (Color Body, Color Dimple) RainbowBasket => (Hex(0x2e3150), Hex(0x1d1f36));

        /// <summary>One shared material per color: URP Lit when the project uses URP, else Standard.</summary>
        public static Material Material(Color color)
        {
            if (Cache.TryGetValue(color, out var cached)) return cached;
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { color = color };
            Cache[color] = material;
            return material;
        }

        private static readonly Dictionary<(Color, float), Material> ToyCache = new Dictionary<(Color, float), Material>();

        /// <summary>A copy of <see cref="Material"/> with the given smoothness, for the machine's plastic parts.</summary>
        public static Material Toy(Color color, float smoothness)
        {
            if (ToyCache.TryGetValue((color, smoothness), out var cached)) return cached;
            var material = new Material(Material(color));
            material.SetFloat("_Smoothness", smoothness); // URP Lit
            material.SetFloat("_Glossiness", smoothness); // Standard
            ToyCache[(color, smoothness)] = material;
            return material;
        }

        /// <summary>A see-through copy of <see cref="Material"/>, for ice; drawn after the cats' faces.</summary>
        public static Material Clear(Color color, float alpha)
        {
            color.a = alpha;
            if (ToyCache.TryGetValue((color, 1), out var cached)) return cached;
            var material = new Material(Material(color)) { renderQueue = (int)RenderQueue.Transparent + 50 };
            material.SetFloat("_Smoothness", .9f);
            material.SetFloat("_Surface", 1);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0);
            material.SetOverrideTag("RenderType", "Transparent");
            ToyCache[(color, 1)] = material;
            return material;
        }

        private static readonly Dictionary<Color, Material> GlossyCache = new Dictionary<Color, Material>();
        private static Material outline;
        private static bool outlineTried;

        /// <summary>A shinier copy of <see cref="Material"/>, for the cat balls.</summary>
        public static Material Glossy(Color color)
        {
            if (GlossyCache.TryGetValue(color, out var cached)) return cached;
            var material = new Material(Material(color));
            material.SetFloat("_Smoothness", Look.Number("ballgloss", .82f)); // URP Lit
            material.SetFloat("_Glossiness", .85f); // Standard
            GlossyCache[color] = material;
            return material;
        }

        /// <summary>
        /// The balls' dark outline: an unlit shell drawn from the inside (front faces culled). Null
        /// without URP, whose Unlit shader is the one that can cull front faces.
        /// </summary>
        public static Material Outline
        {
            get
            {
                if (outlineTried) return outline;
                outlineTried = true;
                var shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null) return null;
                outline = new Material(shader) { color = new Color(.106f, .071f, .22f) };
                outline.SetFloat("_Cull", (float)CullMode.Front);
                return outline;
            }
        }

        public static Color Dim(Color color, float amount) => Color.Lerp(color, Color.black, amount);

        /// <summary>A color of sleeping cats: darker, but white turns to cream, as in gray it would look like a hidden crate.</summary>
        public static Color Asleep(Coat coat, Color color, float amount) =>
            coat == Coat.White ? color * Hex(Look.Rgb("sleepwhite", 0xe6d2ae)) : Dim(color, amount);

        // How a face pointing up shows a material color on screen: color x gain + lift, per channel.
        // Fitted to the machine, crates and baskets measured on the Pixel 7 emulator (within 4/255). The
        // game lights in gamma space; the sun and sky give about 1.24, and reflected light adds a
        // little, more in blue.
        private const float GainRedGreen = 1.243f, GainBlue = 1.299f, Lift = 6.8f / 255;

        private static Color Part(string name, int rgb) => Shown(Look.Rgb(name, rgb));

        // A part and its hollows; a test build's look.txt names them "crate0" and "crate0in".
        private static (Color, Color) Pair(string name, int rgb, int hollow) => (Part(name, rgb), Part(name + "in", hollow));

        /// <summary>The material color whose top face shows <paramref name="rgb"/> on screen.</summary>
        private static Color Shown(int rgb)
        {
            var c = Hex(rgb);
            return new Color(Unlit(c.r, GainRedGreen), Unlit(c.g, GainRedGreen), Unlit(c.b, GainBlue));
        }

        private static float Unlit(float shown, float gain) => Mathf.Clamp01((shown - Lift) / gain);

        internal static Color Hex(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
    }
}
