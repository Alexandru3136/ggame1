using System;

namespace CatConveyor.Core.Tests
{
    public enum Vision { Normal, Deuteranopia, Protanopia, Tritanopia }

    /// <summary>
    /// How a color looks with a color vision deficiency (Machado, Oliveira and Fernandes 2009,
    /// full severity, applied in linear sRGB) and how far apart two colors look (CIEDE2000).
    /// </summary>
    internal static class ColorVision
    {
        private static readonly double[][] Deutan =
        {
            new[] { 0.367322, 0.860646, -0.227968 }, new[] { 0.280085, 0.672501, 0.047413 }, new[] { -0.011820, 0.042940, 0.968881 },
        };
        private static readonly double[][] Protan =
        {
            new[] { 0.152286, 1.052583, -0.204868 }, new[] { 0.114503, 0.786281, 0.099216 }, new[] { -0.003882, -0.048116, 1.051998 },
        };
        private static readonly double[][] Tritan =
        {
            new[] { 1.255528, -0.076749, -0.178779 }, new[] { -0.078411, 0.930809, 0.147602 }, new[] { 0.004733, 0.691367, 0.303900 },
        };

        /// <summary>How far apart two 0xRRGGBB colors look with <paramref name="vision"/>, in CIEDE2000 units.</summary>
        public static double Difference(int a, int b, Vision vision) => DeltaE2000(Lab(Seen(a, vision)), Lab(Seen(b, vision)));

        /// <summary>The linear RGB a person with <paramref name="vision"/> perceives for a 0xRRGGBB color.</summary>
        public static double[] Seen(int rgb, Vision vision)
        {
            var c = new[] { Linear(rgb >> 16 & 255), Linear(rgb >> 8 & 255), Linear(rgb & 255) };
            var m = vision == Vision.Deuteranopia ? Deutan : vision == Vision.Protanopia ? Protan : vision == Vision.Tritanopia ? Tritan : null;
            if (m == null) return c;
            var seen = new double[3];
            for (var i = 0; i < 3; i++) seen[i] = Math.Max(0, Math.Min(1, m[i][0] * c[0] + m[i][1] * c[1] + m[i][2] * c[2]));
            return seen;
        }

        /// <summary>CIE L*a*b* (D65) of a linear RGB color.</summary>
        public static double[] Lab(double[] rgb)
        {
            double r = rgb[0], g = rgb[1], b = rgb[2];
            var x = F((0.4124564 * r + 0.3575761 * g + 0.1804375 * b) / 0.95047);
            var y = F(0.2126729 * r + 0.7151522 * g + 0.0721750 * b);
            var z = F((0.0193339 * r + 0.1191920 * g + 0.9503041 * b) / 1.08883);
            return new[] { 116 * y - 16, 500 * (x - y), 200 * (y - z) };
        }

        /// <summary>CIEDE2000 (Sharma, Wu and Dalal 2005).</summary>
        public static double DeltaE2000(double[] lab1, double[] lab2)
        {
            double l1 = lab1[0], a1 = lab1[1], b1 = lab1[2], l2 = lab2[0], a2 = lab2[1], b2 = lab2[2];
            var cMean = (Hypot(a1, b1) + Hypot(a2, b2)) / 2;
            var g = .5 * (1 - Math.Sqrt(Pow7(cMean) / (Pow7(cMean) + Pow7(25))));
            double a1p = (1 + g) * a1, a2p = (1 + g) * a2;
            double c1 = Hypot(a1p, b1), c2 = Hypot(a2p, b2);
            double h1 = Hue(b1, a1p), h2 = Hue(b2, a2p);
            var dh = c1 * c2 == 0 ? 0 : h2 - h1 > 180 ? h2 - h1 - 360 : h2 - h1 < -180 ? h2 - h1 + 360 : h2 - h1;
            var dH = 2 * Math.Sqrt(c1 * c2) * Math.Sin(Rad(dh / 2));
            double lMean = (l1 + l2) / 2, cpMean = (c1 + c2) / 2;
            var hMean = c1 * c2 == 0 ? h1 + h2 : Math.Abs(h1 - h2) <= 180 ? (h1 + h2) / 2 : h1 + h2 < 360 ? (h1 + h2 + 360) / 2 : (h1 + h2 - 360) / 2;
            var t = 1 - .17 * Math.Cos(Rad(hMean - 30)) + .24 * Math.Cos(Rad(2 * hMean)) + .32 * Math.Cos(Rad(3 * hMean + 6)) - .20 * Math.Cos(Rad(4 * hMean - 63));
            var rt = -Math.Sin(Rad(60 * Math.Exp(-Math.Pow((hMean - 275) / 25, 2)))) * 2 * Math.Sqrt(Pow7(cpMean) / (Pow7(cpMean) + Pow7(25)));
            var sl = 1 + .015 * Math.Pow(lMean - 50, 2) / Math.Sqrt(20 + Math.Pow(lMean - 50, 2));
            double sc = 1 + .045 * cpMean, sh = 1 + .015 * cpMean * t;
            double dl = (l2 - l1) / sl, dc = (c2 - c1) / sc, dhs = dH / sh;
            return Math.Sqrt(dl * dl + dc * dc + dhs * dhs + rt * dc * dhs);
        }

        private static double Linear(int channel)
        {
            var c = channel / 255.0;
            return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        private static double F(double t) => t > 216.0 / 24389 ? Math.Pow(t, 1.0 / 3) : (24389.0 / 27 * t + 16) / 116;

        private static double Hue(double b, double a) => (Math.Atan2(b, a) * 180 / Math.PI + 360) % 360;

        private static double Hypot(double a, double b) => Math.Sqrt(a * a + b * b);

        private static double Pow7(double v) => Math.Pow(v, 7);

        private static double Rad(double degrees) => degrees * Math.PI / 180;
    }
}
