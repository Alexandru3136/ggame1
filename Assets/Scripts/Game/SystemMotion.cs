using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Whether the phone asks apps for less motion, the default of the "Reduce motion" setting: on Android,
    /// "Remove animations" (animator duration scale 0). False elsewhere, where the player switches it on in
    /// Settings; read once, since the system setting rarely changes during play.
    /// </summary>
    public static class SystemMotion
    {
        private static bool? reduced;

        public static bool Reduced() => reduced ??= Read();

        private static bool Read()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var resolver = activity.Call<AndroidJavaObject>("getContentResolver");
                using var global = new AndroidJavaClass("android.provider.Settings$Global");
                return global.CallStatic<float>("getFloat", resolver, "animator_duration_scale", 1f) == 0;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"SystemMotion: no animation scale: {e.Message}");
                return false;
            }
#else
            return false;
#endif
        }
    }
}
