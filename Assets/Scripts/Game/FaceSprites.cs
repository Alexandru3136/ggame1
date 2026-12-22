using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>Turns <see cref="FaceArt"/> pixels into one sprite per breed, mood and accessory, built the first time it is asked for.</summary>
    public sealed class FaceSprites
    {
        public const int Size = 128;

        private readonly Dictionary<(string, Mood, Accessory), Sprite> cache = new Dictionary<(string, Mood, Accessory), Sprite>();

        /// <summary>A sprite one world unit wide.</summary>
        public Sprite Of(string breedId, Mood mood = Mood.Normal, Accessory worn = Accessory.None)
        {
            if (cache.TryGetValue((breedId, mood, worn), out var sprite)) return sprite;
            var texture = PixelTexture.Make(FaceArt.Pixels(Breeds.Get(breedId), Size, mood, worn), Size, $"Face {breedId} {mood} {worn}");
            sprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(.5f, .5f), Size);
            cache[(breedId, mood, worn)] = sprite;
            return sprite;
        }

        public Texture Texture(string breedId) => Of(breedId).texture;
    }
}
