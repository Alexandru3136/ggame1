using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>The fixed game camera: the mockup's tilted view of the machine, fitted to any aspect ratio.</summary>
    public static class CameraRig
    {
        private const float Margin = 7; // Between the machine and what is over and under it, in layout units.

        /// <summary>The scene's main camera, or a new one, placed over the machine.</summary>
        public static Camera SetUp()
        {
            var view = Camera.main != null ? Camera.main : new GameObject("Camera", typeof(Camera)) { tag = "MainCamera" }.GetComponent<Camera>();
            view.transform.position = Shapes.World(new P2(0, BoardFraming.CameraZ), BoardFraming.CameraY);
            view.transform.LookAt(Shapes.World(new P2(0, BoardFraming.LookZ), 0));
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Palette.Sky;
            // Nothing is closer than about 35 units. The shadow map covers all from here to the shadow
            // distance, so a near plane at the camera wastes most of it and leaves the shadows' edges jagged.
            view.nearClipPlane = 30;
            return view;
        }

        /// <summary>
        /// Shows the whole machine between the HUD's buttons, which end <paramref name="hudPixels"/> under
        /// the screen's top, and a banner <paramref name="bannerPixels"/> tall over the bottom inset (a
        /// navigation bar or home indicator; MAX places its banner inside the safe area, so the two add
        /// up). The camera still draws the whole screen: only its picture moves, by an off-centre
        /// projection, so the backdrop reaches every edge.
        /// </summary>
        public static void Fit(Camera view, float hudPixels, float bannerPixels)
        {
            float height = Mathf.Max(1, Screen.height), margin = Margin / UiPanel.UnitsPerPixel;
            var below = bannerPixels + Mathf.Max(0, Screen.safeArea.yMin) + margin;
            var (tan, shift) = BoardFraming.Fit(view.aspect, (hudPixels + margin) / height, below / height);
            view.fieldOfView = 2 * Mathf.Atan(tan) * Mathf.Rad2Deg;
            var projection = Matrix4x4.Perspective(view.fieldOfView, view.aspect, view.nearClipPlane, view.farClipPlane);
            projection.m12 = -shift;
            view.projectionMatrix = projection;
        }
    }
}
