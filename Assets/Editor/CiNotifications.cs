#if UNITY_NOTIFICATIONS
using System.IO;
using CatConveyor.Core;
using Unity.Notifications;
using UnityEditor;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// The Mobile Notifications settings of a build: iOS does not ask for notifications at launch
    /// (the game asks after the first daily gift, CatConveyor.Notifications.MobileReminders), Android
    /// puts the reminders back after the phone restarts, and Android gets the small icon drawn from
    /// <see cref="ReminderIconArt"/>; without one it would show the app's icon as a white square.
    /// </summary>
    public static class CiNotifications
    {
        private const string IconPath = "Assets/Branding/Generated/reminder_icon.png";
        private const int IconSize = 256;

        public static void SetUp()
        {
            NotificationSettings.iOSSettings.RequestAuthorizationOnAppLaunch = false;
            NotificationSettings.AndroidSettings.RescheduleOnDeviceRestart = true;
            NotificationSettings.AndroidSettings.ClearDrawableResources();
            NotificationSettings.AndroidSettings.AddDrawableResource(ReminderIconArt.AndroidName, DrawIcon(), NotificationIconType.Small);
            Debug.Log("CiNotifications: iOS asks in game; Android reschedules after a restart and has the cat head icon.");
        }

        // The package wants a square, readable texture from the asset database, with alpha.
        private static Texture2D DrawIcon()
        {
            var art = ReminderIconArt.Pixels(IconSize);
            var pixels = new Color32[art.Length];
            for (var row = 0; row < IconSize; row++)
            for (var col = 0; col < IconSize; col++)
            {
                var p = art[row * IconSize + col]; // Art rows run top to bottom; textures bottom to top.
                pixels[(IconSize - 1 - row) * IconSize + col] = new Color32((byte)(p >> 24), (byte)(p >> 16), (byte)(p >> 8), (byte)p);
            }
            var texture = new Texture2D(IconSize, IconSize, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            Directory.CreateDirectory(Path.GetDirectoryName(IconPath));
            File.WriteAllBytes(IconPath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(IconPath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(IconPath);
            importer.isReadable = true;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
        }
    }
}
#endif
