using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CatConveyor.Core;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Sets up AppLovin MAX for a CI build, when its package is installed, through reflection so
    /// this assembly compiles without it. It adds the APPLOVIN_MAX define and turns MAX's Quality
    /// Service off (it calls AppLovin's servers at build time). With the SDK key, the privacy policy
    /// link and the platform's three ad unit ids on the command line (-maxSdkKey=…,
    /// -privacyPolicyUrl=…, -maxRewarded=…, -maxInterstitial=…, -maxBanner=…), it turns MAX's
    /// consent flow on and writes Resources/max_ad_units.json, which switches the ads on in the
    /// game. On Android it resolves the SDK's Gradle dependencies first. See docs/ADS.md.
    /// </summary>
    public static class CiAds
    {
        private const string UnitsPath = "Assets/Resources/max_ad_units.json";

        public static void SetUp(NamedBuildTarget target)
        {
            var settings = Type("AppLovinSettings");
            if (settings == null)
            {
                Debug.Log("CiAds: AppLovin MAX is not installed; the build has no ad SDK.");
                return;
            }
            CiBuild.AddDefine(target, "APPLOVIN_MAX");
            if (target == NamedBuildTarget.iOS) EmbedIosFrameworks();
            var key = Setting("maxSdkKey");
            var privacy = Setting("privacyPolicyUrl");
            var units = new[] { Setting("maxRewarded"), Setting("maxInterstitial"), Setting("maxBanner") };
            var on = key.Length > 0 && privacy.Length > 0 && units.All(u => u.Length > 0);
            var instance = settings.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static).GetValue(null);
            Set(instance, "SdkKey", key);
            Set(instance, "QualityServiceEnabled", false);
            EditorUtility.SetDirty((UnityEngine.Object)instance);
            var consent = Type("AppLovinMax.Scripts.IntegrationManager.Editor.AppLovinInternalSettings");
            var consentSettings = consent?.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            if (consentSettings != null)
            {
                Set(consentSettings, "ConsentFlowEnabled", on);
                if (on) Set(consentSettings, "ConsentFlowPrivacyPolicyUrl", privacy);
                // iOS asks for tracking with this text (App Tracking Transparency). MAX's own translations
                // stay off: it has no Romanian or Portuguese, so CiIosPlist writes all six languages.
                if (on) TrySet(consentSettings, "UserTrackingUsageDescriptionEn", Texts.In(Language.English, () => Texts.TrackingAsk));
                if (on) TrySet(consentSettings, "UserTrackingUsageLocalizationEnabled", false);
                consent.GetMethod("Save")?.Invoke(consentSettings, null);
            }
            if (on)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(UnitsPath));
                File.WriteAllText(UnitsPath, JsonUtility.ToJson(new Units { rewarded = units[0], interstitial = units[1], banner = units[2] }));
            }
            else File.Delete(UnitsPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(on ? "CiAds: MAX is on, with its consent flow." : "CiAds: MAX is installed but off (no SDK key, privacy policy link or ad unit ids).");
        }

        // The SDK is a dynamic framework, and the app closes at once without it inside. MAX embeds it
        // only when the pods are there at export, but ours are installed later, on a Mac. Without
        // static linking in the Podfile, CocoaPods embeds it itself.
        private static void EmbedIosFrameworks()
        {
            var linking = Type("Google.IOSResolver")?.GetProperty("PodfileStaticLinkFrameworks", BindingFlags.Public | BindingFlags.Static);
            if (linking == null) throw new Exception("CiAds: MAX is installed but the iOS Resolver's linking setting was not found.");
            linking.SetValue(null, false);
        }

        /// <summary>Puts the SDK's Android libraries in the build (External Dependency Manager's Android Resolver).</summary>
        public static void ResolveAndroid()
        {
            var resolver = Type("GooglePlayServices.PlayServicesResolver");
            var resolve = resolver?.GetMethod("ResolveSync", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(bool) }, null);
            if (resolve == null)
            {
                if (Type("AppLovinSettings") != null) throw new Exception("CiAds: MAX is installed but the Android Resolver was not found.");
                return;
            }
            // With this folder the resolver writes the libraries into Unity's Gradle templates;
            // without it, it falls back to an old Gradle that fails on the runner's Java.
            Directory.CreateDirectory("Assets/Plugins/Android");
            AssetDatabase.Refresh();
            var resolved = (bool)resolve.Invoke(null, new object[] { true });
            Debug.Log($"CiAds: Android dependencies resolved: {resolved}.");
            if (!resolved) throw new Exception("CiAds: the Android Resolver failed; see the log above.");
        }

        [Serializable]
        private sealed class Units
        {
            public string rewarded, interstitial, banner;
        }

        /// <summary>Whether AppLovin MAX is in the project.</summary>
        internal static bool Installed => Type("AppLovinSettings") != null;

        private static Type Type(string name) =>
            AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).FirstOrDefault(t => t != null);

        private static void Set(object target, string property, object value)
        {
            var info = target.GetType().GetProperty(property);
            if (info == null) throw new Exception($"CiAds: {target.GetType().Name}.{property} not found.");
            info.SetValue(target, value);
        }

        private static void TrySet(object target, string property, object value)
        {
            var info = target.GetType().GetProperty(property);
            if (info == null) Debug.LogWarning($"CiAds: {target.GetType().Name}.{property} not found; MAX keeps its own.");
            else info.SetValue(target, value);
        }

        // A -name=value argument; empty when it is missing or empty.
        internal static string Setting(string name)
        {
            var prefix = $"-{name}=";
            var arg = Environment.GetCommandLineArgs().FirstOrDefault(a => a.StartsWith(prefix, StringComparison.Ordinal));
            return arg?.Substring(prefix.Length).Trim() ?? "";
        }
    }
}
