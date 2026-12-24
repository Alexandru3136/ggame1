using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>
    /// A rolling ball's face: the picture of <see cref="FaceSprites.OnBall"/> wrapped over the ball's front half, and
    /// once more over its back, so a ball rolling by never shows a blank side. What reaches past the ball (a hat) lies flat around it.
    /// Seen from the front it looks the same as the flat sprite.
    /// </summary>
    public sealed class FaceCap : MonoBehaviour
    {
        private const int Rings = 14, Sides = 36;
        private const float Radius = .5f, Over = 1.025f; // Unity's sphere, and how far over it the face lies.
        private static readonly int Map = Shader.PropertyToID("_BaseMap_ST");
        private static readonly Dictionary<Texture, Material> Materials = new Dictionary<Texture, Material>();
        private static Mesh mesh;
        private static MaterialPropertyBlock squeezed;
        private MeshRenderer view;
        private float open = 1;

        /// <summary>Adds the cap to a ball's look; null without URP, where the flat sprite stays.</summary>
        public static FaceCap Add(Transform look)
        {
            if (Shader.Find("Universal Render Pipeline/Unlit") == null) return null;
            var go = new GameObject("Cap", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(look, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh != null ? mesh : mesh = Build();
            var cap = go.AddComponent<FaceCap>();
            cap.view = go.GetComponent<MeshRenderer>();
            cap.view.shadowCastingMode = ShadowCastingMode.Off;
            cap.view.receiveShadows = false;
            return cap;
        }

        /// <summary>Shows a face, its features squeezed to <paramref name="height"/> of theirs in a blink.</summary>
        public void Show(Sprite face, float height)
        {
            view.enabled = face != null;
            if (face == null) return;
            var material = Of(face.texture);
            if (view.sharedMaterial != material) view.sharedMaterial = material;
            if (Mathf.Approximately(height, open)) return;
            open = height;
            if (height >= 1)
            {
                view.SetPropertyBlock(null);
                return;
            }
            squeezed = squeezed ?? new MaterialPropertyBlock();
            squeezed.SetVector(Map, new Vector4(1, 1 / height, 0, (1 - 1 / height) / 2)); // The texture's edge is clear.
            view.SetPropertyBlock(squeezed);
        }

        private static Material Of(Texture face)
        {
            if (Materials.TryGetValue(face, out var known)) return known;
            var material = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { mainTexture = face, renderQueue = (int)RenderQueue.Transparent };
            material.SetFloat("_Surface", 1);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0);
            material.SetOverrideTag("RenderType", "Transparent");
            return Materials[face] = material;
        }

        // Rings out to the picture's edge: on the ball up to its radius, flat past it. The face looks along -z.
        private static Mesh Build()
        {
            var reach = (float)HeadArt.Reach;
            var vertices = new List<Vector3> { new Vector3(0, 0, -Radius * Over) };
            var uv = new List<Vector2> { Vector2.one / 2 };
            var triangles = new List<int>();
            for (var r = 1; r <= Rings + 1; r++)
            {
                var angle = Mathf.Min(1, (float)r / Rings) * Mathf.PI / 2;
                var rho = r > Rings ? reach * 1.4f : Mathf.Sin(angle); // In ball radii; the corners of a square picture too.
                for (var s = 0; s < Sides; s++)
                {
                    var a = 2 * Mathf.PI * s / Sides;
                    var at = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rho;
                    vertices.Add(new Vector3(at.x * Over, at.y * Over, r > Rings ? 0 : -Mathf.Cos(angle) * Over) * Radius);
                    uv.Add(at / (2 * reach) + Vector2.one / 2);
                    int here = 1 + (r - 1) * Sides + s, next = 1 + (r - 1) * Sides + (s + 1) % Sides;
                    if (r == 1) triangles.AddRange(new[] { 0, next, here });
                    else triangles.AddRange(new[] { here - Sides, next - Sides, next, here - Sides, next, here });
                }
            }
            int front = 1 + Rings * Sides, faces = triangles.Count - 6 * Sides; // The back: turned half round, without the flat edge.
            for (var i = 0; i < front; i++)
            {
                vertices.Add(new Vector3(-vertices[i].x, vertices[i].y, -vertices[i].z));
                uv.Add(uv[i]);
            }
            var shift = vertices.Count - front;
            for (var i = 0; i < faces; i++) triangles.Add(triangles[i] + shift);
            var built = new Mesh { name = "Face cap" };
            built.SetVertices(vertices);
            built.SetUVs(0, uv);
            built.SetTriangles(triangles, 0);
            built.RecalculateNormals();
            built.RecalculateBounds();
            return built;
        }
    }
}
