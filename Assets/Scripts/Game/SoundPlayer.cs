using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Plays cues through a few audio sources: a recorded clip when the build has one (<see cref="SoundFiles"/>),
    /// else a <see cref="SoundSynth"/> clip, built the first time it is played. The frequent knocks and clicks
    /// vary their pitch by 3–6% either way, so a run of them does not sound like one sample repeating; the
    /// musical cues (combo, win, loss) keep their exact notes.
    /// </summary>
    public sealed class SoundPlayer
    {
        private const int Voices = 8;
        private const float MinVary = .03f, MaxVary = .06f;
        private readonly AudioSource[] sources = new AudioSource[Voices];
        private readonly Dictionary<(Cue, int), AudioClip> clips = new Dictionary<(Cue, int), AudioClip>();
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
        }

        /// <param name="volume">0..1, on top of the cue's own level.</param>
        /// <param name="pitch">The base pitch, before the variation.</param>
        public void Play(SoundCue cue, float volume = 1, float pitch = 1)
        {
            var clip = SoundFiles.Pick(cue.Cue);
            // A recorded combo climbs a semitone per step, as the synthesized one climbs its scale.
            if (clip != null && cue.Cue == Cue.Combo) pitch *= Mathf.Pow(2, Mathf.Min(cue.Step, 12) / 12f);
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
            source.volume = volume * (cue.Cue == Cue.Click ? .5f : 1f); // Three clicks land at once on a tap.
            source.pitch = pitch * (Musical(cue.Cue) ? 1 : Vary());
            source.Play();
        }

        private static bool Musical(Cue cue) => cue == Cue.Combo || cue == Cue.Win || cue == Cue.Lose;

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
