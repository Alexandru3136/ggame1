using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// The small icon of the game's Android notifications: a white cat head (ears, eyes and nose cut
    /// out) on transparent. Android draws a small icon from its alpha alone, so a colored icon such as
    /// the app's shows as a white square. Engine-free, so tests can check it; the build makes it a
    /// texture (CatConveyor.EditorTools.CiNotifications).
    /// </summary>
    public static class ReminderIconArt
    {
        /// <summary>The icon's Android resource name, which the build registers and the notifications use.</summary>
        public const string AndroidName = "reminder_icon";

        private const int Samples = 4;

        /// <summary><paramref name="size"/> x <paramref name="size"/> pixels, rows top to bottom, each 0xRRGGBBAA.</summary>
        public static uint[] Pixels(int size)
        {
            if (size < 8) throw new ArgumentOutOfRangeException(nameof(size), "The icon is at least 8 pixels wide.");
            var pixels = new uint[size * size];
            for (var row = 0; row < size; row++)
            for (var col = 0; col < size; col++)
            {
                var covered = 0;
                for (var sy = 0; sy < Samples; sy++)
                for (var sx = 0; sx < Samples; sx++)
                {
                    var x = ((col + (sx + .5) / Samples) / size) * 2 - 1;
                    var y = 1 - ((row + (sy + .5) / Samples) / size) * 2;
                    if (Inside(x, y)) covered++;
                }
                var alpha = (uint)Math.Round(255.0 * covered / (Samples * Samples));
                pixels[row * size + col] = 0xFFFFFF00u | alpha;
            }
            return pixels;
        }

        // The head at (x, y), both in [-1, 1] with y up; the face is mirrored, so only |x| matters.
        private static bool Inside(double x, double y)
        {
            x = Math.Abs(x);
            var head = Sq(x / .8) + Sq((y + .14) / .66) < 1;
            var ear = InTriangle(x, y, .2, .44, .62, .88, .8, .06);
            var eye = Sq((x - .3) / .11) + Sq((y + .06) / .15) < 1;
            var nose = Sq(x / .1) + Sq((y + .34) / .065) < 1;
            return (head || ear) && !eye && !nose;
        }

        private static bool InTriangle(double x, double y, double ax, double ay, double bx, double by, double cx, double cy)
        {
            double Side(double px, double py, double qx, double qy) => (x - qx) * (py - qy) - (px - qx) * (y - qy);
            var d1 = Side(ax, ay, bx, by);
            var d2 = Side(bx, by, cx, cy);
            var d3 = Side(cx, cy, ax, ay);
            return !((d1 < 0 || d2 < 0 || d3 < 0) && (d1 > 0 || d2 > 0 || d3 > 0));
        }

        private static double Sq(double v) => v * v;
    }
}
