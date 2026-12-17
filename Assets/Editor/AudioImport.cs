using UnityEditor;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// Import settings for the recorded audio in Assets/Resources/Audio (docs/AUDIO.md), so a file
    /// only has to be dropped in: the effects become small mono clips held in memory, ready at once;
    /// the background tune stays stereo and streams from the build instead of filling memory.
    /// </summary>
    public sealed class AudioImport : AssetPostprocessor
    {
        private const string Folder = "Assets/Resources/Audio/";

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(Folder)) return;
            var importer = (AudioImporter)assetImporter;
            var music = System.IO.Path.GetFileNameWithoutExtension(assetPath) == "Music"
                && System.IO.Path.GetDirectoryName(assetPath).Replace('\\', '/') + "/" == Folder;
            var settings = importer.defaultSampleSettings;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = music ? .5f : .7f;
            settings.loadType = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            importer.defaultSampleSettings = settings;
            importer.forceToMono = !music;
            importer.loadInBackground = music;
        }
    }
}
