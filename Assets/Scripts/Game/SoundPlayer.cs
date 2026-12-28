using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Plays cues through a few audio sources: a clip from the build when it has one (<see cref="SoundFiles"/>),
    /// else a <see cref="SoundSynth"/> clip, built the first time it is played. The frequent knocks and clicks
    /// vary their pitch by 3–6% either way, so a run of them does not sound like one sample repeating; the
    /// others keep their notes, which are in tune with the music. A cue is not played twice within
    /// <see cref="SameGap"/>: nine cats landing together are a few clicks, not one loud one.
    /// </summary>
    public sealed class SoundPlayer
    {
        private const int Voices = 16; // Room for a long win or combo over the drops of a full belt.
        private const float MinVary = .03f, MaxVary = .06f, SameGap = .035f;
        private readonly AudioSource[] sources = new AudioSource[Voices];
        private readonly Dictionary<(Cue, int), AudioClip> clips = new Dictionary<(Cue, int), AudioClip>();
        private readonly Dictionary<Cue, float> played = new Dictionary<Cue, float>();
        private readonly System.Random rng = new System.Random();
        private int next;

        public SoundPlayer(GameObject host)
        {
            for (var i = 0; i < Voices; i++)
            {
                var source = sources[i] = host.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0; // UI-style sound: the same in both ears wherever the camera is.
            }
            // The scene is built from code and its camera has no ears: without a listener Unity plays nothing at all.
            if (Object.FindFirstObjectByType<AudioListener>() == null) host.AddComponent<AudioListener>();
            SoundFiles.Load();
        }

        /// <param name="volume">0..1, on top of the cue's own level.</param>
        public void Play(SoundCue cue, float volume = 1)
        {
            var now = Time.unscaledTime;
            if (played.TryGetValue(cue.Cue, out var before) && now - before < SameGap) return;
            played[cue.Cue] = now;
            var clip = SoundFiles.Pick(cue);
            var key = (cue.Cue, cue.Step);
            if (clip == null && !clips.TryGetValue(key, out clip))
            {
                var samples = SoundSynth.Samples(cue.Cue, cue.Step);
                clip = AudioClip.Create($"{cue.Cue} {cue.Step}", samples.Length, 1, SoundSynth.DefaultRate, false);
                clip.SetData(samples, 0);
                clips[key] = clip;
            }
            var source = Free();
            source.clip = clip;
            source.volume = volume;
            source.pitch = Varies(cue.Cue) ? Vary() : 1;
            source.Play();
        }

        private static bool Varies(Cue cue) =>
            cue == Cue.Click || cue == Cue.Knock || cue == Cue.CrateOpen || cue == Cue.Drop || cue == Cue.Crack || cue == Cue.Button || cue == Cue.Plank || cue == Cue.Wood;

        // 1 ± 3..6%: never so close to 1 that two in a row sound the same.
        private float Vary()
        {
            var amount = MinVary + (MaxVary - MinVary) * (float)rng.NextDouble();
            return rng.Next(2) == 0 ? 1 - amount : 1 + amount;
        }

        // A source that is not playing, or else the one used longest ago (its sound is the oldest).
        private AudioSource Free()
        {
            for (var i = 0; i < Voices; i++)
            {
                var source = sources[(next + i) % Voices];
                if (source.isPlaying) continue;
                next = (next + i + 1) % Voices;
                return source;
            }
            var oldest = sources[next];
            next = (next + 1) % Voices;
            return oldest;
        }
    }
}
