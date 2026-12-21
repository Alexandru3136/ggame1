using System;
using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>What a screen reader is given for one thing on screen.</summary>
    public enum SpokenRole { Text, Button, Toggle }

    /// <summary>
    /// The rules for what a screen reader says, apart from Unity: a button's name from the words drawn
    /// on it, and which element covers the screen, so that what is drawn under it is not read.
    /// </summary>
    public static class Spoken
    {
        /// <summary>
        /// The words of a button or row, read in drawing order and joined with commas. Blank parts and
        /// parts that are only signs drawn as icons ("×", "+", "›", "-") are left out.
        /// </summary>
        public static string Join(IEnumerable<string> parts) =>
            string.Join(", ", (parts ?? Enumerable.Empty<string>())
                .Select(p => Collapse(p ?? ""))
                .Where(p => p.Any(char.IsLetterOrDigit)));

        /// <summary>
        /// Whether an element that takes taps and is as large as the screen hides what
        /// is drawn before it: a full-screen card, dimmer or simulated ad.
        /// </summary>
        public static bool Covers(float width, float height, float screenWidth, float screenHeight) =>
            screenWidth > 0 && screenHeight > 0 && width * height >= .95f * screenWidth * screenHeight;

        // Line breaks and runs of spaces read as one space.
        private static string Collapse(string text) =>
            string.Join(" ", text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries));
    }
}
