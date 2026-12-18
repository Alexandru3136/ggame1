#if UNITY_IOS
using System.IO;
using System.Linq;
using CatConveyor.Core;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Writes into the iOS app what App Store Connect and the ads need: the game uses no encryption
    /// beyond the system's (export compliance); after MAX's own steps, the tracking question
    /// (App Tracking Transparency) in all six languages, and AppLovin's SKAdNetwork id should MAX
    /// have failed to fetch its list at build time (docs/ADS.md).
    /// </summary>
    public static class CiIosPlist
    {
        // AppLovin's own id; MAX normally adds it with the rest of its list.
        private const string AppLovinSkAdNetwork = "ludvb6z3bs.skadnetwork";
        private const string Strings = "CatConveyorStrings";

        [PostProcessBuild(100)]
        public static void OnPostprocessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            Edit(path, plist => plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false));
        }

        // MAX's steps run at int.MaxValue - 10; this one comes after them.
        [PostProcessBuild(int.MaxValue - 5)]
        public static void AfterMax(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS || !CiAds.Installed) return;
            var asksToTrack = false;
            Edit(path, plist =>
            {
                asksToTrack = plist.root.values.ContainsKey("NSUserTrackingUsageDescription");
                var items = plist.root.values.TryGetValue("SKAdNetworkItems", out var found) ? found as PlistElementArray : null;
                if (items != null && items.values.Count > 0) return;
                Debug.LogWarning("CiIosPlist: MAX added no SKAdNetwork ids (its list could not be fetched); adding AppLovin's own.");
                items = plist.root.CreateArray("SKAdNetworkItems");
                items.AddDict().SetString("SKAdNetworkIdentifier", AppLovinSkAdNetwork);
            });
            if (asksToTrack) TranslateTrackingQuestion(path);
        }

        // An InfoPlist.strings per language, as MAX writes its own (a folder reference per .lproj).
        private static void TranslateTrackingQuestion(string path)
        {
            var projectPath = PBXProject.GetPBXProjectPath(path);
            var project = new PBXProject();
            project.ReadFromFile(projectPath);
            var app = project.GetUnityMainTargetGuid();
            foreach (var language in Texts.All)
            {
                var folder = Path.Combine(Strings, Texts.Key(language) + ".lproj");
                Directory.CreateDirectory(Path.Combine(path, folder));
                var text = Texts.In(language, () => Texts.TrackingAsk).Replace("\\", "\\\\").Replace("\"", "\\\"");
                File.WriteAllText(Path.Combine(path, folder, "InfoPlist.strings"), $"\"NSUserTrackingUsageDescription\" = \"{text}\";\n");
                if (project.FindFileGuidByProjectPath(folder) == null)
                    project.AddFileToBuild(app, project.AddFolderReference(folder, folder));
            }
            project.WriteToFile(projectPath);
            Debug.Log($"CiIosPlist: the tracking question in {string.Join(", ", Texts.All.Select(Texts.Key))}.");
        }

        private static void Edit(string path, System.Action<PlistDocument> change)
        {
            var file = Path.Combine(path, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(file);
            change(plist);
            plist.WriteToFile(file);
        }
    }
}
#endif
