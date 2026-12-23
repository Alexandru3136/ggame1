using System;

namespace CatConveyor.Core
{
    internal static partial class AccessoryArt
    {
        private static readonly Rgb Collar = new Rgb(0x2fb5a8), CollarDark = new Rgb(0x1f8278);
        private static readonly Rgb Pad = new Rgb(0xff5a8a), PadDark = new Rgb(0xb8325c), Band = new Rgb(0x4a4468);
        private static readonly Rgb Glow = new Rgb(0xfff2a8);

        // A teal collar under the chin with a round gold bell in the middle.
        private static Rgb? Bell(double x, double y)
        {
            var (u, v) = (x, y + .74);
            if (u * u + v * v < .17 * .17)
            {
                if (u * u + Sq(v + .06) < .04 * .04 || Math.Abs(u) < .018 && v < -.06) return Frame; // The hole and the slit under it.
                return Math.Abs(v - .03) < .022 ? GoldDark : Gold;
            }
            var middle = -.7 + .22 * x * x;
            if (Math.Abs(x) > .76 || Math.Abs(y - middle) > .08) return null;
            return y < middle - .045 ? CollarDark : Collar;
        }

        // A dark band over the head and a round pink pad on each side.
        private static Rgb? Headphones(double x, double y)
        {
            var ax = Math.Abs(x);
            var pad = Sq((ax - .84) / .13) + Sq((y - .1) / .25);
            if (pad < 1) return pad < .35 ? PadDark : Pad;
            var ring = Math.Sqrt(Sq(x / .86) + Sq((y - .1) / .74));
            return y > .1 && Math.Abs(ring - 1) < .065 ? Band : (Rgb?)null;
        }

        // A gold ring floating over the head, seen from a little below, lighter along its front.
        private static Rgb? Halo(double x, double y)
        {
            var ring = Math.Sqrt(Sq(x / .5) + Sq((y - .76) / .17));
            if (ring < .7 || ring > 1.12) return null;
            return y < .7 && ring < 1 ? Glow : Gold;
        }

        // Five gold leaves up each side of the head, open at the top, on a thin stem.
        private static Rgb? Laurel(double x, double y)
        {
            var ax = Math.Abs(x);
            for (var i = 0; i < 5; i++)
            {
                var angle = (12 + 15.5 * i) * Math.PI / 180; // Up the side from the cheek; 90 would be the top.
                var (cx, cy) = (.8 * Math.Cos(angle), .06 + .74 * Math.Sin(angle));
                var lean = angle + Math.PI / 2 - .5; // Along the stem, tips turned outward.
                var (u, v) = (ax - cx, y - cy);
                var along = u * Math.Cos(lean) + v * Math.Sin(lean);
                var across = -u * Math.Sin(lean) + v * Math.Cos(lean);
                if (Sq(along / .16) + Sq(across / .075) < 1) return Math.Abs(across) < .014 ? GoldDark : Gold;
            }
            var stem = Math.Sqrt(Sq(ax / .8) + Sq((y - .06) / .74));
            return y > .1 && ax > .16 && Math.Abs(stem - 1) < .025 ? GoldDark : (Rgb?)null;
        }
    }
}
