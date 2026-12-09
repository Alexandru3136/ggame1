using System;
using System.Collections;
using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>
    /// Photographs every breed once as a glossy cat ball, the way the mockup shows cats in the
    /// collection and capsule screens: a hidden camera renders all the balls in a grid far below
    /// the stage, then the shot is cut into one small texture per breed with a clear background.
    /// </summary>
    public sealed class PortraitStudio : MonoBehaviour
    {
        /// <summary>Pixels across one portrait.</summary>
        public const int Size = 128;
        private const int Columns = 5, Shoot = 2 * Size, Layer = 31; // Rendered at twice the size, then halved for soft edges.
        private const float Ball = .8f;
        private static readonly Color Shell = new Color(.87f, .82f, 1f), Backing = new Color(.1f, .08f, .25f);

        private readonly Dictionary<string, Texture2D> shots = new Dictionary<string, Texture2D>();

        /// <summary>Raised once the portraits are ready.</summary>
        public event Action Ready;

        public bool IsReady { get; private set; }

        /// <summary>A breed's portrait, or null before they are ready.</summary>
        public Texture2D Of(string breedId) => shots.TryGetValue(breedId, out var shot) ? shot : null;

        /// <summary>Starts the shoot; <paramref name="stage"/> stops seeing the studio's layer.</summary>
        public static PortraitStudio Create(Transform parent, FaceSprites faces, Camera stage)
        {
            stage.cullingMask &= ~(1 << Layer);
            var studio = new GameObject("Portraits").AddComponent<PortraitStudio>();
            studio.transform.SetParent(parent, false);
            studio.transform.position = new Vector3(0, -500, 0);
            studio.StartCoroutine(studio.Take(faces));
            return studio;
        }

        private IEnumerator Take(FaceSprites faces)
        {
            var rows = (Breeds.All.Count + Columns - 1) / Columns;
            var target = new RenderTexture(Columns * Shoot, rows * Shoot, 24, RenderTextureFormat.ARGB32) { name = "Portraits" };
            var cam = Camera(rows, target);
            for (var i = 0; i < Breeds.All.Count; i++)
            {
                var at = new Vector3(i % Columns - (Columns - 1) / 2f, (rows - 1) / 2f - i / Columns - .03f, 0);
                var ball = CatBall.Make(transform, at, Ball, Shell);
                CatBall.Face(ball).sprite = faces.Of(Breeds.All[i].Id, Mood.Happy);
                CatBall.TurnTo(ball, cam);
                CatBall.Show(ball, true);
                foreach (var part in ball.GetComponentsInChildren<Transform>(true)) part.gameObject.layer = Layer;
                foreach (var r in ball.GetComponentsInChildren<Renderer>(true))
                {
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    r.receiveShadows = false;
                }
            }
            yield return null; // Let the camera render once, then read it back at the frame's end.
            yield return new WaitForEndOfFrame();
            var sheet = new Texture2D(target.width, target.height, TextureFormat.RGBA32, false);
            RenderTexture.active = target;
            sheet.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            RenderTexture.active = null;
            var pixels = sheet.GetPixels32();
            Key(pixels);
            for (var i = 0; i < Breeds.All.Count; i++)
                shots[Breeds.All[i].Id] = Cut(pixels, sheet.width, i % Columns, rows - 1 - i / Columns, Breeds.All[i].Id);
            Destroy(sheet);
            Destroy(cam.gameObject);
            target.Release();
            Destroy(target);
            for (var i = transform.childCount - 1; i >= 0; i--) Destroy(transform.GetChild(i).gameObject);
            IsReady = true;
            Ready?.Invoke();
        }

        private Camera Camera(int rows, RenderTexture target)
        {
            var cam = new GameObject("Portrait Camera").AddComponent<Camera>();
            cam.transform.SetParent(transform, false);
            cam.transform.localPosition = new Vector3(0, 0, -10);
            cam.orthographic = true;
            cam.orthographicSize = rows / 2f;
            cam.cullingMask = 1 << Layer;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Backing;
            cam.allowHDR = false;
            cam.nearClipPlane = .1f;
            cam.farClipPlane = 20;
            cam.targetTexture = target;
            return cam;
        }

        // Clears every pixel that matches the backing (read from a corner, whatever the color space did to it).
        private static void Key(Color32[] pixels)
        {
            var back = pixels[0];
            for (var i = 0; i < pixels.Length; i++)
            {
                var p = pixels[i];
                if (Math.Abs(p.r - back.r) <= 3 && Math.Abs(p.g - back.g) <= 3 && Math.Abs(p.b - back.b) <= 3) pixels[i] = default;
                else pixels[i].a = 255;
            }
        }

        // One cell of the sheet, halved with a 2 x 2 average that keeps the colors of the opaque pixels.
        private static Texture2D Cut(Color32[] sheet, int width, int col, int row, string id)
        {
            var output = new Color32[Size * Size];
            for (var y = 0; y < Size; y++)
            for (var x = 0; x < Size; x++)
            {
                int r = 0, g = 0, b = 0, a = 0;
                for (var dy = 0; dy < 2; dy++)
                for (var dx = 0; dx < 2; dx++)
                {
                    var p = sheet[(row * Shoot + 2 * y + dy) * width + col * Shoot + 2 * x + dx];
                    r += p.r * p.a;
                    g += p.g * p.a;
                    b += p.b * p.a;
                    a += p.a;
                }
                output[y * Size + x] = a == 0 ? default : new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)(a / 4));
            }
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = $"Portrait {id}" };
            texture.SetPixels32(output);
            texture.Apply();
            return texture;
        }
    }
}
