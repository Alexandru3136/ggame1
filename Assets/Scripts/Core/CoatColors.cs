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
                case Coat.Red: return 0xd1171f;
                case Coat.Blue: return 0x59a7ff;
                case Coat.Green: return 0x40b896;
                case Coat.Yellow: return 0xf2e421;
                case Coat.Purple: return 0x7232cc;
                default: throw new ArgumentOutOfRangeException(nameof(coat));
            }
        }
    }
}
