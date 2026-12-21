#if UNITY_6000_0_OR_NEWER && (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
using UnityEngine.Accessibility;
#endif

namespace CatConveyor.Game
{
    /// <summary>
    /// The phone's font size (1 is the default), which "Larger text" follows until the player switches it
    /// (<see cref="Core.TextSize"/>): Android's font size and iOS's Dynamic Type, through Unity 6's
    /// accessibility settings. 1 in the editor and elsewhere.
    /// </summary>
    public static class SystemText
    {
        public static float Scale()
        {
#if UNITY_6000_0_OR_NEWER && (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            var scale = AccessibilitySettings.fontScale;
            return scale > 0 ? scale : 1;
#else
            return 1;
#endif
        }
    }
}
