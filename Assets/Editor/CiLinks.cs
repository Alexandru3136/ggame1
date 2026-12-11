using System.IO;
using UnityEditor;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Writes the privacy policy link and the support email from the command line
    /// (-privacyPolicyUrl=…, -supportEmail=…) into Resources/app_links.json, for Settings
    /// (CatConveyor.Game.AppLinks). A release build without both still builds, with a warning:
    /// the stores refuse an app with no privacy policy link inside it.
    /// </summary>
    public static class CiLinks
    {
        private const string Path = "Assets/Resources/app_links.json";

        public static void Write(bool release)
        {
            var links = new Links { privacyPolicyUrl = CiAds.Setting("privacyPolicyUrl"), supportEmail = CiAds.Setting("supportEmail") };
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
            File.WriteAllText(Path, JsonUtility.ToJson(links));
            AssetDatabase.ImportAsset(Path);
            var missing = (links.privacyPolicyUrl.Length == 0 ? " PRIVACY_POLICY_URL" : "") + (links.supportEmail.Length == 0 ? " SUPPORT_EMAIL" : "");
            if (missing.Length == 0) Debug.Log("CiLinks: Settings link the privacy policy and support.");
            else if (release) Debug.LogWarning($"CiLinks: a release build without{missing}; the stores require the policy link in the app.");
            else Debug.Log($"CiLinks: no{missing}; Settings hide those rows.");
        }

        // The JSON's shape; the game reads it as CatConveyor.Game.AppLinks.
        private sealed class Links
        {
            public string privacyPolicyUrl, supportEmail;
        }
    }
}
