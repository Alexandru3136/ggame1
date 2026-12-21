#if UNITY_IOS
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Makes the release iPhone project ready to sign in CI: the team and the App Store profile that
    /// builds.yml reads from the IOS_PROVISIONING_PROFILE_BASE64 secret (-appleTeamId, -iosProfileId),
    /// with manual signing by the Apple Distribution certificate. Without them the project stays
    /// unsigned, to sign in Xcode by hand (docs/RELEASE.md, *iOS*).
    /// </summary>
    public static class CiIosSigning
    {
        private const string Identity = "Apple Distribution";

        private static string Team => CiAds.Setting("appleTeamId");
        private static string Profile => CiAds.Setting("iosProfileId");
        private static bool Signed => Team.Length > 0 && Profile.Length > 0 && PlayerSettings.iOS.sdkVersion == iOSSdkVersion.DeviceSDK;

        /// <summary>Called by a release build; a test build is for the simulator and never signed.</summary>
        public static void SetUp()
        {
            if (!Signed)
            {
                Debug.Log("CiIosSigning: no App Store profile; sign the iPhone project in Xcode.");
                return;
            }
            PlayerSettings.iOS.appleDeveloperTeamID = Team;
            PlayerSettings.iOS.appleEnableAutomaticSigning = false;
            PlayerSettings.iOS.iOSManualProvisioningProfileID = Profile;
            PlayerSettings.iOS.iOSManualProvisioningProfileType = ProvisioningProfileType.Distribution;
            Debug.Log($"CiIosSigning: team {Team}, App Store profile {Profile}.");
        }

        // Unity names a development identity; the App Store profile needs the distribution one. The
        // framework is signed by the same certificate and needs no profile.
        [PostProcessBuild(50)]
        public static void OnPostprocessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS || !Signed) return;
            var projectPath = PBXProject.GetPBXProjectPath(path);
            var project = new PBXProject();
            project.ReadFromFile(projectPath);
            foreach (var guid in new[] { project.GetUnityMainTargetGuid(), project.GetUnityFrameworkTargetGuid() })
            {
                project.SetBuildProperty(guid, "CODE_SIGN_STYLE", "Manual");
                project.SetBuildProperty(guid, "DEVELOPMENT_TEAM", Team);
                project.SetBuildProperty(guid, "CODE_SIGN_IDENTITY", Identity);
                project.SetBuildProperty(guid, "CODE_SIGN_IDENTITY[sdk=iphoneos*]", Identity);
            }
            var app = project.GetUnityMainTargetGuid();
            project.SetBuildProperty(app, "PROVISIONING_PROFILE_SPECIFIER", Profile);
            project.SetBuildProperty(project.GetUnityFrameworkTargetGuid(), "PROVISIONING_PROFILE_SPECIFIER", "");
            project.WriteToFile(projectPath);
        }
    }
}
#endif
