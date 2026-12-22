using System;

namespace CatConveyor.Core
{
    internal static partial class AccessoryArt
    {
        private static readonly Rgb Maple = new Rgb(0xf2552c), MapleDark = new Rgb(0xb3321a);
        private static readonly Rgb Witch = new Rgb(0x8059d8), WitchDark = new Rgb(0x5a3aa8);

        // An orange leaf of five pointed lobes on the head's right corner, with darker veins and a stem.
        private static Rgb? MapleLeaf(double u, double v)
        {
            if (Math.Abs(u + .5 * v) < .022 && v < -.04 && v > -.3) return MapleDark; // The stem, leaning left.
            var r = Math.Sqrt(u * u + v * v);
            var turn = (Math.Atan2(v, u) - Math.PI / 2) / (2 * Math.PI / 5); // In lobes, 0 at the top one.
            var off = Math.Abs(turn - Math.Round(turn)); // 0 down a lobe's middle, .5 between two.
            if (r > .29 * (1 - 1.1 * off)) return null;
            return off < .025 && r > .04 ? MapleDark : Maple;
        }

        // A tall violet cone whose tip bends to the right, an orange band with a gold buckle, and a wide brim.
        private static Rgb? WitchHat(double x, double y)
        {
            if (Sq(x / .86) + Sq((y - .44) / .09) < 1) return WitchDark;
            if (y < .44 || y > .99) return null;
            var t = (y - .44) / .55;
            var middle = .22 * t * t;
            var half = .32 * (1 - t) + .02;
            if (Math.Abs(x - middle) > half) return null;
            if (y > .48 && y < .6) return Math.Abs(x - middle) < .08 && Math.Abs(y - .54) < .045 ? Gold : Maple;
            return Witch;
        }
    }
}
