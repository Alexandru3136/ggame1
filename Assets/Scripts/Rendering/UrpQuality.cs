#if URP
using CatConveyor.Core;
using CatConveyor.Game;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CatConveyor.Rendering
{
    /// <summary>
    /// A graphics tier's MSAA, main-light shadow map and render scale, set on the URP asset the CI
    /// build makes (CiGraphics). Compiled only when URP is installed (the URP define). Soft or hard
    /// shadows are the sun's own setting, which <see cref="GraphicsQuality"/> sets.
    /// </summary>
    public static class UrpQuality
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register() => GraphicsQuality.Pipeline = Apply;

        private static void Apply(TierLook look)
        {
            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset pipeline)) return;
            pipeline.msaaSampleCount = look.Msaa;
            pipeline.mainLightShadowmapResolution = look.ShadowMap;
            pipeline.renderScale = look.RenderScale;
        }
    }
}
#endif
