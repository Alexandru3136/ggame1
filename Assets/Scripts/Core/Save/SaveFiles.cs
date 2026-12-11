using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CatConveyor.Core
{
    /// <summary>Where a loaded save came from.</summary>
    public enum SaveSource
    {
        /// <summary>No save file at all: a new player.</summary>
        None,
        /// <summary>The save itself.</summary>
        Main,
        /// <summary>The save was unreadable; the one before it was used.</summary>
        Backup,
        /// <summary>The save was unreadable; a write that a crash cut short was used.</summary>
        Unfinished,
        /// <summary>Save files exist but none could be read: progress is lost.</summary>
        Lost,
    }

    /// <summary>
    /// The save's files in one folder: <c>save.json</c>, the save before it in <c>save.bak</c>, and
    /// <c>save.json.tmp</c> while a write is under way.
    /// <list type="bullet">
    /// <item>A write goes to the temporary file, is flushed to the disk, then replaces the save, and
    /// the old save becomes the backup. A crash or power cut never leaves only a half-written save.</item>
    /// <item>A load tries the save, then the backup, then the temporary file. An unreadable save is
    /// moved aside (<c>save.unreadable-*.json</c>), so the backup stays the last good save.</item>
    /// </list>
    /// </summary>
    public sealed class SaveFiles
    {
        private readonly string folder;

        public SaveFiles(string folder) => this.folder = folder;

        public string Main => Path.Combine(folder, "save.json");
        public string Backup => Path.Combine(folder, "save.bak");
        public string Temp => Main + ".tmp";

        /// <summary>Something went wrong but play goes on; for the log.</summary>
        public event Action<string> Warning;

        /// <summary>The newest readable save and where it came from; a new save when there is none.</summary>
        public (SaveData Save, SaveSource From) Load()
        {
            var tried = false;
            foreach (var (path, source) in new[] { (Main, SaveSource.Main), (Backup, SaveSource.Backup), (Temp, SaveSource.Unfinished) })
            {
                if (!File.Exists(path)) continue;
                tried = true;
                try
                {
                    var save = SaveJson.Read(File.ReadAllText(path, Encoding.UTF8));
                    if (source != SaveSource.Main) Warning?.Invoke($"Save loaded from {Path.GetFileName(path)}.");
                    return (save, source);
                }
                catch (Exception e) when (e is FormatException || e is IOException || e is UnauthorizedAccessException)
                {
                    Warning?.Invoke($"{Path.GetFileName(path)} unreadable: {e.Message}");
                    if (source == SaveSource.Main) SetAside(path);
                }
            }
            return (new SaveData(), tried ? SaveSource.Lost : SaveSource.None);
        }

        /// <summary>Writes the save, keeping the one before it as the backup.</summary>
        public void Write(SaveData save)
        {
            var bytes = new UTF8Encoding(false).GetBytes(SaveJson.Write(save));
            using (var stream = new FileStream(Temp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true); // Past the OS cache: a power cut must not leave an empty file behind the rename.
            }
            if (!File.Exists(Main))
            {
                File.Move(Temp, Main);
                return;
            }
            try
            {
                File.Replace(Temp, Main, Backup);
            }
            catch (Exception e) when (e is PlatformNotSupportedException || e is IOException)
            {
                // Some file systems cannot replace atomically: the backup and the temporary file stay
                // readable at every step.
                File.Copy(Main, Backup, true);
                File.Copy(Temp, Main, true);
                File.Delete(Temp);
            }
        }

        // Moves an unreadable save out of the way, so the next write does not rotate it into the
        // backup over the good one.
        private void SetAside(string path)
        {
            try { File.Move(path, Path.Combine(folder, $"save.unreadable-{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}.json")); }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Warning?.Invoke($"Unreadable save not set aside: {e.Message}"); // A full disk must not stop the game.
            }
        }
    }
}
