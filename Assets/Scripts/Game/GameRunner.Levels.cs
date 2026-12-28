using System.Diagnostics;
using CatConveyor.Core;
using CatConveyor.Machine;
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

        // Starts a level: one of the player's own, which is then the one reached, or the day's.
        private void Load(int number)
        {
            if (DailyLevel.Is(number)) level = TakeDaily();
            else
            {
                level = TakeLevel(number);
                profile.Reached = number;
            }
            Persist();
            driver = new MachineDriver(level.Data, level.Number);
            continues = 0;
            lastCoats.Clear();
            purse = new LevelPurse(level.Tier);
            idle = 0;
            analytics.Log(OnDaily ? Analytics.DailyLevel("start", profile.DailyPlay.Like) : Analytics.LevelStart(number, level.Tier));
            balls.ResetAll();
            machine.Lay(driver.Session);
            machine.Follow(driver); // Update skips it while a panel pauses the level's first frames.
            board.Reset();
            board.Rebuild(driver.Session);
            baskets.Reset();
            baskets.Rebuild(driver.Session);
            balls.Follow(driver, 0); // The puppy stands on the belt under its lesson card.
            Open(tutorials.Start(driver.Session, level.Number));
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
