using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Sets up Sentry crash reports for a CI build, when its package is installed, through reflection
    /// so this assembly compiles without it. Sentry reads its options from
    /// Assets/Resources/Sentry/SentryOptions.asset, both while building (for the native Android and
    /// iOS crash handlers) and in the game. This writes that asset: on with the project key from the
    /// command line (-sentryDsn=…), off without it; "test" or "production" as the environment; no
    /// personal data, screenshots or view hierarchy. See docs/CRASHES.md.
    /// </summary>
    public static class CiSentry
    {
        private const string OptionsPath = "Assets/Resources/Sentry/SentryOptions.asset";

        public static void SetUp(bool release)
        {
            var type = Type("Sentry.Unity.ScriptableSentryUnityOptions");
            if (type == null)
            {
                Debug.Log("CiSentry: Sentry is not installed; the build sends no crash reports.");
                return;
            }
            var dsn = CiAds.Setting("sentryDsn");
            var options = AssetDatabase.LoadAssetAtPath(OptionsPath, type);
            if (options == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(OptionsPath));
                options = ScriptableObject.CreateInstance(type);
                AssetDatabase.CreateAsset(options, OptionsPath);
            }
            Set(options, "Enabled", dsn.Length > 0);
            Set(options, "Dsn", dsn);
            Set(options, "EnvironmentOverride", release ? "production" : "test");
            Set(options, "CaptureInEditor", false);
            // Nothing that points at the player: no device name or id, no user, no pictures of the screen.
            Set(options, "SendDefaultPii", false);
            Set(options, "IsEnvironmentUser", false);
            Set(options, "AttachScreenshot", false);
            Set(options, "AttachViewHierarchy", false);
            Set(options, "AndroidNativeSupportEnabled", true);
            Set(options, "IosNativeSupportEnabled", true);
            EditorUtility.SetDirty(options);
            AssetDatabase.SaveAssets();
            Debug.Log(dsn.Length > 0
                ? $"CiSentry: crash reports on, environment {(release ? "production" : "test")}."
                : "CiSentry: Sentry is installed but off (no SENTRY_DSN).");
        }

        private static Type Type(string name) =>
            AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).FirstOrDefault(t => t != null);

        private static void Set(object target, string property, object value)
        {
            var info = target.GetType().GetProperty(property);
            if (info == null) throw new Exception($"CiSentry: {target.GetType().Name}.{property} not found.");
            info.SetValue(target, value);
        }
    }
}
