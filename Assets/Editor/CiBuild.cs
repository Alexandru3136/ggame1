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
    /// passes the output path as <c>-customBuildPath</c>, and the Android keystore when the workflow
    /// has one. Running it locally changes the project's player settings.
    /// </summary>
    public static class CiBuild
    {
        public const string ProductName = "Cat Conveyor";
        // Fine for test builds; pick the final one before the first store upload, which fixes it for good.
        public const string ApplicationId = "com.catconveyor.game";
        private const string ScenePath = "Assets/Scenes/CiMain.unity";

        /// <summary>An APK for phones (ARM64) and the emulator (x86-64).</summary>
        public static void Android()
        {
            Common(NamedBuildTarget.Android);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64;
            EditorUserBuildSettings.buildAppBundle = false;
#if UNITY_IAP
            // Without a target store Unity IAP runs its FakeStore on the phone.
            UnityEditor.Purchasing.UnityPurchasingEditor.TargetAndroidStore(UnityEngine.Purchasing.AppStore.GooglePlay);
#endif
            CiAds.ResolveAndroid();
            UseKeystore();
            Build(BuildTarget.Android);
        }

        // A fixed key, so a new APK installs over the last one. Without it Unity signs with a debug
        // key made on the runner, which differs on every build.
        private static void UseKeystore()
        {
            var keystore = Argument("-androidKeystoreName", "");
            if (keystore.Length == 0 || !System.IO.File.Exists(keystore))
            {
                Debug.Log("CiBuild Android: no keystore, signed with a new debug key.");
                return;
            }
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keystore;
            PlayerSettings.Android.keystorePass = Argument("-androidKeystorePass", "");
            PlayerSettings.Android.keyaliasName = Argument("-androidKeyaliasName", "");
            PlayerSettings.Android.keyaliasPass = Argument("-androidKeyaliasPass", "");
        }

        /// <summary>An Xcode project for the iOS simulator, which needs no signing.</summary>
        public static void IosSimulator()
        {
            Common(NamedBuildTarget.iOS);
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK;
            Build(BuildTarget.iOS);
        }

        private static void Common(NamedBuildTarget target)
        {
            PlayerSettings.productName = ProductName;
            PlayerSettings.SetApplicationIdentifier(target, ApplicationId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            // CI builds are test builds: the simulated store and ads stand in while the real ones are
            // not set up (docs/BILLING.md, docs/ADS.md). A store release build must leave TEST_BUILD out.
            AddDefine(target, "TEST_BUILD");
            CiAds.SetUp(target);
            CiGraphics.UseUrp();
        }

        /// <summary>Adds a scripting define for <paramref name="target"/>, once.</summary>
        public static void AddDefine(NamedBuildTarget target, string define)
        {
            var defines = PlayerSettings.GetScriptingDefineSymbols(target);
            if (defines.Split(';').Contains(define)) return;
            PlayerSettings.SetScriptingDefineSymbols(target, defines.Length == 0 ? define : defines + ";" + define);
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
