using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Keeps <see cref="SaveData"/> under <see cref="Application.persistentDataPath"/>, with a backup
    /// of the save before it (<see cref="SaveFiles"/>).
    /// </summary>
    public static class SaveStore
    {
        private const string LegacyLevelKey = "level";

        private static SaveFiles files;

        private static SaveFiles Files
        {
            get
            {
                if (files != null) return files;
                files = new SaveFiles(Application.persistentDataPath);
                files.Warning += message => Debug.LogWarning($"Save: {message}");
                return files;
            }
        }

        /// <summary>The save, and where it came from: the player is told when a backup stood in.</summary>
        public static (SaveData Save, SaveSource From) Load()
        {
            var (save, from) = Files.Load();
            return from == SaveSource.None ? (FromLegacyPrefs(), from) : (save, from);
        }

        /// <summary>Writes the save; a failure (full disk, no access) is logged and play goes on.</summary>
        public static void Save(SaveData save)
        {
            try { Files.Write(save); }
            catch (System.Exception e) when (e is System.IO.IOException || e is System.UnauthorizedAccessException)
            {
                Debug.LogWarning($"Save not written: {e.Message}");
            }
        }

        // The first prototype kept only the reached level, in PlayerPrefs.
        private static SaveData FromLegacyPrefs() =>
            new SaveData { Level = Mathf.Max(1, PlayerPrefs.GetInt(LegacyLevelKey, 1)) };
    }
}
