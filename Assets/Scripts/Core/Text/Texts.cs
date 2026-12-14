using System;
using System.Globalization;

namespace CatConveyor.Core
{
    /// <summary>The languages the game speaks.</summary>
    public enum Language { Romanian, English }

    /// <summary>
    /// Every player-facing text, in Romanian and English, split by screen across partial files. Each text
    /// gives both languages side by side, so neither can be missing; <see cref="Language"/> picks one.
    /// </summary>
    public static partial class Texts
    {
        private static readonly NumberFormatInfo RomanianNumbers = new NumberFormatInfo { NumberGroupSeparator = "." };
        private static readonly NumberFormatInfo EnglishNumbers = new NumberFormatInfo { NumberGroupSeparator = "," };

        /// <summary>The language the texts are in now.</summary>
        public static Language Language { get; set; }

        /// <summary>The saved choice, or else Romanian on a phone set to Romanian and English anywhere else.</summary>
        public static Language Pick(Language? saved, string systemLanguage) =>
            saved ?? (string.Equals(systemLanguage, "Romanian", StringComparison.OrdinalIgnoreCase) ? Language.Romanian : Language.English);

        /// <summary>The language's name in the save: "ro" or "en".</summary>
        public static string Key(Language language) => language == Language.Romanian ? "ro" : "en";

        /// <summary>The language a save name stands for; null for none or one not known.</summary>
        public static Language? Parse(string key) => key == "ro" ? Language.Romanian : key == "en" ? Language.English : (Language?)null;

        /// <summary>A language's name, in that language, as the choice in Settings shows it.</summary>
        public static string Name(Language language) => language == Language.Romanian ? "Română" : "English";

        /// <summary>A whole number with the language's thousands separator: 1.500 or 1,500.</summary>
        public static string Number(int n) => n.ToString("#,0", Language == Language.Romanian ? RomanianNumbers : EnglishNumbers);

        /// <summary>A number of coins: "1 monedă", "5 monede", "300 de monede"; "1 coin", "300 coins".</summary>
        public static string Coins(int n) => Count(n, "monedă", "monede", "coin", "coins");

        // Romanian puts "de" between a number and its noun from 20 on, unless the last two digits are 01-19.
        private static string Count(int n, string romanianOne, string romanianMany, string englishOne, string englishMany)
        {
            var number = Number(n);
            if (Language == Language.English) return $"{number} {(n == 1 ? englishOne : englishMany)}";
            if (n == 1) return $"{number} {romanianOne}";
            var lastTwo = Math.Abs(n) % 100;
            return (lastTwo == 0 && n != 0) || lastTwo >= 20 ? $"{number} de {romanianMany}" : $"{number} {romanianMany}";
        }

        private static string L(string romanian, string english) => Language == Language.Romanian ? romanian : english;
    }
}
