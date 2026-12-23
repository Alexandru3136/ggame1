using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>The mockup's background: a vertical blue-to-violet gradient on a quad behind the machine.</summary>
    public static class Backdrop
    {
        private const float Distance = 120; // The machine is about 45 units from the camera.
        private const float Bend = .45f; // Where the middle color sits, from the top, as in the mockup.
        private static readonly Color Top = new Color(.302f, .576f, 1f), Middle = new Color(.235f, .384f, .918f), Bottom = new Color(.29f, .216f, .761f);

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
            renderer.sharedMaterial = Gradient();
            return quad.transform;
        }

        /// <summary>Fills the camera's view, which changes with the screen's aspect ratio and moves off the camera's axis (<see cref="CameraRig.Fit"/>).</summary>
        public static void Fit(Transform quad, Camera view)
        {
            var height = 2 * Distance * Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad / 2);
            quad.localScale = new Vector3(height * view.aspect, height, 1);
            quad.localPosition = new Vector3(0, view.projectionMatrix.m12 * height / 2, Distance);
        }

        private static Material Gradient()
        {
            const int size = 64;
            var texture = new Texture2D(1, size) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (var y = 0; y < size; y++)
            {
                var fromTop = 1 - y / (size - 1f);
                texture.SetPixel(0, y, fromTop < Bend
                    ? Color.Lerp(Top, Middle, fromTop / Bend)
                    : Color.Lerp(Middle, Bottom, (fromTop - Bend) / (1 - Bend)));
            }
            texture.Apply();
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Texture");
            return new Material(shader) { mainTexture = texture };
        }
    }
}
