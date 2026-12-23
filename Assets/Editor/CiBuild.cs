using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Builds the game in CI (.github/workflows/builds.yml) from the scripts alone: it sets the player
    /// settings in code and builds one empty scene, where <c>Bootstrap</c> starts the game. GameCI
    /// passes the output path as <c>-customBuildPath</c>, the version, and the Android keystore when the
    /// workflow has one. Test builds (<c>Android</c>, <c>IosSimulator</c>, <c>IosDevice</c>) carry TEST_BUILD; release
    /// builds (<c>AndroidRelease</c>, <c>IosRelease</c>) never do. Running it locally changes the
    /// project's player settings.
    /// </summary>
    public static class CiBuild
    {
        public const string ProductName = "Purrloop";
        // The first store upload fixes it for good. ci/smoke-test.sh starts the app by it.
        public const string ApplicationId = "com.ghemgames.purrloop";
        private const string ScenePath = "Assets/Scenes/CiMain.unity";
        private const string TestDefine = "TEST_BUILD";
        private const string TestKeyAlias = "ci-debug";
        private const string MinIos = "15.0";
        private const int MinSdk = 25, TargetSdk = 36; // 25 is the lowest Unity 6.3 supports

        /// <summary>A test APK for phones (ARM64) and the emulator (x86-64).</summary>
        public static void Android() => Android(release: false);

        /// <summary>
        /// A Play Store bundle (AAB) without TEST_BUILD, with native symbols, signed with the upload key;
        /// with <c>-signing=test</c> the test key stands in, to try the pipeline (not for upload).
        /// </summary>
        public static void AndroidRelease() => Android(release: true);

        private static void Android(bool release)
        {
            Common(NamedBuildTarget.Android, release);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64;
            // Pinned, so a new build image cannot change them: Play wants API 36 for new apps and updates.
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)MinSdk;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)TargetSdk;
            EditorUserBuildSettings.buildAppBundle = release;
#pragma warning disable CS0618 // Deprecated in Unity 6 but still works; its replacement moves between versions.
            EditorUserBuildSettings.androidCreateSymbols = release ? AndroidCreateSymbols.Public : AndroidCreateSymbols.Disabled;
#pragma warning restore CS0618
#if UNITY_IAP
            // Without a target store Unity IAP runs its FakeStore on the phone.
            UnityEditor.Purchasing.UnityPurchasingEditor.TargetAndroidStore(UnityEngine.Purchasing.AppStore.GooglePlay);
