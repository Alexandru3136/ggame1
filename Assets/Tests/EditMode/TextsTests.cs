using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CatConveyor.Core;
using NUnit.Framework;

namespace CatConveyor.Tests
{
    public class TextsTests
    {
        private static readonly char[] RomanianLetters = "ăâîșțşţĂÂÎȘȚŞŢ".ToCharArray();

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void EveryTextIsWrittenInBothLanguages()
        {
            Texts.Language = Language.Romanian;
            var romanian = AllTexts();
            Texts.Language = Language.English;
            var english = AllTexts();

            Assert.That(romanian.Count, Is.GreaterThan(150), "the tables hold the whole game");
            Assert.That(romanian.Concat(english).Where(t => string.IsNullOrWhiteSpace(t.Value)).Select(t => t.Key), Is.Empty, "no text is empty");
            Assert.That(english.Where(t => t.Value.IndexOfAny(RomanianLetters) >= 0 && !t.Key.StartsWith("Name(")).Select(t => t.Key + ": " + t.Value),
                Is.Empty, "no Romanian is left in English");
            Assert.That(romanian.Count(t => english[t.Key] != t.Value), Is.GreaterThan(romanian.Count * 8 / 10), "most texts differ between the languages");
        }

        [Test]
        public void EveryBreedHasANameInBothLanguages()
        {
            foreach (var language in new[] { Language.Romanian, Language.English })
            {
                Texts.Language = language;
                Assert.That(Breeds.All.Where(b => Texts.BreedName(b.Id) == b.Id).Select(b => b.Id), Is.Empty, $"every breed is named in {language}");
            }
            Assert.That(Texts.BreedName("ginger"), Is.EqualTo("Ginger"));
            Texts.Language = Language.Romanian;
            Assert.That(Texts.BreedName("ginger"), Is.EqualTo("Roșcată"));
        }

        [TestCase(0, "0 monede", "0 coins")]
        [TestCase(1, "1 monedă", "1 coin")]
        [TestCase(5, "5 monede", "5 coins")]
        [TestCase(19, "19 monede", "19 coins")]
        [TestCase(20, "20 de monede", "20 coins")]
        [TestCase(101, "101 monede", "101 coins")]
        [TestCase(300, "300 de monede", "300 coins")]
        [TestCase(1500, "1.500 de monede", "1,500 coins")]
        [TestCase(8000, "8.000 de monede", "8,000 coins")]
        public void CoinsReadRightInBothLanguages(int coins, string romanian, string english)
        {
            Texts.Language = Language.Romanian;
            Assert.That(Texts.Coins(coins), Is.EqualTo(romanian));
            Texts.Language = Language.English;
            Assert.That(Texts.Coins(coins), Is.EqualTo(english));
        }

        [Test]
        public void ThePhonePicksTheLanguageUntilThePlayerDoes()
        {
            Assert.That(Texts.Pick(null, "Romanian"), Is.EqualTo(Language.Romanian));
            Assert.That(Texts.Pick(null, "English"), Is.EqualTo(Language.English));
            Assert.That(Texts.Pick(null, "German"), Is.EqualTo(Language.English), "any other phone gets English");
            Assert.That(Texts.Pick(Language.Romanian, "German"), Is.EqualTo(Language.Romanian), "the player's choice wins");
            Assert.That(Texts.Pick(Language.English, "Romanian"), Is.EqualTo(Language.English));
        }

        [Test]
        public void TheChosenLanguageIsSaved()
        {
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData())).Language, Is.Null, "a new player follows the phone");
            foreach (var language in new[] { Language.Romanian, Language.English })
                Assert.That(SaveJson.Read(SaveJson.Write(new SaveData { Language = language })).Language, Is.EqualTo(language));
            Assert.That(SaveJson.Read("{\"language\": \"klingon\"}").Language, Is.Null, "an unknown language follows the phone");
        }

        // Every public text, by member and sample arguments: each enum argument takes all its values.
        private static Dictionary<string, string> AllTexts()
        {
            var texts = new Dictionary<string, string>();
            foreach (var p in typeof(Texts).GetProperties(BindingFlags.Public | BindingFlags.Static).Where(p => p.PropertyType == typeof(string)))
                texts[p.Name] = (string)p.GetValue(null);
            foreach (var m in typeof(Texts).GetMethods(BindingFlags.Public | BindingFlags.Static).Where(m => m.ReturnType == typeof(string) && m.Name != "Key"))
                foreach (var args in Arguments(m.GetParameters()))
                    texts[$"{m.Name}({string.Join(", ", args)})"] = (string)m.Invoke(null, args);
            return texts;
        }

        private static IEnumerable<object[]> Arguments(ParameterInfo[] parameters)
        {
            IEnumerable<object[]> all = new[] { new object[0] };
            foreach (var p in parameters)
            {
                var values = p.ParameterType.IsEnum ? Enum.GetValues(p.ParameterType).Cast<object>()
                    : p.ParameterType == typeof(int) ? new object[] { 1, 300 }
                    : p.ParameterType == typeof(bool) ? new object[] { false, true }
                    : p.Name == "breedId" ? Breeds.All.Select(b => (object)b.Id)
                    : new object[] { "9,99" };
                all = all.SelectMany(a => values.Select(v => a.Append(v).ToArray())).ToList();
            }
            return all;
        }
    }
}
