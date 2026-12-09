using CatConveyor.Core;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace CatConveyor.Game
{
    /// <summary>
    /// Vibrates the phone with <see cref="HapticPattern"/> waveforms on Android 8+ (older phones get
    /// Unity's default buzz, whose use also makes Unity add the VIBRATE permission), and with the
    /// system's tap and success feedback on iOS (Assets/Plugins/iOS/CatHaptics.mm). A no-op in the
    /// Editor and on other platforms.
    /// </summary>
    public sealed class HapticPlayer
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        private readonly AndroidJavaObject vibrator;
        private readonly int sdk;

        public HapticPlayer()
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                sdk = version.GetStatic<int>("SDK_INT");
        }
#endif

        public void Play(Haptic haptic)
        {
            if (haptic == Haptic.None) return;
#if UNITY_ANDROID && !UNITY_EDITOR
            if (vibrator == null || !vibrator.Call<bool>("hasVibrator")) return;
            if (sdk < 26)
            {
                Handheld.Vibrate();
                return;
            }
            using (var effects = new AndroidJavaClass("android.os.VibrationEffect"))
            using (var effect = effects.CallStatic<AndroidJavaObject>("createWaveform", HapticPattern.Timings(haptic), HapticPattern.Amplitudes(haptic), -1))
                vibrator.Call("vibrate", effect);
#elif UNITY_IOS && !UNITY_EDITOR
            CatHaptics_Play((int)haptic);
#endif
        }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void CatHaptics_Play(int kind);
#endif
    }
}