#endif
            CiAds.ResolveAndroid();
            CiReceipts.Write(release);
            UseKeystore(release);
            Build(BuildTarget.Android);
        }

        // Test builds: a fixed key, so a new APK installs over the last one; without it Unity signs with
        // a debug key made on the runner, which differs on every build. Release builds: the upload key,
        // never a debug key, and the test key only when the run asked for it.
        private static void UseKeystore(bool release)
        {
            var keystore = Argument("-androidKeystoreName", "");
            var alias = Argument("-androidKeyaliasName", "");
            var testKey = alias == TestKeyAlias;
            if (keystore.Length == 0 || !System.IO.File.Exists(keystore))
            {
                if (release) throw new Exception("CiBuild: a release build needs the upload key (docs/RELEASE.md).");
                Debug.Log("CiBuild Android: no keystore, signed with a new debug key.");
                return;
            }
            if (release && testKey != (CiAds.Setting("signing") == "test"))
                throw new Exception($"CiBuild: release signing asked for '{CiAds.Setting("signing")}' but got the key '{alias}'.");
            if (release && testKey) Debug.LogWarning("CiBuild Android: release bundle signed with the TEST key; not for upload.");
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keystore;
            PlayerSettings.Android.keystorePass = Argument("-androidKeystorePass", "");
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = Argument("-androidKeyaliasPass", "");
        }

        /// <summary>A test Xcode project for the iOS simulator, which needs no signing.</summary>
        public static void IosSimulator()
        {
            Common(NamedBuildTarget.iOS, release: false);
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK;
            Build(BuildTarget.iOS);
        }

        /// <summary>A test Xcode project for iPhones, left unsigned: whoever installs the IPA signs it (docs/IPHONE.md).</summary>
        public static void IosDevice()
        {
            Common(NamedBuildTarget.iOS, release: false);
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            Build(BuildTarget.iOS);
        }

        /// <summary>An Xcode project for iPhones without TEST_BUILD, set up for CI's TestFlight upload when the signing secrets are there.</summary>
        public static void IosRelease()
        {
            Common(NamedBuildTarget.iOS, release: true);
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
#if UNITY_IOS
            CiIosSigning.SetUp();
#endif
            Build(BuildTarget.iOS);
        }

        private static void Common(NamedBuildTarget target, bool release)
        {
            PlayerSettings.productName = ProductName;
            PlayerSettings.SetApplicationIdentifier(target, ApplicationId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            // iPhone and iPad; a portrait-only iPad app must take the whole screen (no multitasking),
            // or App Store Connect refuses the upload (ITMS-90474).
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.iOS.requiresFullScreen = true;
            PlayerSettings.iOS.targetOSVersionString = MinIos;
            // GameCI works the version out from the git tags (docs/RELEASE.md) and passes it here.
            var version = Argument("-buildVersion", "");
            if (version.Length > 0) PlayerSettings.bundleVersion = version;
            var code = Argument("-androidVersionCode", "");
            if (code.Length > 0) PlayerSettings.Android.bundleVersionCode = int.Parse(code);
            PlayerSettings.iOS.buildNumber = code.Length > 0 ? code : PlayerSettings.bundleVersion;
            // Test builds fall back to the simulated store and ads while the real ones are not set up
            // (docs/BILLING.md, docs/ADS.md); in a release build that would give purchases away.
            if (release) RemoveDefine(target, TestDefine);
            else AddDefine(target, TestDefine);
            if (release && PlayerSettings.GetScriptingDefineSymbols(target).Split(';').Contains(TestDefine))
                throw new Exception("CiBuild: a release build must not have TEST_BUILD.");
            Debug.Log($"CiBuild {target.TargetName}: {(release ? "release" : "test")} build {PlayerSettings.bundleVersion} ({code}).");
            // Pinned like the SDK levels (Unity's default for IL2CPP): a higher level would strip code
            // the store, ad and crash SDKs reach by reflection. Assets/link.xml keeps what it removed.
            PlayerSettings.SetManagedStrippingLevel(target, ManagedStrippingLevel.Minimal);
            CiBranding.Apply(target);
            CiLinks.Write(release);
            CiAds.SetUp(target);
            CiSentry.SetUp(release);
            CiAnalytics.SetUp(target, release);
#if UNITY_NOTIFICATIONS
            CiNotifications.SetUp();
#endif
            CiGraphics.UseUrp();
        }

        /// <summary>Adds a scripting define for <paramref name="target"/>, once.</summary>
        public static void AddDefine(NamedBuildTarget target, string define)
        {
            var defines = PlayerSettings.GetScriptingDefineSymbols(target);
            if (defines.Split(';').Contains(define)) return;
            PlayerSettings.SetScriptingDefineSymbols(target, defines.Length == 0 ? define : defines + ";" + define);
        }

        private static void RemoveDefine(NamedBuildTarget target, string define)
        {
            var defines = PlayerSettings.GetScriptingDefineSymbols(target).Split(';').Where(d => d.Length > 0 && d != define);
            PlayerSettings.SetScriptingDefineSymbols(target, string.Join(";", defines));
        }

        private static void Build(BuildTarget target)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = Argument("-customBuildPath"),
                target = target,
                options = BuildOptions.None
            });
            var summary = report.summary;
            Debug.Log($"CiBuild {target}: {summary.result}, {summary.totalErrors} errors, {summary.totalSize} bytes at {summary.outputPath}");
            if (summary.result != BuildResult.Succeeded) throw new Exception($"CiBuild {target} failed: {summary.result}");
        }

        private static string Argument(string name, string fallback = null)
        {
            var args = Environment.GetCommandLineArgs();
            var index = Array.IndexOf(args, name);
            if (index >= 0 && index + 1 < args.Length) return args[index + 1];
            return fallback ?? throw new ArgumentException($"Missing {name} on the command line.");
        }
    }
}
