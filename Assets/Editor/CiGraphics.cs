using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Graphics for the CI build: a URP asset made in code (the repository holds no settings
    /// assets) and the shaders the game only finds by name, kept in the build through materials in
    /// <c>Resources</c>.
    /// </summary>
    public static class CiGraphics
    {
        private const string Folder = "Assets/CiGraphics";
        private const string ResourcesFolder = "Assets/Resources";

        // Palette (Lit) and Backdrop (Unlit) create their materials from these shaders at runtime.
        private static readonly string[] RuntimeShaders =
        {
            "Universal Render Pipeline/Lit",
            "Universal Render Pipeline/Unlit"
        };

        public static void UseUrp()
        {
            Directory.CreateDirectory(Folder);
            Directory.CreateDirectory(ResourcesFolder);
            AssetDatabase.Refresh();

            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, $"{Folder}/Renderer.asset");
            var pipeline = UniversalRenderPipelineAsset.Create(renderer);
            pipeline.shadowDistance = 60; // The camera is about 45 units from the far crates.
            pipeline.msaaSampleCount = 4;
            AssetDatabase.CreateAsset(pipeline, $"{Folder}/Pipeline.asset");
            // The quality levels of a new project name no pipeline of their own, so all use this one.
            GraphicsSettings.defaultRenderPipeline = pipeline;

            foreach (var name in RuntimeShaders)
            {
                var shader = Shader.Find(name);
                if (shader == null) throw new System.Exception($"CiGraphics: shader {name} not found; is URP installed?");
                AssetDatabase.CreateAsset(new Material(shader), $"{ResourcesFolder}/Ci {Path.GetFileName(name)}.mat");
            }
            AssetDatabase.SaveAssets();
        }
    }
}
