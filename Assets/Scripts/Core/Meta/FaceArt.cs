using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// Placeholder breed faces drawn from code until the real art exists: a round sticker with a
    /// white rim, the breed's fur and markings, eyes, nose and whiskers, in each <see cref="Mood"/>,
    /// with the accessory the cats wear over it (<see cref="AccessoryArt"/>).
    /// Engine-free, so tests can check it; the game turns the pixels into a texture.
    /// </summary>
    public static class FaceArt
    {
        private const int Samples = 3; // Per axis: 9 samples per pixel smooth the edges.

        /// <summary>
        /// The face of a breed, <paramref name="size"/> x <paramref name="size"/> pixels, rows top to
        /// bottom, each pixel 0xRRGGBBAA. Outside the sticker the pixels are fully transparent, but for a hat.
        /// </summary>
        public static uint[] Pixels(Breed breed, int size, Mood mood = Mood.Normal, Accessory worn = Accessory.None)
        {
            if (size < 8) throw new ArgumentOutOfRangeException(nameof(size), "A face is at least 8 pixels wide.");
            var look = FaceLooks.Of(breed.Id);
            var pixels = new uint[size * size];
            for (var row = 0; row < size; row++)
            for (var col = 0; col < size; col++)
            {
                double r = 0, g = 0, b = 0, a = 0;
                for (var sy = 0; sy < Samples; sy++)
                for (var sx = 0; sx < Samples; sx++)
                {
                    var x = ((col + (sx + .5) / Samples) / size) * 2 - 1;
                    var y = 1 - ((row + (sy + .5) / Samples) / size) * 2;
                    var c = AccessoryArt.Sample(worn, x, y) ?? Sample(look, mood, x, y);
                    if (c == null) continue;
                    r += c.Value.R;
                    g += c.Value.G;
                    b += c.Value.B;
                    a += 1;
                }
                pixels[row * size + col] = a == 0 ? 0u : Pack(r / a, g / a, b / a, a / (Samples * Samples));
            }
            return pixels;
        }

        // The face at (x, y), both in [-1, 1] with y up; null outside the sticker.
        private static Rgb? Sample(FaceLook look, Mood mood, double x, double y)
        {
            var d = Math.Sqrt(x * x + y * y);
            if (d > 1) return null;
            if (d > .88) return Rgb.White;
            if (d > .86) return Rgb.Rim; // Keeps pale fur apart from the white rim.
            var eye = FaceEyes.Eye(look, mood, x, y);
            if (eye != null) return eye;
            if (Sq(x / .11) + Sq((y + .2) / .07) < 1) return look.Nose;
            if (mood == Mood.Grumpy ? InFrown(x, y) : InMouth(x, y)) return look.LineAt(x, y);
            if (InWhisker(x, y)) return look.Whiskers;
            var fur = look.Fur(x, y);
            return mood == Mood.Happy && InBlush(x, y) ? Rgb.Mix(fur, Blush, .55) : fur;
        }

        private static readonly Rgb Blush = new Rgb(0xff6f91);

        // Rosy cheeks under the eyes.
        private static bool InBlush(double x, double y) => Sq((Math.Abs(x) - .56) / .13) + Sq((y + .08) / .08) < 1;

        // A grumpy downturned mouth: the top of an arc under the nose.
        private static bool InFrown(double x, double y) =>
            y > -.4 && Math.Abs(Math.Sqrt(x * x + Sq(y + .46)) - .12) < .025;

        // A small "w" under the nose.
        private static bool InMouth(double x, double y)
        {
            var dx = Math.Abs(x) - .09;
            var arc = Math.Sqrt(dx * dx + Sq(y + .3));
            return y < -.28 && Math.Abs(arc - .09) < .025;
        }

        // Three whiskers on each side, fanning out from the muzzle.
        private static bool InWhisker(double x, double y)
        {
            var ax = Math.Abs(x);
            if (ax < .3 || ax > .8) return false;
            for (var i = -1; i <= 1; i++)
            {
                var line = -.24 + i * .09 + (ax - .3) * i * .25;
                if (Math.Abs(y - line) < .014) return true;
            }
            return false;
        }

        private static double Sq(double v) => v * v;

        private static uint Pack(double r, double g, double b, double a) =>
            (Byte(r) << 24) | (Byte(g) << 16) | (Byte(b) << 8) | Byte(a * 255);

        private static uint Byte(double v) => (uint)Math.Max(0, Math.Min(255, Math.Round(v)));
    }
}
