using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>The background: a plain dark grey wall lit from behind the machine, printed with pale paw marks, on a quad fixed to the camera.</summary>
    public static class Backdrop
    {
        private const float Distance = 120; // The machine is about 45 units from the camera.
        private const int Width = 256, Height = 556, Tile = 64;
        private static readonly Vector2[] Toes = { new Vector2(-.5f, .22f), new Vector2(-.19f, .52f), new Vector2(.19f, .52f), new Vector2(.5f, .22f) };

        /// <summary>A quad fixed to the camera, to size each frame with <see cref="Fit"/>.</summary>
        public static Transform SetUp(Camera view)
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(quad.GetComponent<Collider>());
            quad.name = "Backdrop";
            quad.transform.SetParent(view.transform, false);
            quad.transform.localPosition = Vector3.forward * Distance;
            var renderer = quad.GetComponent<Renderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Texture");
            renderer.sharedMaterial = new Material(shader) { mainTexture = Paint() };
            return quad.transform;
        }

        /// <summary>Fills the camera's view, which changes with the screen's aspect ratio and moves off the camera's axis (<see cref="CameraRig.Fit"/>).</summary>
        public static void Fit(Transform quad, Camera view)
        {
            var height = 2 * Distance * Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad / 2);
            var width = height * view.aspect;
            quad.localScale = new Vector3(width, height, 1);
            quad.localPosition = new Vector3(0, view.projectionMatrix.m12 * height / 2, Distance);
            // The picture is a phone's; a wider screen shows its middle part, so the paws stay round.
            var share = view.aspect * Height / Width;
            var map = quad.GetComponent<Renderer>().sharedMaterial;
            map.mainTextureScale = share <= 1 ? new Vector2(share, 1) : new Vector2(1, 1 / share);
            map.mainTextureOffset = share <= 1 ? new Vector2((1 - share) / 2, 0) : new Vector2(0, (1 - 1 / share) / 2);
        }

        private static Texture2D Paint()
        {
            Color top = Palette.Hex(Look.Rgb("skytop", 0x34383f)), middle = Palette.Hex(Look.Rgb("skymid", 0x3e434a)), bottom = Palette.Hex(Look.Rgb("skylow", 0x2c3036));
            var strength = Look.Number("paws", .05f);
            var paw = Paw();
            var pixels = new Color[Width * Height];
            for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++)
            {
                float up = (float)y / Height, across = (float)x / Width - .5f;
                var glow = Mathf.Exp(-(across * across * 3 + (up - .5f) * (up - .5f) * 5));
                var wall = Color.Lerp(Color.Lerp(bottom, top, up), middle, glow);
                var odd = x / Tile % 2; // Every other column of paws sits half a tile lower.
                var mark = paw[(y + odd * Tile / 2) % Tile * Tile + (odd == 0 ? x % Tile : Tile - 1 - x % Tile)];
                pixels[y * Width + x] = Color.Lerp(wall, Color.white, mark * strength);
            }
            var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "Backdrop" };
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        // One paw mark, leaning a little: a pad and four toes, soft at the edge.
        private static float[] Paw()
        {
            var paw = new float[Tile * Tile];
            var lean = Quaternion.Euler(0, 0, 18);
            for (var i = 0; i < paw.Length; i++)
            {
                Vector2 p = lean * new Vector3((i % Tile + .5f) / Tile - .5f, (i / Tile + .5f) / Tile - .5f) * 4.2f;
                var d = Vector2.Scale(p - new Vector2(0, -.28f), new Vector2(1 / .46f, 1 / .36f)).magnitude;
                foreach (var toe in Toes) d = Mathf.Min(d, Vector2.Scale(p - toe, new Vector2(1 / .16f, 1 / .21f)).magnitude);
                paw[i] = Mathf.Clamp01((1.12f - d) / .24f);
            }
            return paw;
        }
    }
}
