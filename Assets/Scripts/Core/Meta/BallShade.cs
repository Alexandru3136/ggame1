using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// The gloss over a cat ball: a soft window of light at its upper left, a small spark in it, a thin bright rim
    /// low on the right and a shade along the bottom. It is laid over the face too, which would look flat without
    /// it. The light stays where it is while the ball rolls under it. Engine-free, like <see cref="HeadArt"/>.
    /// </summary>
    public static class BallShade
    {
        /// <summary>How white (positive) or dark (negative) the gloss is at (x, y) in ball radii, y up: -1..1, 0 off the ball.</summary>
        public static double At(double x, double y)
        {
            var r = Math.Sqrt(x * x + y * y);
            if (r >= 1) return 0;
            // The light's window: an ellipse turned along the ball's edge.
            double u = (x + .4) * .75 + (y - .56) * .66, v = -(x + .4) * .66 + (y - .56) * .75;
            var window = Ease(1.15 - Math.Sqrt(u * u / .135 + v * v / .03));
            var spark = Ease(1.3 - Math.Sqrt((x + .66) * (x + .66) + (y - .27) * (y - .27)) / .055);
            var rim = Ease((r - .8) / .1) * Ease((.97 - r) / .06) * Ease((x * .75 - y * .66 - .55) / .4);
            var shade = Ease((r - .45) / .55) * Ease((.35 - y + x * .25) / 1.2);
            var light = Math.Max(Math.Max(window * .62, spark * .55), rim * .3);
            return light - .34 * shade * (1 - Ease(light / .3));
        }

        /// <summary>The gloss alone, <paramref name="size"/> pixels square over <see cref="HeadArt.Reach"/> ball radii, rows top down, 0xRRGGBBAA.</summary>
        public static uint[] Pixels(int size)
        {
            var pixels = new uint[size * size];
            for (var row = 0; row < size; row++)
            for (var col = 0; col < size; col++)
                pixels[row * size + col] = Over(0, At(Middle(col, size), -Middle(row, size)));
            return pixels;
        }

        /// <summary>Lays the gloss over a picture of the same frame, for the small balls that never roll.</summary>
        public static void Lay(uint[] pixels, int size)
        {
            for (var row = 0; row < size; row++)
            for (var col = 0; col < size; col++)
                pixels[row * size + col] = Over(pixels[row * size + col], At(Middle(col, size), -Middle(row, size)));
        }

        private static double Middle(int pixel, int size) => ((pixel + .5) / size * 2 - 1) * HeadArt.Reach;

        // White or deep violet at the gloss's strength over a pixel that may itself be clear.
        private static uint Over(uint under, double gloss)
        {
            var a = Math.Abs(gloss);
            if (a < .004) return under;
            double below = (under & 255) / 255.0, all = a + below * (1 - a);
            uint Mix(int shift, int top) => (uint)Math.Round((top * a + (under >> shift & 255) * below * (1 - a)) / all);
            var light = gloss > 0;
            return Mix(24, light ? 255 : 40) << 24 | Mix(16, light ? 255 : 16) << 16 | Mix(8, light ? 255 : 70) << 8 | (uint)Math.Round(all * 255);
        }

        private static double Ease(double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return t * t * (3 - 2 * t);
        }
    }
}
