using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Starts the game in any scene, so a build needs no saved scene: after the first scene loads it
    /// adds a <see cref="GameRunner"/>, unless the scene already has one.
    /// </summary>
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartGame()
        {
            Application.targetFrameRate = 60; // Phones run at 30 unless asked; the balls need the smoothness.
            Debug.Log($"Cat Conveyor {Application.version}, {(TestBuild.On ? "test" : "release")} build.");
            if (Object.FindFirstObjectByType<GameRunner>() == null) new GameObject("Game").AddComponent<GameRunner>();
        }
    }
}
