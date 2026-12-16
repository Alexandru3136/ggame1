using System;
using System.IO;
using System.Linq;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// v0.1 analytics: each event goes, as one JSON line, to a local file, and in the editor and test
    /// builds to the console too. Past <see cref="MaxBytes"/> the file becomes the old one, which keeps
    /// the last stretch and caps what the game keeps on the phone at twice that.
    /// </summary>
    public sealed class LocalAnalytics : IAnalytics
    {
        public const long MaxBytes = 512 * 1024;
        private readonly string path = Path.Combine(Application.persistentDataPath, "analytics.jsonl");
        private readonly string old = Path.Combine(Application.persistentDataPath, "analytics.old.jsonl");

        public void Log(AnalyticsEvent e)
        {
#if UNITY_EDITOR || TEST_BUILD // As TestBuild.On, which is a constant.
            Debug.Log("[analytics] " + e);
#endif
            var fields = e.Parameters.Select(p => $",\"{p.Key}\":\"{p.Value}\"");
            var line = $"{{\"t\":\"{DateTime.UtcNow:o}\",\"event\":\"{e.Name}\"{string.Concat(fields)}}}";
            try
            {
                if (File.Exists(path) && new FileInfo(path).Length > MaxBytes)
                {
                    File.Delete(old);
                    File.Move(path, old);
                }
                File.AppendAllText(path, line + "\n");
            }
            catch (IOException ex) { Debug.LogWarning("analytics log not written: " + ex.Message); }
        }
    }
}
