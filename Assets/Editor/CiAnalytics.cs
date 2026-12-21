using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Sets up GameAnalytics for a CI build, when its package is installed, through reflection so
    /// this assembly compiles without it. The game reads its keys from
    /// Assets/Resources/GameAnalytics/Settings.asset, which git ignores. With the platform's game
    /// key and secret key on the command line (-gaGameKey=…, -gaSecretKey=…) this writes that asset
    /// for the build's one platform; without them it removes it, and the game keeps only its local
    /// log. A test build reports its version as "1.0-test", so the dashboard can tell it apart.
    /// Unity errors are not sent: Sentry reports those. See docs/ANALYTICS.md.
    /// </summary>
    public static class CiAnalytics
    {
        private const string SettingsPath = "Assets/Resources/GameAnalytics/Settings.asset";

        public static void SetUp(NamedBuildTarget target, bool release)
        {
            var type = Type("GameAnalyticsSDK.Setup.Settings");
            if (type == null)
            {
                Debug.Log("CiAnalytics: GameAnalytics is not installed; the build keeps a local log only.");
                return;
            }
            var game = CiAds.Setting("gaGameKey");
            var secret = CiAds.Setting("gaSecretKey");
            // Fresh every build, so no key or platform from an earlier one stays behind.
            AssetDatabase.DeleteAsset(SettingsPath);
            if (game.Length == 0 || secret.Length == 0)
            {
                Debug.Log("CiAnalytics: GameAnalytics is installed but off (no GA game key or secret key).");
                return;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
            var settings = ScriptableObject.CreateInstance(type);
            AssetDatabase.CreateAsset(settings, SettingsPath);
            var platform = target == NamedBuildTarget.iOS ? RuntimePlatform.IPhonePlayer : RuntimePlatform.Android;
            Call(settings, "AddPlatform", platform);
            Call(settings, "UpdateGameKey", 0, game);
            Call(settings, "UpdateSecretKey", 0, secret);
            ((IList)Field(settings, "Build"))[0] = PlayerSettings.bundleVersion + (release ? "" : "-test");
            ((IList)Field(settings, "BuildNumberAutoDetect"))[0] = false;
            SetField(settings, "InfoLogBuild", !release);
            SetField(settings, "SubmitErrors", false);
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            Debug.Log($"CiAnalytics: GameAnalytics is on for {platform}, build {PlayerSettings.bundleVersion}{(release ? "" : "-test")}.");
        }

        private static Type Type(string name) =>
            AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).FirstOrDefault(t => t != null);

        private static void Call(object target, string method, params object[] args)
        {
            var info = target.GetType().GetMethod(method, args.Select(a => a.GetType()).ToArray());
            if (info == null) throw new Exception($"CiAnalytics: {target.GetType().Name}.{method} not found.");
            info.Invoke(target, args);
        }

        private static object Field(object target, string name)
        {
            var info = target.GetType().GetField(name);
            if (info == null) throw new Exception($"CiAnalytics: {target.GetType().Name}.{name} not found.");
            return info.GetValue(target);
        }

        private static void SetField(object target, string name, object value)
        {
            var info = target.GetType().GetField(name);
            if (info == null) throw new Exception($"CiAnalytics: {target.GetType().Name}.{name} not found.");
            info.SetValue(target, value);
        }
    }
}
