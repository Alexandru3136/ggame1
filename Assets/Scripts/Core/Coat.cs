using System;

namespace CatConveyor.Core
{
    /// <summary>Gameplay color of a ball shell. The cat face printed on it is cosmetic.</summary>
    public enum Coat
    {
        Red,
        Blue,
        Green,
        Yellow,
        Purple
    }

    /// <summary>Single-letter color codes used by level data (R, B, G, Y, P).</summary>
    public static class CoatCodes
    {
        public static Coat Parse(char code)
        {
            switch (code)
            {
                case 'R': return Coat.Red;
                case 'B': return Coat.Blue;
                case 'G': return Coat.Green;
                case 'Y': return Coat.Yellow;
                case 'P': return Coat.Purple;
                default: throw new FormatException($"Unknown coat code '{code}'.");
            }
        }

        public static char ToCode(Coat coat)
        {
            switch (coat)
            {
                case Coat.Red: return 'R';
                case Coat.Blue: return 'B';
                case Coat.Green: return 'G';
                case Coat.Yellow: return 'Y';
                case Coat.Purple: return 'P';
                default: throw new ArgumentOutOfRangeException(nameof(coat));
            }
        }
    }
}
