using System;

namespace CatConveyor.Core
{
    internal readonly struct Rgb
    {
        public Rgb(int hex)
        {
            R = hex >> 16 & 255;
            G = hex >> 8 & 255;
            B = hex & 255;
        }

        public int R { get; }
        public int G { get; }
        public int B { get; }

        public static readonly Rgb White = new Rgb(0xffffff), Ink = new Rgb(0x1d1b26), Rim = new Rgb(0xc9cdd8);

        /// <summary>From <paramref name="a"/> (t = 0) to <paramref name="b"/> (t = 1).</summary>
        public static Rgb Mix(Rgb a, Rgb b, double t) => new Rgb(
            (int)(a.R + (b.R - a.R) * t) << 16 | (int)(a.G + (b.G - a.G) * t) << 8 | (int)(a.B + (b.B - a.B) * t));
    }

    /// <summary>How one breed's placeholder face looks: fur (by position), eye color and shape.</summary>
    internal sealed class FaceLook
    {
        public Func<double, double, Rgb> Fur { get; set; }
        public Rgb Eyes { get; set; } = new Rgb(0x8bd450);
        public Rgb Nose { get; set; } = new Rgb(0xff8fa3);
        public Rgb Whiskers { get; set; } = new Rgb(0x6b6f7d);

        /// <summary>The color of mouth and closed-eye lines at (x, y): dark on pale fur, light on dark fur.</summary>
        public Rgb LineAt(double x, double y)
        {
            var fur = Fur(x, y);
            return .3 * fur.R + .59 * fur.G + .11 * fur.B < 90 ? new Rgb(0xd8d8e2) : Rgb.Ink;
        }
        /// <summary>1 is a round eye, more is bigger; under .3 the eyes are closed happy arcs.</summary>
        public double EyeOpen { get; set; } = 1;
    }

    /// <summary>The 17 launch breeds as code-drawn looks, told apart by fur, markings and eyes.</summary>
    internal static class FaceLooks
    {
        private static readonly Rgb Snow = new Rgb(0xf7f4ef), Coal = new Rgb(0x2a2a33), Blue = new Rgb(0x8d9bb0);
        private static readonly Rgb Copper = new Rgb(0xf0a02a), Sky = new Rgb(0x5cb8ff), DarkNose = new Rgb(0x4a4652);

        public static FaceLook Of(string breedId)
        {
            switch (breedId)
            {
                case "ginger": return Look(Tabby(new Rgb(0xf39a3c), new Rgb(0xc8641d)));
                case "british": return Look(Muzzle(Blue, new Rgb(0xa9b5c6)), Copper);
                case "black": return Dark(Solid(Coal), new Rgb(0xd8e04a));
                case "white": return Look(Solid(Snow), Sky);
                case "chocolate": return Look(Muzzle(new Rgb(0x7a4a2e), new Rgb(0x9a6644)), new Rgb(0xf2c14e), DarkNose);
                case "persian": return Look(Muzzle(new Rgb(0xe9955a), new Rgb(0xf6d2b0)), Copper, eyeOpen: .8);
                case "russian": return Look(Solid(new Rgb(0x9fb0c4)), new Rgb(0x3fd17a));
                case "tuxedo": return Dark(Tuxedo(Coal, Snow), new Rgb(0x9be35a), pinkNose: true);
                case "siamese": return Look(Mask(new Rgb(0xf3e6cf), new Rgb(0x5a3d2e), .5), Sky, DarkNose);
                case "bengal": return Look(Spots(new Rgb(0xe8b04a), new Rgb(0x6b4321)), new Rgb(0x9be35a));
                case "calico": return Look(Calico(Snow, new Rgb(0xf08a2e), Coal), new Rgb(0xf2c14e));
                case "scottish": return Look(Tabby(new Rgb(0xc4c9d2), new Rgb(0x7d8494)), Copper, eyeOpen: 1.2);
                case "bombay": return Dark(Gloss(new Rgb(0x16161c)), Copper, eyeOpen: 1.15);
                case "ragdoll": return Look(Mask(Snow, new Rgb(0x8a6a58), .38), new Rgb(0x2f8cff));
                case "abyssinian": return Look(Ticked(new Rgb(0xc8763a), new Rgb(0x8f4a22)), new Rgb(0xf2c14e));
                case "maneki": return Look(Maneki(new Rgb(0xf5c542), new Rgb(0xe8423a)), Copper, eyeOpen: 0);
                case "galaxy": return Dark(Galaxy(new Rgb(0x2b1d5c), new Rgb(0x7a3ce0)), new Rgb(0x5ff2ff), pinkNose: true);
                default: throw new ArgumentException($"No face for breed '{breedId}'.", nameof(breedId));
            }
        }

        private static FaceLook Look(Func<double, double, Rgb> fur, Rgb? eyes = null, Rgb? nose = null, double eyeOpen = 1) =>
            new FaceLook { Fur = fur, Eyes = eyes ?? new FaceLook().Eyes, Nose = nose ?? new FaceLook().Nose, EyeOpen = eyeOpen };

