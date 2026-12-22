using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// The accessories drawn over a face by <see cref="FaceArt"/>, in the same flat style, with a dark
    /// outline so they read on any fur: a bow and a flower on the head's corners, glasses around the
    /// eyes, a bow tie on the chin, a party hat and a crown on top; the festival's striped scarf under
    /// the chin and woolly hat on top. Hats rise past the sticker's edge.
    /// Coordinates are the face's: x and y in [-1, 1], y up, the eyes at y = .12, 0.36 apart.
    /// </summary>
    internal static class AccessoryArt
    {
        private const double Edge = .032; // The outline's width.
        private static readonly Rgb Outline = new Rgb(0x2a1f4b);
        private static readonly Rgb Pink = new Rgb(0xff6fb5), PinkDark = new Rgb(0xc83f8a);
        private static readonly Rgb Red = new Rgb(0xff4a5a), RedDark = new Rgb(0xb81f2d);
        private static readonly Rgb Gold = new Rgb(0xffcf2e), GoldDark = new Rgb(0xe09a00);
        private static readonly Rgb Sky = new Rgb(0x4fb3ff), Petal = new Rgb(0xffa8d6), Frame = new Rgb(0x2a2235);
        private static readonly Rgb Snow = new Rgb(0xfdf6ff), Wool = new Rgb(0x3f8cff), WoolDark = new Rgb(0x2a63c8);

        /// <summary>The accessory's color at (x, y), its outline included, or null where it does not cover the face.</summary>
        public static Rgb? Sample(Accessory accessory, double x, double y)
        {
            if (accessory == Accessory.None) return null;
            var fill = Fill(accessory, x, y);
            if (fill != null || accessory == Accessory.Glasses) return fill; // The frames are dark already.
            for (var i = 0; i < 8; i++)
            {
                var angle = i * Math.PI / 4;
                if (Fill(accessory, x + Edge * Math.Cos(angle), y + Edge * Math.Sin(angle)) != null) return Outline;
            }
            return null;
        }

        private static Rgb? Fill(Accessory accessory, double x, double y)
        {
            switch (accessory)
            {
                case Accessory.Bow: return Bow(x, y, .5, .66, 1, Pink, PinkDark);
                case Accessory.BowTie: return Bow(x, y, 0, -.76, .85, Red, RedDark);
                case Accessory.Flower: return Flower(x + .5, y - .62);
                case Accessory.Glasses: return Glasses(x, y);
                case Accessory.PartyHat: return PartyHat(x, y);
                case Accessory.Crown: return Crown(x, y);
                case Accessory.Scarf: return Scarf(x, y);
                case Accessory.WoollyHat: return WoollyHat(x, y);
                default: return null;
            }
        }

        // Two lobes widening out from a round knot, darker at their tips.
        private static Rgb? Bow(double x, double y, double cx, double cy, double scale, Rgb main, Rgb dark)
        {
            var (u, v) = ((x - cx) / scale, (y - cy) / scale);
            if (u * u + v * v < .06 * .06) return dark;
            var au = Math.Abs(u);
            if (au > .27 || Math.Abs(v) > .05 + .5 * au) return null;
            return au > .22 ? dark : main;
        }

        // Five round petals around a yellow middle.
        private static Rgb? Flower(double u, double v)
        {
            var r = Math.Sqrt(u * u + v * v);
            if (r < .075) return Gold;
            var petals = .23 * (.6 + .4 * Math.Abs(Math.Cos(2.5 * Math.Atan2(v, u))));
            return r < petals ? Petal : (Rgb?)null;
        }

        // Round frames around both eyes, a bridge and the arms out to the sides; the eyes show through.
        private static Rgb? Glasses(double x, double y)
        {
            var ax = Math.Abs(x);
            var ring = Math.Sqrt(Sq(ax - .36) + Sq(y - .12));
            if (Math.Abs(ring - .24) < .035) return Frame;
            if (ax < .13 && Math.Abs(y - .2) < .025) return Frame;
            return ax > .58 && ax < .86 && Math.Abs(y - .16) < .025 ? Frame : (Rgb?)null;
        }

        // A striped cone on top of the head with a red pompom.
        private static Rgb? PartyHat(double x, double y)
        {
            const double Base = .42, Tip = .9, Half = .34;
            if (x * x + Sq(y - .9) < .075 * .075) return Red;
            if (y < Base || y > Tip || Math.Abs(x) > Half * (Tip - y) / (Tip - Base)) return null;
            return Math.Floor((y + .6 * x) / .09) % 2 == 0 ? Sky : Gold;
        }

        // A gold band with three gems and three points, each with a ball.
        private static Rgb? Crown(double x, double y)
        {
            for (var i = -1; i <= 1; i++)
            {
                var cx = i * .26;
                if (Sq(x - cx) + Sq(y - .58) < .045 * .045) return i == 0 ? Sky : Red;
                if (Sq(x - cx) + Sq(y - .9) < .045 * .045) return Gold;
                if (y >= .64 && y <= .9 && Math.Abs(x - cx) < .12 * (.9 - y) / .26) return Gold;
            }
            if (Math.Abs(x) > .37 || y < .5 || y > .66) return null;
            return y < .54 ? GoldDark : Gold;
        }

        // A red scarf with white stripes, wrapped under the chin, one end hanging down on the right.
        private static Rgb? Scarf(double x, double y)
        {
            var middle = -.68 + .22 * x * x;
            if (Math.Abs(x) < .78 && Math.Abs(y - middle) < .11) return Math.Floor((x + 1) / .13) % 3 == 2 ? Snow : Red;
            if (x > .26 && x < .5 && y < middle && y > -1) return Math.Floor((y + 1) / .1) % 3 == 1 ? Snow : Red;
            return null;
        }

        // A blue knitted dome over the head, ribbed, with a white cuff and a white pompom.
        private static Rgb? WoollyHat(double x, double y)
        {
            if (x * x + Sq(y - .86) < .11 * .11) return Snow;
            if (Math.Abs(x) < .66 && y >= .44 && y < .58) return Snow;
            if (y < .58 || Sq(x / .62) + Sq((y - .58) / .3) > 1) return null;
            return Math.Abs(x * 10 % 2) < .35 ? WoolDark : Wool;
        }

        private static double Sq(double v) => v * v;
    }
}
