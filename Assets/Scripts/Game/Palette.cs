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
    /// the material color whose top face looks the same in the game.
    /// </summary>
    public static class Palette
    {
        public static readonly Color Machine = Shown(0x6e7593), Floor = Shown(0x6e779d), Belt = Shown(0x3f4461);
        public static readonly Color Pocket = Shown(0x2a2d3e), Hidden = Shown(0xa7accf), Sky = Hex(0x3c62ea);
        public static readonly Color Rim = Shown(0x40476c), Hub = Shown(0x4f5575), Tile = Shown(0x8e97be), PocketRim = Shown(0x6e77a8);
        public static readonly Color Lid = Hex(0x7d84a3), Lock = Hex(0xffc23d);

        // Per coat, in Coat order (red, blue, green, yellow, purple).
        private static readonly (Color Front, Color Back, Color Pocket)[] Crates =
        {
            (Shown(0xf15165), Shown(0xbc3260), Shown(0xa33140)),
            (Shown(0x4e89e3), Shown(0x2e60ca), Shown(0x2852a8)),
            (Shown(0x5dc77e), Shown(0x24986f), Shown(0x25824b)),
            (Shown(0xe2ca5f), Shown(0xba9d4e), Shown(0xa58837)),
            (Shown(0xb15fe3), Shown(0x7d43ca), Shown(0x693ca8))
        };
        private static readonly (Color Body, Color Dimple)[] Baskets =
        {
            (Shown(0xff9197), Shown(0xe45462)),
            (Shown(0x94bef4), Shown(0x5081d9)),
            (Shown(0xabe6b4), Shown(0x59bd76)),
            (Shown(0xf5e79b), Shown(0xd9c05a)),
            (Shown(0xe097f5), Shown(0xa45fda))
        };

        private static readonly Dictionary<Color, Material> Cache = new Dictionary<Color, Material>();
        private static Shader shader;

        public static Color Of(Coat coat) => Hex(CoatColors.Rgb(coat));

        /// <summary>A crate of a coat: the front one, one waiting behind it, and the pockets its cats sit in.</summary>
        public static (Color Front, Color Back, Color Pocket) Crate(Coat coat) => Crates[(int)coat];

        /// <summary>A basket of a coat and its dimples; waiting baskets look the same, as in the mockup.</summary>
        public static (Color Body, Color Dimple) Basket(Coat coat) => Baskets[(int)coat];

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

        private static readonly Dictionary<Color, Material> GlossyCache = new Dictionary<Color, Material>();
        private static Material outline;
        private static bool outlineTried;

        /// <summary>A shinier copy of <see cref="Material"/>, for the cat balls.</summary>
        public static Material Glossy(Color color)
        {
            if (GlossyCache.TryGetValue(color, out var cached)) return cached;
            var material = new Material(Material(color));
            material.SetFloat("_Smoothness", .85f); // URP Lit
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

        // How a face pointing up shows a material color on screen: color x gain + lift, per channel.
        // Fitted to the machine, crates and baskets measured on the Pixel 7 emulator (within 4/255). The
        // game lights in gamma space; the sun and sky give about 1.24, and reflected light adds a
        // little, more in blue.
        private const float GainRedGreen = 1.243f, GainBlue = 1.299f, Lift = 6.8f / 255;

        /// <summary>The material color whose top face shows <paramref name="rgb"/> on screen.</summary>
        private static Color Shown(int rgb)
        {
            var c = Hex(rgb);
            return new Color(Unlit(c.r, GainRedGreen), Unlit(c.g, GainRedGreen), Unlit(c.b, GainBlue));
        }

        private static float Unlit(float shown, float gain) => Mathf.Clamp01((shown - Lift) / gain);

        private static Color Hex(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
    }
}
