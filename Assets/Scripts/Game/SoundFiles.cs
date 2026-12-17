using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Recorded sounds and music, when they are in the build: each cue's clips in
    /// <c>Resources/Audio/&lt;Cue&gt;/</c>, one picked at random per play, and the background tune as
    /// <c>Resources/Audio/Music</c> (docs/AUDIO.md). A cue with no clips is played by <see cref="SoundSynth"/>,
    /// and with no tune there is no music.
    /// </summary>
    public static class SoundFiles
    {
        private static readonly Dictionary<Cue, AudioClip[]> cues = new Dictionary<Cue, AudioClip[]>();
        private static readonly System.Random rng = new System.Random();
        private static AudioClip music;
        private static bool musicLooked;

        /// <summary>One of the cue's recorded clips, or null to synthesize it.</summary>
        public static AudioClip Pick(Cue cue)
        {
            if (!cues.TryGetValue(cue, out var clips))
                cues[cue] = clips = Resources.LoadAll<AudioClip>($"Audio/{cue}");
            return clips.Length == 0 ? null : clips[rng.Next(clips.Length)];
        }

        /// <summary>The background tune, or null when the build has none.</summary>
        public static AudioClip Music
        {
            get
            {
                if (!musicLooked) music = Resources.Load<AudioClip>("Audio/Music");
                musicLooked = true;
                return music;
            }
        }
    }
}
