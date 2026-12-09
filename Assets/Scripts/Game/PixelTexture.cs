using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>Turns the engine-free art's pixels (rows top down, 0xRRGGBBAA) into a texture.</summary>
    public static class PixelTexture
    {
        public static Texture2D Make(uint[] pixels, int size, string name)
        {
            var colors = new Color32[pixels.Length];
            for (var row = 0; row < size; row++) // The art goes top down, textures bottom up.
            for (var col = 0; col < size; col++)
            {
                var p = pixels[(size - 1 - row) * size + col];
                colors[row * size + col] = new Color32((byte)(p >> 24), (byte)(p >> 16), (byte)(p >> 8), (byte)p);
            }
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = name };
            texture.SetPixels32(colors);
            texture.Apply();
            return texture;
        }
    }
}
