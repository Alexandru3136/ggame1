#if APPLOVIN_MAX
using System;
using UnityEngine;

namespace CatConveyor.AdsMax
{
    /// <summary>
    /// The MAX ad unit ids of this build's platform, from Resources/max_ad_units.json, which CiBuild
    /// writes only when the build has the SDK key, the privacy policy link and all three ids.
    /// </summary>
    [Serializable]
    public sealed class MaxAdUnits
    {
        public const string Resource = "max_ad_units";

        public string rewarded, interstitial, banner;

        /// <summary>The ids, or null when the build has none, and MAX stays off.</summary>
        public static MaxAdUnits Load()
        {
            var file = Resources.Load<TextAsset>(Resource);
            if (file == null) return null;
            var units = JsonUtility.FromJson<MaxAdUnits>(file.text);
            return string.IsNullOrEmpty(units.rewarded) || string.IsNullOrEmpty(units.interstitial) || string.IsNullOrEmpty(units.banner) ? null : units;
        }
    }
}
#endif
