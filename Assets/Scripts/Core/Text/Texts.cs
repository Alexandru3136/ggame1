using System;
using System.Globalization;

namespace CatConveyor.Core
{
    /// <summary>The languages the game speaks.</summary>
    public enum Language { Romanian, English, Spanish, Portuguese, German, French }

    /// <summary>
    /// Every player-facing text, in every <see cref="Language"/>, split by screen across partial files. Each text
    /// gives all the languages side by side, in the enum's order, so none can be missing; <see cref="Language"/> picks one.
    /// </summary>
    public static partial class Texts
    {
        private static readonly string[] Keys = { "ro", "en", "es", "pt", "de", "fr" };
        private static readonly string[] Names = { "Română", "English", "Español", "Português", "Deutsch", "Français" };
        private static readonly string[] Phones = { "Romanian", "English", "Spanish", "Portuguese", "German", "French" };

        // Thousands: 1.500 in most, 1,500 in English and 1 500 in French, with a no-break space.
        private static readonly NumberFormatInfo DotNumbers = new NumberFormatInfo { NumberGroupSeparator = "." };
        private static readonly NumberFormatInfo CommaNumbers = new NumberFormatInfo { NumberGroupSeparator = "," };
        private static readonly NumberFormatInfo SpaceNumbers = new NumberFormatInfo { NumberGroupSeparator = " " };

        /// <summary>The language the texts are in now.</summary>
        public static Language Language { get; set; }

        /// <summary>Every language, in the order Settings goes through them.</summary>
        public static Language[] All => (Language[])Enum.GetValues(typeof(Language));

        /// <summary>The saved choice, or else the phone's language when the game speaks it, and English otherwise.</summary>
        public static Language Pick(Language? saved, string systemLanguage)
        {
            if (saved is Language chosen) return chosen;
            var phone = Array.FindIndex(Phones, p => string.Equals(p, systemLanguage, StringComparison.OrdinalIgnoreCase));
            return phone < 0 ? Language.English : (Language)phone;
        }

        /// <summary>The language after this one, as a tap on the row in Settings goes.</summary>
        public static Language Next(Language language) => (Language)(((int)language + 1) % Keys.Length);

        /// <summary>The language's name in the save: "ro", "en", "es", "pt", "de" or "fr".</summary>
        public static string Key(Language language) => Keys[(int)language];

        /// <summary>The language a save name stands for; null for none or one not known.</summary>
        public static Language? Parse(string key)
        {
            var at = Array.IndexOf(Keys, key);
            return at < 0 ? (Language?)null : (Language)at;
        }

        /// <summary>A language's name, in that language, as the choice in Settings shows it.</summary>
        public static string Name(Language language) => Names[(int)language];

        /// <summary>A whole number with the language's thousands separator: 1.500, 1,500 or 1 500.</summary>
        public static string Number(int n) => n.ToString("#,0",
            Language == Language.English ? CommaNumbers : Language == Language.French ? SpaceNumbers : DotNumbers);

        /// <summary>A number of coins: "1 monedă", "300 de monede"; "1 coin", "300 coins"; "300 pièces".</summary>
        public static string Coins(int n) => Count(n,
            L("monedă", "coin", "moneda", "moeda", "Münze", "pièce"),
            L("monede", "coins", "monedas", "moedas", "Münzen", "pièces"));

        // A number and its noun. Romanian puts "de" between them from 20 on, unless the last two digits are 01-19;
        // French keeps the noun singular for 0 and 1.
        private static string Count(int n, string one, string many)
        {
            var number = Number(n);
            if (n == 1 || (n == 0 && Language == Language.French)) return $"{number} {one}";
            if (Language != Language.Romanian) return $"{number} {many}";
            var lastTwo = Math.Abs(n) % 100;
            return (lastTwo == 0 && n != 0) || lastTwo >= 20 ? $"{number} de {many}" : $"{number} {many}";
        }

        private static T L<T>(T romanian, T english, T spanish, T portuguese, T german, T french)
        {
            switch (Language)
            {
                case Language.Romanian: return romanian;
                case Language.Spanish: return spanish;
                case Language.Portuguese: return portuguese;
                case Language.German: return german;
                case Language.French: return french;
                default: return english;
            }
        }
    }
}
