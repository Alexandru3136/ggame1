using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// How long the phone has been switched on, deep sleep included, for <see cref="CatConveyor.Core.TrustedClock"/>:
    /// Android's SystemClock.elapsedRealtime, which the player cannot set. Null elsewhere, where the
    /// phone's clock is believed as it is.
    /// </summary>
    public static class BootClock
    {
        public static long? Ms()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var clock = new AndroidJavaClass("android.os.SystemClock");
                return clock.CallStatic<long>("elapsedRealtime");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"BootClock: no time since boot: {e.Message}");
                return null;
            }
#else
            return null;
#endif
        }
    }
}
