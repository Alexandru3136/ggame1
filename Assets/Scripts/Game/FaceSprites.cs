using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>Turns <see cref="FaceArt"/> pixels into one sprite per breed, built the first time it is asked for.</summary>
    public sealed class FaceSprites
    {
        public const int Size = 128;

        private readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        /// <summary>A sprite one world unit wide.</summary>
        public Sprite Of(string breedId)
        {
            if (cache.TryGetValue(breedId, out var sprite)) return sprite;
            var pixels = FaceArt.Pixels(Breeds.Get(breedId), Size);
            var colors = new Color32[pixels.Length];
            for (var row = 0; row < Size; row++) // FaceArt goes top down, textures bottom up.
            for (var col = 0; col < Size; col++)
            {
                var p = pixels[(Size - 1 - row) * Size + col];
                colors[row * Size + col] = new Color32((byte)(p >> 24), (byte)(p >> 16), (byte)(p >> 8), (byte)p);
            }
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "Face " + breedId };
            texture.SetPixels32(colors);
            texture.Apply();
            sprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(.5f, .5f), Size);
            cache[breedId] = sprite;
            return sprite;
        }

        public Texture Texture(string breedId) => Of(breedId).texture;
    }
}
