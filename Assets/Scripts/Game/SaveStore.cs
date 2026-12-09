using System;
using System.IO;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Keeps <see cref="SaveData"/> in <c>save.json</c> under <see cref="Application.persistentDataPath"/>.
    /// Writes go to a temporary file first, so a crash mid-write never leaves a half-written save.
    /// A save that cannot be read is copied aside (<c>save.unreadable-*.json</c>) before anything replaces it.
    /// </summary>
    public static class SaveStore
    {
        private const string LegacyLevelKey = "level";

        private static string Folder => Application.persistentDataPath;
        private static string FilePath => Path.Combine(Folder, "save.json");

        public static SaveData Load()
        {
            if (!File.Exists(FilePath)) return FromLegacyPrefs();
            try
            {
                return SaveJson.Read(File.ReadAllText(FilePath));
            }
            catch (Exception e) when (e is FormatException || e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Save unreadable, starting fresh and keeping it aside: {e.Message}");
                try { File.Copy(FilePath, Path.Combine(Folder, $"save.unreadable-{DateTime.UtcNow:yyyyMMdd-HHmmss}.json"), true); }
                catch (Exception copy) when (copy is IOException || copy is UnauthorizedAccessException)
                {
                    Debug.LogWarning($"Unreadable save not kept aside: {copy.Message}"); // A full disk must not stop the game.
                }
                return new SaveData();
            }
        }

        /// <summary>Writes the save; a failure (full disk, no access) is logged and play goes on.</summary>
        public static void Save(SaveData save)
        {
            try { Write(save); }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Save not written: {e.Message}");
            }
        }

        private static void Write(SaveData save)
        {
            var temp = FilePath + ".tmp";
            File.WriteAllText(temp, SaveJson.Write(save));
            if (!File.Exists(FilePath)) { File.Move(temp, FilePath); return; }
            try
            {
                File.Replace(temp, FilePath, null);
            }
            catch (Exception e) when (e is PlatformNotSupportedException || e is IOException)
            {
                File.Copy(temp, FilePath, true); // Some file systems cannot replace atomically.
                File.Delete(temp);
            }
        }

        // The first prototype kept only the reached level, in PlayerPrefs.
        private static SaveData FromLegacyPrefs() =>
            new SaveData { Level = Mathf.Max(1, PlayerPrefs.GetInt(LegacyLevelKey, 1)) };
    }
}
