using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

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
            pipeline.msaaSampleCount = 4;
            Shadows(pipeline);
            AssetDatabase.CreateAsset(pipeline, $"{Folder}/Pipeline.asset");
            // The quality levels of a new project name no pipeline of their own, so all use this one.
            GraphicsSettings.defaultRenderPipeline = pipeline;

            foreach (var name in RuntimeShaders)
            {
                var shader = Shader.Find(name);
                if (shader == null) throw new System.Exception($"CiGraphics: shader {name} not found; is URP installed?");
                AssetDatabase.CreateAsset(new Material(shader), $"{ResourcesFolder}/Ci {Path.GetFileName(name)}.mat");
            }
            // The HUD's UI Toolkit panel, made here so it references UI Toolkit's runtime shaders and
            // the build keeps them; HudView loads it from Resources.
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<PanelSettings>(), $"{ResourcesFolder}/Hud Panel.asset");
            AssetDatabase.SaveAssets();
        }

        // One cascade fitted to the machine, and the widest soft edges: the map is coarse on purpose, as the
        // filter blurs a number of its texels, so fewer of them make a softer edge.
        private static void Shadows(UniversalRenderPipelineAsset pipeline)
        {
            // The machine is 38 to 42 units from the camera; shadows fade out over the last tenth of
            // the distance, so it ends well past the machine.
            pipeline.shadowDistance = 52;
            pipeline.shadowCascadeCount = 1;
            pipeline.shadowDepthBias = .5f;
            pipeline.shadowNormalBias = .4f;
            // These have no public setter; set the serialized fields.
            var serialized = new SerializedObject(pipeline);
            Set(serialized, "m_MainLightShadowmapResolution", p => p.intValue = 1024);
            Set(serialized, "m_CascadeBorder", p => p.floatValue = .1f);
            Set(serialized, "m_SoftShadowsSupported", p => p.boolValue = true);
            Set(serialized, "m_SoftShadowQuality", p => p.intValue = 3); // High
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Set(SerializedObject asset, string name, System.Action<SerializedProperty> set)
        {
            var property = asset.FindProperty(name);
            if (property == null) throw new System.Exception($"CiGraphics: the URP asset has no {name}; update the shadow settings.");
            set(property);
        }
    }
}
