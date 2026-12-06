using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>Colors of the prototype (the mockup's vivid shells) and a cached material per color.</summary>
    public static class Palette
    {
        public static readonly Color Machine = Hex(0x3a3f52), Floor = Hex(0x454b63), Belt = Hex(0x24283a);
        public static readonly Color Pocket = Hex(0x161925), Hidden = Hex(0x9aa3c0), Sky = Hex(0x3c62ea);

        private static readonly Dictionary<Color, Material> Cache = new Dictionary<Color, Material>();
        private static Shader shader;

        public static Color Of(Coat coat)
        {
            switch (coat)
            {
                case Coat.Red: return Hex(0xff3b4e);
                case Coat.Blue: return Hex(0x2f7bff);
                case Coat.Green: return Hex(0x22c55e);
                case Coat.Yellow: return Hex(0xffc81f);
                default: return Hex(0xa052ff);
            }
        }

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

        public static Color Dim(Color color, float amount) => Color.Lerp(color, Color.black, amount);

        private static Color Hex(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
    }
}
