using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// The shell color of each coat as 0xRRGGBB. Picked so that every pair stays clearly apart
    /// for normal vision, deuteranopia and protanopia (the GDD quality check); the test suite
    /// fails if a change brings two of them too close.
    /// </summary>
    public static class CoatColors
    {
        public static int Rgb(Coat coat)
        {
            switch (coat)
            {
                case Coat.Red: return 0xc7080e;
                case Coat.Blue: return 0x60c6ff;
                case Coat.Green: return 0x1b8565;
                case Coat.Yellow: return 0xffff1d;
                case Coat.Purple: return 0xa24de4;
                case Coat.Orange: return 0xe8860e;
                case Coat.Pink: return 0xff739d;
                case Coat.Navy: return 0x0f2596;
                case Coat.White: return 0xf5f9ff;
                default: throw new ArgumentOutOfRangeException(nameof(coat));
            }
        }
    }
}
