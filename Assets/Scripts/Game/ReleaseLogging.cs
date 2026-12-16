using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Release builds log plain messages without a stack trace, which Unity otherwise works out for
    /// every Debug.Log. Warnings and errors keep theirs.
    /// </summary>
    public static class ReleaseLogging
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Quiet()
        {
#if !UNITY_EDITOR && !TEST_BUILD
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
#endif
        }
    }
}
