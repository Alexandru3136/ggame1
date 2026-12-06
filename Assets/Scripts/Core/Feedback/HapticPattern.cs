using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// Vibrations as Android waveforms: <see cref="Timings"/> alternate off and on in milliseconds,
    /// starting with an off delay, and <see cref="Amplitudes"/> give each segment's strength (0-255).
    /// </summary>
    public static class HapticPattern
    {
        public static long[] Timings(Haptic haptic)
        {
            switch (haptic)
            {
                case Haptic.Light: return new long[] { 0, 15 };
                case Haptic.Medium: return new long[] { 0, 25 };
                case Haptic.Heavy: return new long[] { 0, 60 };
                case Haptic.Success: return new long[] { 0, 20, 60, 35 };
                default: throw new ArgumentOutOfRangeException(nameof(haptic), "No pattern for no vibration.");
            }
        }

        public static int[] Amplitudes(Haptic haptic)
        {
            switch (haptic)
            {
                case Haptic.Light: return new[] { 0, 80 };
                case Haptic.Medium: return new[] { 0, 150 };
                case Haptic.Heavy: return new[] { 0, 255 };
                case Haptic.Success: return new[] { 0, 120, 0, 210 };
                default: throw new ArgumentOutOfRangeException(nameof(haptic), "No pattern for no vibration.");
            }
        }
    }
}
