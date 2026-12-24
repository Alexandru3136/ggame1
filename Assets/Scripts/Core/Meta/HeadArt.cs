using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// What is drawn over a cat ball on the board. The ball itself is the head: most of it stays bare, so its
    /// color, which decides play, reads at a glance. On top go the breed's eyes in a white edge, its nose and a
    /// muzzle in its fur, whiskers, and the accessory. The round sticker of <see cref="FaceArt"/>, all fur, is
    /// for the menus. Engine-free, so tests can check it; the game turns the pixels into a texture.
    /// </summary>
    public static class HeadArt
    {
        /// <summary>Half the picture's width in ball radii: past the ball's edge, for ears and hats.</summary>
        public const double Reach = 1.3;

        private const int Samples = 3; // Per axis, on edges only: 9 samples smooth them.
        private const double Scale = .93; // The features against FaceArt's, a little in from the ball's edge.
        private static readonly Rgb Pink = new Rgb(0xff9ab3);

        /// <summary>
        /// The head's features, <paramref name="size"/> x <paramref name="size"/> pixels, rows top to bottom, each
        /// pixel 0xRRGGBBAA, clear where the ball shows. <paramref name="shell"/> is the ball's color, 0xRRGGBB.
        /// With <paramref name="ears"/>, two flat ears are drawn too, for the small balls that carry none.
        /// </summary>
        public static uint[] Pixels(Breed breed, int size, int shell, Mood mood = Mood.Normal, Accessory worn = Accessory.None, bool ears = false)
        {
            if (size < 8) throw new ArgumentOutOfRangeException(nameof(size), "A head is at least 8 pixels wide.");
            var head = new Head(FaceLooks.Of(breed.Id), new Rgb(shell), mood, worn, ears);
            var middle = new Rgb?[size, size];
            for (var row = 0; row < size; row++)
            for (var col = 0; col < size; col++)
                middle[row, col] = head.At(At(col, .5, size), -At(row, .5, size));
            var pixels = new uint[size * size];
            for (var row = 0; row < size; row++)
            for (var col = 0; col < size; col++)
                pixels[row * size + col] = OnEdge(middle, row, col, size) ? Smooth(head, row, col, size)
                    : middle[row, col] is Rgb c ? Pack(c.R, c.G, c.B, 255) : 0u;
            return pixels;
        }

        private static double At(int pixel, double part, int size) => ((pixel + part) / size * 2 - 1) * Reach;

        // Whether a pixel differs from one beside it: only those need more than one sample.
        private static bool OnEdge(Rgb?[,] middle, int row, int col, int size)
        {
            for (var r = Math.Max(0, row - 1); r <= Math.Min(size - 1, row + 1); r++)
            for (var c = Math.Max(0, col - 1); c <= Math.Min(size - 1, col + 1); c++)
                if (!Same(middle[r, c], middle[row, col])) return true;
            return false;
        }

        private static bool Same(Rgb? a, Rgb? b) =>
            a.HasValue == b.HasValue && (!a.HasValue || a.Value.R == b.Value.R && a.Value.G == b.Value.G && a.Value.B == b.Value.B);

        private static uint Smooth(Head head, int row, int col, int size)
        {
            int r = 0, g = 0, b = 0, n = 0;
            for (var sy = 0; sy < Samples; sy++)
            for (var sx = 0; sx < Samples; sx++)
            {
                if (!(head.At(At(col, (sx + .5) / Samples, size), -At(row, (sy + .5) / Samples, size)) is Rgb c)) continue;
                r += c.R;
                g += c.G;
                b += c.B;
                n++;
            }
            return n == 0 ? 0u : Pack(r / n, g / n, b / n, n * 255 / (Samples * Samples));
        }

        private static uint Pack(int r, int g, int b, int a) => (uint)r << 24 | (uint)g << 16 | (uint)b << 8 | (uint)a;

        private static double Sq(double v) => v * v;

        private readonly struct Head
        {
            private readonly FaceLook look;
            private readonly Rgb shell;
            private readonly Mood mood;
            private readonly Accessory worn;
            private readonly bool ears;

            public Head(FaceLook look, Rgb shell, Mood mood, Accessory worn, bool ears)
            {
                this.look = look;
                this.shell = shell;
                this.mood = mood;
                this.worn = worn;
                this.ears = ears;
            }

            // The color at (x, y) in ball radii, y up; null where the ball, or what is behind it, shows.
            public Rgb? At(double x, double y)
            {
                double fx = x / Scale, fy = y / Scale;
                if (Math.Abs(fx) <= 1 && Math.Abs(fy) <= 1 && AccessoryArt.Sample(worn, fx, fy) is Rgb over) return over;
                if (x * x + y * y > 1) return ears ? Ear(x, y) : null;
                return Eye(fx, fy) ?? Muzzle(fx, fy) ?? Whisker(fx, fy) ?? Blush(fx, fy);
            }

            private Rgb? Eye(double x, double y)
            {
                var ax = Math.Abs(x) - .36;
                var closed = mood == Mood.Happy || mood == Mood.Sleepy || look.EyeOpen < .3 && mood != Mood.Grumpy;
                var eye = FaceEyes.Eye(look, mood, x, y);
                if (closed) return eye == null ? (Rgb?)null : Dark(shell) ? Rgb.White : Rgb.Ink;
                if (Sq(ax / .245) + Sq((y - .12) / (.255 * Math.Max(.9, look.EyeOpen))) >= 1) return null;
                if (mood == Mood.Grumpy && y > .14 + ax * .45) return Rgb.Mix(shell, Rgb.Ink, y > .17 + ax * .45 ? .35 : .85); // The lid.
                return eye ?? Rgb.White;
            }

            private Rgb? Muzzle(double x, double y)
            {
                if (Sq(x / .12) + Sq((y + .2) / .08) < 1) return look.Nose;
                var edge = Sq(x / .5) + Sq((y + .36) / .3);
                if (edge >= 1) return null;
                var mouth = mood == Mood.Grumpy
                    ? y > -.42 && Math.Abs(Math.Sqrt(x * x + Sq(y + .5)) - .13) < .03
                    : y < -.28 && Math.Abs(Math.Sqrt(Sq(Math.Abs(x) - .1) + Sq(y + .31)) - .1) < .03;
                return mouth ? look.LineAt(x, y) : edge > .86 ? Rgb.White : look.Fur(x, y);
            }

            private static Rgb? Whisker(double x, double y)
            {
                var ax = Math.Abs(x);
                if (ax < .5 || ax > .86) return null;
                for (var i = -1; i <= 1; i++)
                    if (Math.Abs(y + .24 - i * (.11 + (ax - .5) * .22)) < .02) return Rgb.White;
                return null;
            }

            // Rosy cheeks on a happy cat; a breed that always smiles shows its mood by them.
            private Rgb? Blush(double x, double y) =>
                mood == Mood.Happy && Sq((Math.Abs(x) - .66) / .14) + Sq((y + .02) / .08) < 1 ? Rgb.Mix(shell, new Rgb(0xff6f91), .6) : (Rgb?)null;

            private Rgb? Ear(double x, double y)
            {
                if (y < .55 || y > 1.24) return null;
                var up = (y - .55) / .69;
                double off = Math.Abs(Math.Abs(x) - .62 - .1 * up), half = .36 * (1 - up);
                return off < half * .5 && y < 1.06 ? Pink : off < half ? shell : (Rgb?)null;
            }

            private static bool Dark(Rgb c) => .3 * c.R + .59 * c.G + .11 * c.B < 75;
        }
    }
}