        private static FaceLook Dark(Func<double, double, Rgb> fur, Rgb eyes, bool pinkNose = false, double eyeOpen = 1)
        {
            var look = Look(fur, eyes, pinkNose ? (Rgb?)null : DarkNose, eyeOpen);
            look.Whiskers = new Rgb(0xe8e8f0);
            return look;
        }

        private static Func<double, double, Rgb> Solid(Rgb c) => (x, y) => c;

        private static Func<double, double, Rgb> Muzzle(Rgb fur, Rgb muzzle) =>
            (x, y) => InMuzzle(x, y) ? muzzle : fur;

        // An "M" of forehead stripes and two cheek stripes on each side.
        private static Func<double, double, Rgb> Tabby(Rgb fur, Rgb stripe) => (x, y) =>
        {
            var ax = Math.Abs(x);
            var forehead = y > .42 && (ax < .05 || Math.Abs(ax - .2) < .045) && y < .8 - ax;
            var cheek = ax > .62 && (Math.Abs(y + .05) < .04 || Math.Abs(y - .1) < .04);
            return forehead || cheek ? stripe : InMuzzle(x, y) ? Mix(fur, Rgb.White, .45) : fur;
        };

        private static Func<double, double, Rgb> Tuxedo(Rgb fur, Rgb white) => (x, y) =>
            InMuzzle(x, y) || (y < .55 && Math.Abs(x) < .06 + (.55 - y) * .25) || y < -.55 ? white : fur;

        // Dark points around the nose fading into the pale fur.
        private static Func<double, double, Rgb> Mask(Rgb fur, Rgb point, double reach) => (x, y) =>
        {
            var d = Math.Sqrt(x * x * .8 + Sq(y + .1));
            return Mix(point, fur, Math.Min(1, Math.Max(0, (d - reach * .5) / reach)));
        };

        private static Func<double, double, Rgb> Spots(Rgb fur, Rgb spot) => (x, y) =>
        {
            if (InMuzzle(x, y)) return Mix(fur, Rgb.White, .5);
            var gx = (int)Math.Floor((x + 1) * 4.5);
            var gy = (int)Math.Floor((y + 1) * 4.5);
            var cx = (gx + .3 + .4 * Hash(gx, gy, 1)) / 4.5 - 1;
            var cy = (gy + .3 + .4 * Hash(gx, gy, 2)) / 4.5 - 1;
            return Sq(x - cx) + Sq(y - cy) < Sq(.06 + .04 * Hash(gx, gy, 3)) ? spot : fur;
        };

        private static Func<double, double, Rgb> Calico(Rgb white, Rgb orange, Rgb black) => (x, y) =>
            InMuzzle(x, y) || y < -.5 ? white : y > -.05 + x * .4 && x < -.05 ? orange : y > .1 - x * .3 && x > .15 ? black : white;

        // A soft shine from the top left over very dark fur.
        private static Func<double, double, Rgb> Gloss(Rgb fur) =>
            (x, y) => Mix(new Rgb(0x55556a), fur, Math.Min(1, Math.Sqrt(Sq(x + .45) + Sq(y - .5)) / .45));

        private static Func<double, double, Rgb> Ticked(Rgb fur, Rgb tip) =>
            (x, y) => InMuzzle(x, y) ? Mix(fur, Rgb.White, .5) : Mix(fur, tip, Hash((int)((x + 1) * 40), (int)((y + 1) * 40), 4) * .55);

        private static Func<double, double, Rgb> Maneki(Rgb fur, Rgb spot) =>
            (x, y) => Sq(x + .38) + Sq(y - .5) < Sq(.2) ? spot : fur;

        private static Func<double, double, Rgb> Galaxy(Rgb deep, Rgb glow) => (x, y) =>
        {
            var gx = (int)Math.Floor((x + 1) * 9);
            var gy = (int)Math.Floor((y + 1) * 9);
            var star = Hash(gx, gy, 5) > .72 && Sq((x + 1) * 9 - gx - .5) + Sq((y + 1) * 9 - gy - .5) < .03;
            return star ? Rgb.White : Mix(glow, deep, Math.Min(1, Math.Sqrt(Sq(x - .3) + Sq(y + .3))));
        };

        private static bool InMuzzle(double x, double y) => Sq(x / .36) + Sq((y + .3) / .24) < 1;

        private static Rgb Mix(Rgb a, Rgb b, double t) => Rgb.Mix(a, b, t);

        // A stable pseudo-random value in [0, 1) per grid cell, so every face is the same each run.
        private static double Hash(int x, int y, int salt) =>
            (new Rng(((ulong)(uint)x << 32 | (uint)y) ^ (ulong)salt * 0x9E3779B97F4A7C15UL).NextULong() >> 11) * (1.0 / (1UL << 53));

        private static double Sq(double v) => v * v;
    }
}
