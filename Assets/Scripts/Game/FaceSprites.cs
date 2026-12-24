using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Turns <see cref="FaceArt"/> pixels (the menus' stickers) and <see cref="HeadArt"/> pixels (the board's cats)
    /// into one sprite per look, built the first time it is asked for.
    /// </summary>
    public sealed class FaceSprites
    {
        public const int Size = 128;
        private const int Head = 160, SmallHead = 80; // About their size on a sharp phone: they have no smaller copies.

        private readonly Dictionary<(string, Mood, Accessory), Sprite> cache = new Dictionary<(string, Mood, Accessory), Sprite>();

        private readonly Dictionary<(Coat, string, Mood, Accessory, bool), Sprite> heads = new Dictionary<(Coat, string, Mood, Accessory, bool), Sprite>();

        /// <summary>A sprite one world unit wide.</summary>
        public Sprite Of(string breedId, Mood mood = Mood.Normal, Accessory worn = Accessory.None)
        {
            if (cache.TryGetValue((breedId, mood, worn), out var sprite)) return sprite;
            var texture = PixelTexture.Make(FaceArt.Pixels(Breeds.Get(breedId), Size, mood, worn), Size, $"Face {breedId} {mood} {worn}");
            sprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(.5f, .5f), Size);
            cache[(breedId, mood, worn)] = sprite;
            return sprite;
        }

        /// <summary>
        /// What is drawn over a ball of <paramref name="coat"/> on the board, scaled so that at
        /// <see cref="CatBall.FaceSize"/> it fits the ball; for a crate's balls, small and with flat ears.
        /// </summary>
        public Sprite OnBall(Coat coat, string breedId, Mood mood, Accessory worn, bool inCrate)
        {
            var key = (coat, breedId, mood, worn, inCrate);
            if (heads.TryGetValue(key, out var sprite)) return sprite;
            var size = inCrate ? SmallHead : Head;
            var pixels = HeadArt.Pixels(Breeds.Get(breedId), size, CoatColors.Rgb(coat), mood, worn, ears: inCrate);
            var texture = PixelTexture.Make(pixels, size, $"Head {coat} {breedId} {mood} {worn}");
            sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size * CatBall.FaceSize / (float)HeadArt.Reach);
            heads[key] = sprite;
            return sprite;
        }

        public Texture Texture(string breedId) => Of(breedId).texture;
    }
}
