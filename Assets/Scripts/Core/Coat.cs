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
        Purple,
        Orange,
        Pink,
        Navy,
        White
    }

    /// <summary>Single-letter color codes used by level data (R, B, G, Y, P, O, K for pink, N, W).</summary>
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
                case 'O': return Coat.Orange;
                case 'K': return Coat.Pink;
                case 'N': return Coat.Navy;
                case 'W': return Coat.White;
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
                case Coat.Orange: return 'O';
                case Coat.Pink: return 'K';
                case Coat.Navy: return 'N';
                case Coat.White: return 'W';
                default: throw new ArgumentOutOfRangeException(nameof(coat));
            }
        }
    }
}
