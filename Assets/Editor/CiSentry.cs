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
    /// personal data, screenshots or view hierarchy. It also writes the symbol upload's options
    /// (Assets/Plugins/Sentry/SentryCliOptions.asset): only release builds upload their native symbols,
    /// with -sentryAuthToken to -sentryProject (and -sentryOrg). See docs/CRASHES.md.
    /// </summary>
    public static class CiSentry
    {
        private const string OptionsPath = "Assets/Resources/Sentry/SentryOptions.asset";
        private const string CliOptionsPath = "Assets/Plugins/Sentry/SentryCliOptions.asset";

        public static void SetUp(bool release)
        {
            var type = Type("Sentry.Unity.ScriptableSentryUnityOptions");
            if (type == null)
            {
                Debug.Log("CiSentry: Sentry is not installed; the build sends no crash reports.");
                return;
            }
            var dsn = CiAds.Setting("sentryDsn");
            var options = LoadOrCreate(OptionsPath, type);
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
            // Line numbers in IL2CPP stack traces need the symbols, so only where they are uploaded.
            Set(options, "Il2CppLineNumberSupportEnabled", SetUpSymbols(release && dsn.Length > 0));
            EditorUtility.SetDirty(options);
            AssetDatabase.SaveAssets();
            Debug.Log(dsn.Length > 0
                ? $"CiSentry: crash reports on, environment {(release ? "production" : "test")}."
                : "CiSentry: Sentry is installed but off (no SENTRY_DSN).");
        }

        private static bool SetUpSymbols(bool release)
        {
            var token = CiAds.Setting("sentryAuthToken");
            var project = CiAds.Setting("sentryProject");
            var upload = release && token.Length > 0 && project.Length > 0;
            var cli = LoadOrCreate(CliOptionsPath, Type("Sentry.Unity.SentryCliOptions"));
            Set(cli, "UploadSymbols", upload);
            Set(cli, "UploadDevelopmentSymbols", false);
            Set(cli, "UploadSources", false);
            // A failed upload does not fail the release; CI shows the upload's log instead.
            Set(cli, "IgnoreCliErrors", true);
            Set(cli, "Auth", upload ? token : "");
            Set(cli, "Organization", upload ? CiAds.Setting("sentryOrg") : "");
            Set(cli, "Project", upload ? project : "");
            EditorUtility.SetDirty(cli);
            if (release)
                Debug.Log(upload
                    ? $"CiSentry: native symbols are uploaded to the Sentry project {project}."
                    : "CiSentry: no SENTRY_AUTH_TOKEN or SENTRY_PROJECT: native symbols are not uploaded.");
            return upload;
        }

        private static UnityEngine.Object LoadOrCreate(string path, Type type)
        {
            var asset = AssetDatabase.LoadAssetAtPath(path, type);
            if (asset != null) return asset;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            asset = ScriptableObject.CreateInstance(type);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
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
