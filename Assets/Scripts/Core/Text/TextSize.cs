using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// How much larger body text is drawn: by the phone's font size until the player switches "Larger text"
    /// in Settings, then at least <see cref="Larger"/> (on) or as designed (off), never past <see cref="Largest"/>.
    /// Only body text grows, from <see cref="SmallestScaled"/> units up: titles, numbers and buttons in the
    /// display font are large already and sit in fixed pills, and smaller labels are badges and tags in
    /// fixed boxes.
    /// </summary>
    public static class TextSize
    {
        public const float Larger = 1.2f, Largest = 1.3f, SmallestScaled = 12;

        /// <summary>The phone's font scale from which the switch shows as on while the player has not touched it.</summary>
        public const float SystemLarge = 1.15f;

        public static float Factor(bool? choice, float systemScale)
        {
            if (choice == false) return 1;
            var system = Math.Min(Largest, Math.Max(1, systemScale));
            return choice == true ? Math.Max(Larger, system) : system;
        }

        /// <summary>Whether the Settings switch shows as on.</summary>
        public static bool On(bool? choice, float systemScale) => choice ?? systemScale >= SystemLarge;

        /// <summary>A label's size in units, given its designed size.</summary>
        public static float Scaled(float size, float factor) =>
            size < SmallestScaled ? size : (float)Math.Round(size * Math.Max(1, factor));
    }
}
