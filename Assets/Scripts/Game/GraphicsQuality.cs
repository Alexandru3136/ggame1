using System;
using CatConveyor.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CatConveyor.Game
{
    /// <summary>
    /// Draws at a <see cref="GraphicsTier"/>: hard or soft shadows on the sun here, and MSAA, the
    /// shadow map and the render scale through <see cref="Pipeline"/>, which the rendering assembly
    /// sets before the first scene when URP is installed.
    /// </summary>
    public static class GraphicsQuality
    {
        /// <summary>Set before the first scene by the rendering assembly; null without one.</summary>
        public static Action<TierLook> Pipeline { get; set; }

        public static void Apply(GraphicsTier tier)
        {
            var look = GraphicsTiers.Look(tier);
            Pipeline?.Invoke(new TierLook(look.Msaa, look.SoftShadows, (int)Look.Number("shadowmap", look.ShadowMap), look.RenderScale));
            var sun = Object.FindFirstObjectByType<Light>();
            if (sun != null && sun.shadows != LightShadows.None) sun.shadows = look.SoftShadows ? LightShadows.Soft : LightShadows.Hard;
        }
    }
}
