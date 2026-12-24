using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>The mockup's lighting: a sun from the upper right with soft shadows, and a warm ambient, and the room the plastic mirrors (<see cref="Studio"/>).</summary>
    public static class StageLight
    {
        // The mockup's sun position, with z flipped as in Shapes.World; it shines toward the origin.
        private static readonly Vector3 SunFrom = new Vector3(4, 12, -7);
        private static readonly float Ambient = Look.Number("ambient", .6f);

        /// <summary>Adds the sun unless the scene has a light already, and sets the ambient light.</summary>
        public static void SetUp()
        {
            if (Object.FindFirstObjectByType<Light>() == null)
            {
                var sun = new GameObject("Sun").AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.transform.rotation = Quaternion.LookRotation(-SunFrom);
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = Look.Number("shadow", .5f); // Light enough to keep the colors under them.
                sun.intensity = Look.Number("sun", 1f);
                sun.color = Palette.Hex(Look.Rgb("suncolor", 0xfff6e6));
            }
            Studio.SetUp();
            // Three-color ambient: white from above, warm from the wooden machine below.
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.white * Ambient;
            RenderSettings.ambientGroundColor = new Color(.8f, .58f, .5f) * Ambient;
            RenderSettings.ambientEquatorColor = Color.Lerp(RenderSettings.ambientSkyColor, RenderSettings.ambientGroundColor, .5f);
        }
    }
}
