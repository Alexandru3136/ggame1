using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>Colors of the prototype (shells from <see cref="CoatColors"/>) and a cached material per color.</summary>
    public static class Palette
    {
        public static readonly Color Machine = Hex(0x3a3f52), Floor = Hex(0x454b63), Belt = Hex(0x24283a);
        public static readonly Color Pocket = Hex(0x161925), Hidden = Hex(0x9aa3c0), Sky = Hex(0x3c62ea);
        public static readonly Color Rim = Hex(0x2c3042), Tile = Hex(0x5a6180), PocketRim = Hex(0x4a5070);
        public static readonly Color Lid = Hex(0x7d84a3), Lock = Hex(0xffc23d);

        private static readonly Dictionary<Color, Material> Cache = new Dictionary<Color, Material>();
        private static Shader shader;

        public static Color Of(Coat coat) => Hex(CoatColors.Rgb(coat));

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

        /// <summary>A softer, lighter version of a color, for the baskets.</summary>
        public static Color Pastel(Color color, float amount = .3f) => Color.Lerp(color, Color.white, amount);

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

        private static Color Hex(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
    }
}
