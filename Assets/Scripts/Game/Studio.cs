using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>
    /// The room the glossy plastic mirrors: a bright ceiling, a warm floor, a large soft window behind the player's
    /// left shoulder and a strip on the right. Made once in code as a small cube map; each smaller copy is a softer
    /// picture of the same room, for the duller materials.
    /// </summary>
    public static class Studio
    {
        private const int Size = 32;
        private static readonly Vector3 Window = new Vector3(-.45f, .8f, -.25f).normalized, Strip = new Vector3(.75f, .5f, .35f).normalized;
        private static readonly Color Ceiling = new Color(1f, .97f, .92f), Wall = new Color(.72f, .66f, .74f), Ground = new Color(.45f, .3f, .24f);

        /// <summary>Makes the scene mirror the studio.</summary>
        public static void SetUp()
        {
            var cube = new Cubemap(Size, TextureFormat.RGBAHalf, true) { name = "Studio" };
            for (int mip = 0, size = Size; size >= 1; mip++, size /= 2)
            {
                var pixels = new Color[size * size];
                var blur = .06f + .16f * mip;
                for (var face = 0; face < 6; face++)
                {
                    for (var i = 0; i < pixels.Length; i++)
                        pixels[i] = Room(Direction((CubemapFace)face, 2 * (i % size + .5f) / size - 1, 1 - 2 * (i / size + .5f) / size), blur);
                    cube.SetPixels(pixels, (CubemapFace)face, mip);
                }
            }
            cube.Apply(false, true);
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
#if UNITY_2022_1_OR_NEWER
            RenderSettings.customReflectionTexture = cube;
#else // The compile check's older Unity.
            RenderSettings.customReflection = cube;
#endif
            RenderSettings.reflectionIntensity = Look.Number("reflect", 1f);
        }

        private static Color Room(Vector3 d, float blur)
        {
            var color = d.y > 0 ? Color.Lerp(Wall, Ceiling, Mathf.SmoothStep(0, 1, d.y * 1.3f)) * .8f : Color.Lerp(Wall * .8f, Ground, Mathf.SmoothStep(0, 1, -d.y * 2));
            color += Color.white * (Look.Number("window", 5f) * Lamp(d, Window, .42f, blur));
            color += Color.white * (Look.Number("strip", 3f) * Lamp(d, Strip, .22f, blur));
            color.a = 1;
            return color;
        }

        // How much of a round lamp shows in a direction: all inside its angle, fading over the blur, dimmer the wider it is spread.
        private static float Lamp(Vector3 d, Vector3 at, float radius, float blur)
        {
            var angle = Mathf.Acos(Mathf.Clamp(Vector3.Dot(d, at), -1, 1));
            return Mathf.SmoothStep(1, 0, (angle - radius + blur) / (2 * blur)) * radius / (radius + blur * .6f);
        }

        private static Vector3 Direction(CubemapFace face, float x, float y)
        {
            switch (face)
            {
                case CubemapFace.PositiveX: return new Vector3(1, y, -x).normalized;
                case CubemapFace.NegativeX: return new Vector3(-1, y, x).normalized;
                case CubemapFace.PositiveY: return new Vector3(x, 1, -y).normalized;
                case CubemapFace.NegativeY: return new Vector3(x, -1, y).normalized;
                case CubemapFace.PositiveZ: return new Vector3(x, y, 1).normalized;
                default: return new Vector3(-x, y, -1).normalized;
            }
        }
    }
}
