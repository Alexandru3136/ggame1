using System;
using System.IO;
using System.Linq;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>v0.1 analytics: each event goes to the console and, as one JSON line, to a local file.</summary>
    public sealed class LocalAnalytics : IAnalytics
    {
        private readonly string path = Path.Combine(Application.persistentDataPath, "analytics.jsonl");

        public void Log(AnalyticsEvent e)
        {
            Debug.Log("[analytics] " + e);
            var fields = e.Parameters.Select(p => $",\"{p.Key}\":\"{p.Value}\"");
            var line = $"{{\"t\":\"{DateTime.UtcNow:o}\",\"event\":\"{e.Name}\"{string.Concat(fields)}}}";
            try { File.AppendAllText(path, line + "\n"); }
            catch (IOException ex) { Debug.LogWarning("analytics log not written: " + ex.Message); }
        }
    }
}
