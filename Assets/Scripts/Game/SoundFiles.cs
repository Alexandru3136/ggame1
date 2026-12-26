using System.Collections.Generic;
using System.Linq;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// The sounds and the tune in the build: each cue's clips in <c>Resources/Audio/&lt;Cue&gt;/</c>, one picked at
    /// random per play, never the same twice running, and the background tune as <c>Resources/Audio/Music</c>
    /// (docs/AUDIO.md). The combo's clips are a scale instead, in the order of their names (<see cref="SoundSynth.ComboNote"/>). A cue
    /// with no clips is played by <see cref="SoundSynth"/>, and with no tune there is no music.
    /// </summary>
    public static class SoundFiles
    {
        private static readonly Dictionary<Cue, AudioClip[]> cues = new Dictionary<Cue, AudioClip[]>();
        private static readonly Dictionary<Cue, int> last = new Dictionary<Cue, int>();
        private static readonly System.Random rng = new System.Random();
        private static AudioClip music;
        private static bool musicLooked;

        /// <summary>Loads every clip ahead of time, so the first of each does not hold up a frame of play.</summary>
        public static void Load()
        {
            foreach (Cue cue in System.Enum.GetValues(typeof(Cue))) Clips(cue);
        }

        /// <summary>The clip to play for a cue, or null to synthesize it.</summary>
        public static AudioClip Pick(SoundCue cue)
        {
            var clips = Clips(cue.Cue);
            if (clips.Length < 2) return clips.FirstOrDefault();
            if (cue.Cue == Cue.Combo) return clips[Mathf.Min(SoundSynth.ComboNote(cue.Step), clips.Length - 1)];
            var before = last.TryGetValue(cue.Cue, out var i) ? i : 0;
            return clips[last[cue.Cue] = (before + 1 + rng.Next(clips.Length - 1)) % clips.Length];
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

        private static AudioClip[] Clips(Cue cue)
        {
            if (!cues.TryGetValue(cue, out var clips))
                cues[cue] = clips = Resources.LoadAll<AudioClip>($"Audio/{cue}").OrderBy(c => c.name, System.StringComparer.Ordinal).ToArray();
            return clips;
        }
    }
}
