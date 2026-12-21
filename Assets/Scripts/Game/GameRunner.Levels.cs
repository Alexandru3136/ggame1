using System.Diagnostics;
using CatConveyor.Core;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        private readonly LevelPrefetch levels = new LevelPrefetch();

        // The saved progress: its language is picked before any text is built, its tuning before any
        // price is shown, and its level starts building in the background while the rest of the game sets up.
        private void LoadProfile()
        {
            profile = Profile.Load();
            Tuning.Use(profile.Tuning);
            ApplyMarks();
            Texts.Language = Texts.Pick(profile.Language, Application.systemLanguage.ToString());
            levels.Warm(profile.Reached);
        }

        // Ready at once when it was built ahead; test builds log how long the level took.
        private CatalogLevel TakeLevel(int number)
        {
            var clock = Stopwatch.StartNew();
            var ahead = levels.Ready(number);
            var taken = levels.Take(number);
#if UNITY_EDITOR || TEST_BUILD // As TestBuild.On, which is a constant.
            Debug.Log($"Level {number} {(ahead ? "was ready" : "waited")}: {clock.Elapsed.TotalMilliseconds:0.0} ms.");
#endif
            return taken;
        }
    }
}
