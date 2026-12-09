using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>Plays <see cref="SoundSynth"/> cues through one audio source, building each clip the first time it is played.</summary>
    public sealed class SoundPlayer
    {
        private readonly AudioSource source;
        private readonly Dictionary<(Cue, int), AudioClip> clips = new Dictionary<(Cue, int), AudioClip>();

        public SoundPlayer(GameObject host)
        {
            source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0; // UI-style sound: the same in both ears wherever the camera is.
        }

        public void Play(SoundCue cue)
        {
            var key = (cue.Cue, cue.Step);
            if (!clips.TryGetValue(key, out var clip))
            {
                var samples = SoundSynth.Samples(cue.Cue, cue.Step);
                clip = AudioClip.Create($"{cue.Cue} {cue.Step}", samples.Length, 1, SoundSynth.DefaultRate, false);
                clip.SetData(samples, 0);
                clips[key] = clip;
            }
            source.PlayOneShot(clip, cue.Cue == Cue.Click ? .5f : 1f); // Three clicks land at once on a tap.
        }
    }
}
