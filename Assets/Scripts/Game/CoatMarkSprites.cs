using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>The color-blind option's symbols (<see cref="CoatMarks"/>) as sprites one world unit wide, built on first use.</summary>
    public static class CoatMarkSprites
    {
        private const int Size = 64;
        private static readonly Dictionary<Coat, Sprite> Cache = new Dictionary<Coat, Sprite>();

        /// <summary>Whether the symbols show: the player's Settings choice.</summary>
        public static bool On { get; set; }

        /// <summary>The coat's symbol, or null while the option is off.</summary>
        public static Sprite Of(Coat coat)
        {
            if (!On) return null;
            if (Cache.TryGetValue(coat, out var sprite)) return sprite;
            var texture = PixelTexture.Make(CoatMarks.Pixels(coat, Size), Size, $"Mark {coat}");
            return Cache[coat] = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(.5f, .5f), Size);
        }
    }
}
