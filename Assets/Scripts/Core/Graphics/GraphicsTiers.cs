using System;

namespace CatConveyor.Core
{
    /// <summary>How much the phone draws: Low for weak phones, High for strong ones.</summary>
    public enum GraphicsTier { Low, Medium, High }

    /// <summary>What a tier draws: MSAA samples, soft or hard shadows, the shadow map's size and the render scale.</summary>
    public readonly struct TierLook
    {
        public TierLook(int msaa, bool softShadows, int shadowMap, float renderScale)
        {
            Msaa = msaa;
            SoftShadows = softShadows;
            ShadowMap = shadowMap;
            RenderScale = renderScale;
        }

        public int Msaa { get; }
        public bool SoftShadows { get; }
        public int ShadowMap { get; }
        public float RenderScale { get; }
    }

    /// <summary>
    /// Picks the graphics tier. The phone's memory sets it on the first launch; a tier stepped down
    /// because play ran slow (<see cref="FrameWatch"/>) is saved and used from then on.
    /// </summary>
    public static class GraphicsTiers
    {
        // Phones report a little less than their nominal memory: a 4 GB phone tells about 3.7 GB.
        public const int MediumFromMegabytes = 3200;
        public const int HighFromMegabytes = 5000;

        public static GraphicsTier ForMemory(int megabytes) =>
            megabytes >= HighFromMegabytes ? GraphicsTier.High
            : megabytes >= MediumFromMegabytes ? GraphicsTier.Medium
            : GraphicsTier.Low;

        /// <summary>The saved tier if there is one, else the one the memory allows.</summary>
        public static GraphicsTier Start(int megabytes, GraphicsTier? saved) => saved ?? ForMemory(megabytes);

        /// <summary>The next tier down; Low stays Low.</summary>
        public static GraphicsTier Lower(GraphicsTier tier) => tier == GraphicsTier.Low ? tier : tier - 1;

        public static TierLook Look(GraphicsTier tier)
        {
            switch (tier)
            {
                // A coarse shadow map on purpose: the soft filter spreads over its texels, so larger ones make a softer edge.
                case GraphicsTier.High: return new TierLook(4, true, 1024, 1f);
                case GraphicsTier.Medium: return new TierLook(2, true, 1024, 1f);
                case GraphicsTier.Low: return new TierLook(1, false, 1024, .8f);
                default: throw new ArgumentOutOfRangeException(nameof(tier));
            }
        }

        /// <summary>The tier's name in the save.</summary>
        public static string Key(GraphicsTier tier) => tier.ToString().ToLowerInvariant();

        /// <summary>The tier a save names; null for anything else.</summary>
        public static GraphicsTier? Parse(string key)
        {
            foreach (GraphicsTier tier in Enum.GetValues(typeof(GraphicsTier)))
                if (Key(tier) == key) return tier;
            return null;
        }
    }
}
