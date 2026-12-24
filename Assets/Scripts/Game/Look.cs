using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>The numbers and colors of the machine's look; a test build may try others from look.txt ("name value" lines) beside the save.</summary>
    internal static class Look
    {
        private static Dictionary<string, string> tried;

        public static float Number(string name, float value) =>
            Tried.TryGetValue(name, out var text) ? float.Parse(text, CultureInfo.InvariantCulture) : value;

        public static int Rgb(string name, int value) => Tried.TryGetValue(name, out var text) ? int.Parse(text, NumberStyles.HexNumber) : value;

        private static Dictionary<string, string> Tried
        {
            get
            {
                if (tried != null) return tried;
                tried = new Dictionary<string, string>();
#if UNITY_EDITOR || TEST_BUILD
                var file = Path.Combine(Application.persistentDataPath, "look.txt");
                if (File.Exists(file))
                    foreach (var line in File.ReadAllLines(file))
                    {
                        var words = line.Split(' ');
                        if (words.Length >= 2) tried[words[0]] = words[1];
                    }
#endif
                return tried;
            }
        }
    }
}
