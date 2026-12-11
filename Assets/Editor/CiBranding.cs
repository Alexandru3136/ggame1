using System.IO;
using CatConveyor.Core;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// The app's icon, company name and launch look, for CI builds. The icon comes from
    /// <c>Assets/Branding/</c> when the art is there (docs/RELEASE.md); until then a placeholder is
    /// drawn from code: the game's ginger cat face on the sky blue. Android also gets an adaptive icon
    /// (a face layer over a background layer), which launchers crop to their own shape.
    /// </summary>
    public static class CiBranding
    {
        public const string CompanyName = "Cat Conveyor";
        private const string Folder = "Assets/Branding", Generated = Folder + "/Generated";
        private const int Size = 1024;
        // The face fills this share of a full icon; an adaptive layer keeps it inside the safe zone.
        private const float IconFace = .72f, AdaptiveFace = .5f;
        private static readonly Color32 Top = new Color32(0x5a, 0x84, 0xff, 255), Bottom = new Color32(0x3c, 0x62, 0xea, 255);

        public static void Apply(NamedBuildTarget target)
        {
            PlayerSettings.companyName = CompanyName;
            // Unity 6 lets Personal builds start without the Unity splash; the first frame is the game.
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.backgroundColor = Bottom;
            var icon = Art("icon.png") ?? Draw("icon.png", background: true, IconFace);
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
#if UNITY_ANDROID
            if (target == NamedBuildTarget.Android)
            {
                var back = Art("icon_background.png") ?? Draw("icon_background.png", background: true, 0);
                var face = Art("icon_foreground.png") ?? Draw("icon_foreground.png", background: false, AdaptiveFace);
                var adaptive = PlayerSettings.GetPlatformIcons(target, UnityEditor.Android.AndroidPlatformIconKind.Adaptive);
                foreach (var slot in adaptive) slot.SetTextures(back, face);
                PlayerSettings.SetPlatformIcons(target, UnityEditor.Android.AndroidPlatformIconKind.Adaptive, adaptive);
            }
#endif
            Debug.Log($"CiBranding: {(File.Exists(Path.Combine(Folder, "icon.png")) ? "the icon art" : "a placeholder icon")}, company {CompanyName}.");
        }

        private static Texture2D Art(string name) => AssetDatabase.LoadAssetAtPath<Texture2D>(Path.Combine(Folder, name).Replace('\\', '/'));

        // A square: the sky gradient (or nothing), with the ginger face in the middle at faceShare of its width.
        private static Texture2D Draw(string name, bool background, float faceShare)
        {
            var pixels = new Color32[Size * Size];
            var faceSize = (int)(Size * faceShare);
            var face = faceSize >= 8 ? FaceArt.Pixels(Breeds.Get("ginger"), faceSize) : null;
            var margin = (Size - faceSize) / 2;
            for (var y = 0; y < Size; y++)
            for (var x = 0; x < Size; x++)
            {
                var color = background ? Color32.Lerp(Bottom, Top, (float)y / Size) : new Color32(0, 0, 0, 0);
                int fx = x - margin, fy = Size - 1 - y - margin; // Face rows run top to bottom; textures bottom to top.
                if (face != null && fx >= 0 && fy >= 0 && fx < faceSize && fy < faceSize)
                    color = Over(face[fy * faceSize + fx], color);
                pixels[y * Size + x] = color;
            }
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            Directory.CreateDirectory(Generated);
            var path = $"{Generated}/{name}";
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = Size;
            importer.alphaIsTransparency = !background;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // A 0xRRGGBBAA pixel laid over a color.
        private static Color32 Over(uint rgba, Color32 under)
        {
            var a = (byte)rgba / 255f;
            var over = new Color32((byte)(rgba >> 24), (byte)(rgba >> 16), (byte)(rgba >> 8), 255);
            var mixed = Color32.Lerp(under, over, a);
            mixed.a = (byte)Mathf.Max(under.a, (byte)rgba);
            return mixed;
        }
    }
}
