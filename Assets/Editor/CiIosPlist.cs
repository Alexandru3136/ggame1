#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Writes into the iOS app's Info.plist what App Store Connect would otherwise ask on every build:
    /// the game uses no encryption beyond the system's (export compliance).
    /// </summary>
    public static class CiIosPlist
    {
        [PostProcessBuild(100)]
        public static void OnPostprocessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            var file = Path.Combine(path, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(file);
            plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            plist.WriteToFile(file);
        }
    }
}
#endif
