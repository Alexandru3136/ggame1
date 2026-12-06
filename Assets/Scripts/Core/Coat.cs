using System;

namespace CatConveyor.Core
{
    public enum Coat
    {
        Ginger,
        Smoke,
        Black,
        White,
        Siamese
    }

    /// <summary>Single-letter coat codes used by level data (G, S, B, W, P).</summary>
    public static class CoatCodes
    {
        public static Coat Parse(char code)
        {
            switch (code)
            {
                case 'G': return Coat.Ginger;
                case 'S': return Coat.Smoke;
                case 'B': return Coat.Black;
                case 'W': return Coat.White;
                case 'P': return Coat.Siamese;
                default: throw new FormatException($"Unknown coat code '{code}'.");
            }
        }

        public static char ToCode(Coat coat)
        {
            switch (coat)
            {
                case Coat.Ginger: return 'G';
                case Coat.Smoke: return 'S';
                case Coat.Black: return 'B';
                case Coat.White: return 'W';
                case Coat.Siamese: return 'P';
                default: throw new ArgumentOutOfRangeException(nameof(coat));
            }
        }
    }
}
