using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    internal enum Wave { Sine, Square, Triangle }

    /// <summary>Mixes enveloped tones and noise bursts into one buffer for <see cref="SoundSynth"/>.</summary>
    internal sealed class SynthBuffer
    {
        private const double Attack = .005;

        private readonly int rate;
        private readonly List<double> mix = new List<double>();
        private readonly Rng noise = new Rng(0x50D5UL); // Fixed seed: a sound is the same every time.

        public SynthBuffer(int sampleRate)
        {
            if (sampleRate < 8000) throw new ArgumentOutOfRangeException(nameof(sampleRate));
            rate = sampleRate;
        }

        /// <summary>A tone from <paramref name="start"/> s for <paramref name="duration"/> s, sweeping between two frequencies.</summary>
        public void Tone(double start, double duration, double fromHz, double toHz, Wave wave, double gain)
        {
            var phase = 0.0;
            Add(start, duration, (t, i) =>
            {
                phase += 2 * Math.PI * (fromHz + (toHz - fromHz) * t / duration) / rate;
                return gain * Shape(wave, phase);
            });
        }

        public void Noise(double start, double duration, double gain) =>
            Add(start, duration, (t, i) => gain * (noise.NextDouble() * 2 - 1));

        /// <summary>The mix, scaled down if needed so no sample goes past <paramref name="peak"/>.</summary>
        public float[] Build(double peak)
        {
            var max = 0.0;
            foreach (var v in mix) max = Math.Max(max, Math.Abs(v));
            var scale = max > peak ? peak / max : 1;
            var samples = new float[mix.Count];
            for (var i = 0; i < samples.Length; i++) samples[i] = (float)(mix[i] * scale);
            return samples;
        }

        // Adds a voice with a short fade in and a decay to silence at its end, so nothing clicks.
        private void Add(double start, double duration, Func<double, int, double> voice)
        {
            var first = (int)(start * rate);
            var count = (int)(duration * rate);
            while (mix.Count < first + count) mix.Add(0);
            for (var i = 0; i < count; i++)
            {
                var t = (double)i / rate;
                var envelope = Math.Min(1, t / Attack) * Math.Pow(1 - (double)i / count, 2);
                mix[first + i] += voice(t, i) * envelope;
            }
        }

        private static double Shape(Wave wave, double phase)
        {
            switch (wave)
            {
                case Wave.Square: return Math.Tanh(3 * Math.Sin(phase)); // Soft square: fewer harsh overtones.
                case Wave.Triangle: return 2 / Math.PI * Math.Asin(Math.Sin(phase));
                default: return Math.Sin(phase);
            }
        }
    }
}
