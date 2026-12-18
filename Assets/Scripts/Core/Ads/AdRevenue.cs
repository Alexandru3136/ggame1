using System;

namespace CatConveyor.Core
{
    /// <summary>The kind of ad an impression was, as revenue is reported by.</summary>
    public enum AdFormat { Rewarded, Interstitial, Banner }

    /// <summary>
    /// What one ad impression earned (impression-level ad revenue, ILRD), as the mediation SDK
    /// reports it: in US dollars, with the network that filled it and how sure the figure is
    /// ("exact", "publisher_defined", "estimated"). See <see cref="IAdService.Paid"/>.
    /// </summary>
    public readonly struct AdRevenue
    {
        public AdRevenue(AdFormat format, string network, double usd, string precision)
        {
            Format = format;
            Network = string.IsNullOrEmpty(network) ? "unknown" : network;
            Usd = usd;
            Precision = string.IsNullOrEmpty(precision) ? "unknown" : precision;
        }

        public AdFormat Format { get; }
        public string Network { get; }
        public double Usd { get; }
        public string Precision { get; }

        /// <summary>A real figure: MAX reports -1 when it has none.</summary>
        public bool Valid => Usd > 0 && !double.IsNaN(Usd) && !double.IsInfinity(Usd);

        /// <summary>The format's analytics name: "rewarded", "interstitial", "banner".</summary>
        public static string Name(AdFormat format) => format.ToString().ToLowerInvariant();
    }
}
