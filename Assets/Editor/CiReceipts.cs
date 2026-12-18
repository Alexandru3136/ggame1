using System;
using System.IO;
using CatConveyor.Core;
using UnityEditor;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Writes the Google Play license key from the command line (-googlePlayKey=…, the
    /// GOOGLE_PLAY_PUBLIC_KEY variable) into Resources/receipt_key.json, which Android purchases are
    /// checked against (CatConveyor.Billing.UnityPurchaseService). An Android release build without a
    /// key fails: it would hand out whatever a patched store reports. A test build goes on without one.
    /// </summary>
    public static class CiReceipts
    {
        private const string Path = "Assets/Resources/receipt_key.json";

        public static void Write(bool release)
        {
            var key = CiAds.Setting("googlePlayKey");
            if (ReceiptKey.Parse(key) == null)
            {
                if (release)
                    throw new Exception("CiReceipts: an Android release build needs GOOGLE_PLAY_PUBLIC_KEY, the license key from Play Console (docs/BILLING.md).");
                Debug.Log(key.Length == 0
                    ? "CiReceipts: no GOOGLE_PLAY_PUBLIC_KEY; this test build does not check receipts."
                    : "CiReceipts: GOOGLE_PLAY_PUBLIC_KEY is not a public key; this test build does not check receipts.");
                key = "";
            }
            else Debug.Log("CiReceipts: Google Play purchases are checked against the license key.");
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
            File.WriteAllText(Path, JsonUtility.ToJson(new KeyFile { googlePlayKey = key }));
            AssetDatabase.ImportAsset(Path);
        }

        // The JSON's shape; the game reads the same field.
        private sealed class KeyFile
        {
            public string googlePlayKey;
        }
    }
}
