using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>The fixed game camera: the mockup's tilted view of the machine, fitted to any aspect ratio.</summary>
    public static class CameraRig
    {
        private const float FovPortrait = 26f, DesignAspect = 360f / 740f;

        /// <summary>The scene's main camera, or a new one, placed over the machine.</summary>
        public static Camera SetUp()
        {
            var view = Camera.main != null ? Camera.main : new GameObject("Camera", typeof(Camera)) { tag = "MainCamera" }.GetComponent<Camera>();
            view.transform.position = new Vector3(0, 37.57f, -7.46f);
            view.transform.LookAt(new Vector3(0, 0, 4.75f));
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Palette.Sky;
            return view;
        }

        /// <summary>
        /// Keeps the mockup's framing: the whole machine width stays visible on any aspect ratio, in the
        /// part of the screen above a banner <paramref name="bannerPixels"/> tall and above the bottom
        /// inset (a navigation bar or home indicator the game is drawn behind). MAX places its banner
        /// inside the safe area, so the two add up.
        /// </summary>
        public static void Fit(Camera view, float bannerPixels = 0)
        {
            var reserved = bannerPixels + Mathf.Max(0, Screen.safeArea.yMin);
            var below = Mathf.Clamp01(reserved / Mathf.Max(1, Screen.height));
            if (!Mathf.Approximately(view.rect.y, below)) view.rect = new Rect(0, below, 1, 1 - below);
            var halfWidth = Mathf.Atan(Mathf.Tan(FovPortrait * Mathf.Deg2Rad / 2) * DesignAspect);
            view.fieldOfView = Mathf.Max(FovPortrait, 2 * Mathf.Atan(Mathf.Tan(halfWidth) / view.aspect) * Mathf.Rad2Deg);
        }
    }
}
