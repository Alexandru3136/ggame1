using System;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// The privacy policy link and the support email, from Resources/app_links.json, which CI builds
    /// write from the repository's PRIVACY_POLICY_URL and SUPPORT_EMAIL variables (docs/RELEASE.md).
    /// Either is empty when the build has none, and its row stays hidden.
    /// </summary>
    [Serializable]
    public sealed class AppLinks
    {
        public const string Resource = "app_links";

        public string privacyPolicyUrl = "", supportEmail = "";

        private static AppLinks current;

        /// <summary>This build's links, read once.</summary>
        public static AppLinks Current => current ??= Load();

        public bool HasPrivacyPolicy => !string.IsNullOrEmpty(privacyPolicyUrl);
        public bool HasSupport => !string.IsNullOrEmpty(supportEmail);

        public void OpenPrivacyPolicy()
        {
            if (HasPrivacyPolicy) Application.OpenURL(privacyPolicyUrl);
        }

        /// <summary>A new email to support, its subject naming the game's version and the device.</summary>
        public void EmailSupport()
        {
            if (!HasSupport) return;
            var subject = $"Cat Conveyor {Application.version} ({SystemInfo.deviceModel}, {SystemInfo.operatingSystem})";
            Application.OpenURL($"mailto:{supportEmail}?subject={Uri.EscapeDataString(subject)}");
        }

        private static AppLinks Load()
        {
            var file = Resources.Load<TextAsset>(Resource);
            return file == null ? new AppLinks() : JsonUtility.FromJson<AppLinks>(file.text) ?? new AppLinks();
        }
    }
}
