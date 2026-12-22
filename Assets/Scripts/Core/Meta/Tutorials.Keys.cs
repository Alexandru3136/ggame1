using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CatConveyor.Core
{
    public static partial class Tutorials
    {
        /// <summary>
        /// The save name of a tutorial: its name in snake case ("fuse_crate"), after "booster_" for a booster's
        /// first use and "screen_" for a screen's button.
        /// </summary>
        public static string Key(Tutorial tutorial)
        {
            var name = Regex.Replace(tutorial.ToString(), "(?<=.)([A-Z])", "_$1").ToLowerInvariant();
            switch (tutorial)
            {
                case Tutorial.AddSlots:
                case Tutorial.Magnet:
                case Tutorial.Shuffle:
                    return "booster_" + name;
                case Tutorial.Collection:
                case Tutorial.Capsules:
                case Tutorial.Store:
                case Tutorial.Missions:
                case Tutorial.Road:
                    return "screen_" + name;
                default:
                    return name;
            }
        }

        /// <summary>A tutorial's short name for analytics ("add_slots", "store"): its save name without the
        /// "booster_" or "screen_" part, so it fits GameAnalytics' 16 characters.</summary>
        public static string Name(Tutorial tutorial)
        {
            var key = Key(tutorial);
            return key.StartsWith("booster_") || key.StartsWith("screen_") ? key.Substring(key.IndexOf('_') + 1) : key;
        }

        /// <summary>The tutorials named in a save; unknown names are skipped.</summary>
        public static HashSet<Tutorial> Parse(IEnumerable<string> keys) =>
            new HashSet<Tutorial>(All.Where(t => keys.Contains(Key(t))));

        public static IReadOnlyList<Tutorial> All { get; } = (Tutorial[])System.Enum.GetValues(typeof(Tutorial));
    }
}
