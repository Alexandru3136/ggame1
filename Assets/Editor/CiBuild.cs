using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Builds the game in CI (.github/workflows/builds.yml) from the scripts alone: it sets the player
    /// settings in code and builds one empty scene, where <c>Bootstrap</c> starts the game. GameCI
    /// passes the output path as <c>-customBuildPath</c>. Running it locally changes the project's
    /// player settings.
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
            Build(BuildTarget.Android);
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
            // Palette falls back to Standard without URP; materials made in code only find it when included.
            AlwaysInclude(Shader.Find("Standard"));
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

        private static void AlwaysInclude(Shader shader)
        {
            if (shader == null) return;
            var settings = AssetDatabase.LoadAssetAtPath<GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
            var serialized = new SerializedObject(settings);
            var list = serialized.FindProperty("m_AlwaysIncludedShaders");
            for (var i = 0; i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue == shader) return;
            list.InsertArrayElementAtIndex(list.arraySize);
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = shader;
            serialized.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }

        private static string Argument(string name)
        {
            var args = Environment.GetCommandLineArgs();
            var index = Array.IndexOf(args, name);
            if (index < 0 || index + 1 >= args.Length) throw new ArgumentException($"Missing {name} on the command line.");
            return args[index + 1];
        }
    }
}
