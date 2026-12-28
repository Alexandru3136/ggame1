using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// The color-blind option's symbols, one shape per coat so no color has to be told by its hue:
    /// red a triangle, blue a square, green a circle, yellow a plus, purple a diamond,
    /// orange a star, pink a heart, navy a cross, white a bar. White with a
    /// dark rim, so they read on every shell. Drawn from code like <see cref="IconArt"/>: engine-free,
    /// so tests can check that the shapes stay apart; the game turns the pixels into sprites.
    /// </summary>
    public static class CoatMarks
    {
        private const int Samples = 3;
        private const double Fifth = 2 * Math.PI / 5, StarEdge = 1.08; // How steep the star's points are, in radians.
        private const double Rim = .16; // In the symbol's units, where it spans -1 to 1.
        private static readonly uint White = 0xffffffff, Ink = 0x2a1f6bff;

        /// <summary><paramref name="size"/> x <paramref name="size"/> pixels, rows top to bottom, each 0xRRGGBBAA.</summary>
        public static uint[] Pixels(Coat coat, int size)
        {
            if (size < 8) throw new ArgumentOutOfRangeException(nameof(size), "A symbol is at least 8 pixels wide.");
            var pixels = new uint[size * size];
            for (var row = 0; row < size; row++)
            for (var col = 0; col < size; col++)
            {
                int white = 0, ink = 0;
                for (var sy = 0; sy < Samples; sy++)
                for (var sx = 0; sx < Samples; sx++)
                {
                    var x = (col + (sx + .5) / Samples) / size * 2 - 1;
                    var y = 1 - (row + (sy + .5) / Samples) / size * 2; // Up is +y.
                    var d = Distance(coat, x, y);
                    if (d <= 0) white++;
                    else if (d <= Rim) ink++;
                }
                pixels[row * size + col] = Blend(white, ink);
            }
            return pixels;
        }

        /// <summary>How far a point (-1 to 1 each way, y up) is outside the coat's shape; below 0 inside.</summary>
        public static double Distance(Coat coat, double x, double y)
        {
            const double r = .78; // The shapes' size, leaving room for the rim.
            var ax = Math.Abs(x);
            var ay = Math.Abs(y);
            switch (coat)
            {
                case Coat.Red: // A triangle pointing up.
                    return Math.Max((Math.Sqrt(3) * ax + y) / 2 - .31, -(y + .55));
                case Coat.Blue:
                    return Math.Max(ax, ay) - .64;
                case Coat.Green:
                    return Math.Sqrt(x * x + y * y) - .5; // A dot, well inside the square.
                case Coat.Yellow:
                    return Math.Min(Math.Max(ax - r, ay - r * .34), Math.Max(ax - r * .34, ay - r));
                case Coat.Purple:
                    return (ax + ay) / Math.Sqrt(2) - .52;
                case Coat.Orange: // Five blunt points, one up: the nearest edge of the fifth it is in.
                    var turn = Math.Atan2(x, y);
                    var fifth = Math.Abs(turn - Math.Round(turn / Fifth) * Fifth);
                    var far = Math.Sqrt(x * x + y * y);
                    return Math.Max(far * Math.Cos(StarEdge - fifth) - .84 * Math.Cos(StarEdge), far - .72);
                case Coat.Pink: // Two circles and the lines that touch them, down to a blunt point.
                    var up = y - .12;
                    return (ax - .608) * .6 + (up + .016) * .8 > 0
                        ? Math.Sqrt((ax - .32) * (ax - .32) + (up - .2) * (up - .2)) - .36
                        : Math.Max(ax * .8 - up * .6 - .496, -y - .64);
                case Coat.Navy: // The plus, turned by an eighth.
                    double u = (ax + ay) / Math.Sqrt(2), v = Math.Abs(ax - ay) / Math.Sqrt(2);
                    return Math.Max(u - r, v - r * .3);
                case Coat.White:
                    return Math.Max(ax - r, ay - .3);
                default:
                    throw new ArgumentOutOfRangeException(nameof(coat));
            }
        }

        // The samples' colors averaged: white, the dark rim, or clear.
        private static uint Blend(int white, int ink)
        {
            var covered = white + ink;
            if (covered == 0) return 0;
            uint Channel(int shift) => (uint)Math.Round(((White >> shift & 255) * white + (Ink >> shift & 255) * ink) / (double)covered);
            var alpha = (uint)Math.Round(255.0 * covered / (Samples * Samples));
            return Channel(24) << 24 | Channel(16) << 16 | Channel(8) << 8 | alpha;
        }
    }
}
