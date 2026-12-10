using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>The mockup's lighting: a sun from the upper right with soft shadows, and a sky-to-violet ambient.</summary>
    public static class StageLight
    {
        // The mockup's sun position, with z flipped as in Shapes.World; it shines toward the origin.
        private static readonly Vector3 SunFrom = new Vector3(4, 12, -7);
        private const float Ambient = .55f;

        /// <summary>
        /// The light a face pointing up receives: the sun (intensity 1) at its angle plus the sky ambient.
        /// The project renders in gamma space, so a top face shows its color times this.
        /// </summary>
        public static float TopLight => SunFrom.normalized.y + Ambient;

        /// <summary>Adds the sun unless the scene has a light already, and sets the ambient light.</summary>
        public static void SetUp()
        {
            if (Object.FindFirstObjectByType<Light>() == null)
            {
                var sun = new GameObject("Sun").AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.transform.rotation = Quaternion.LookRotation(-SunFrom);
                sun.shadows = LightShadows.Soft;
            }
            // Three-color ambient stands in for the mockup's hemisphere light (white sky, violet ground).
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.white * Ambient;
            RenderSettings.ambientGroundColor = new Color(.427f, .361f, .878f) * Ambient;
            RenderSettings.ambientEquatorColor = Color.Lerp(RenderSettings.ambientSkyColor, RenderSettings.ambientGroundColor, .5f);
        }
    }
}
