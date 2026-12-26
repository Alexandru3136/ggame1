using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class SoundSynthTests
    {
        private static Cue[] Cues => (Cue[])Enum.GetValues(typeof(Cue));

        [TestCaseSource(nameof(Cues))]
        public void EverySoundIsShortAudibleAndStartsAndEndsAtSilence(Cue cue)
        {
            var samples = SoundSynth.Samples(cue, 3);
            var seconds = samples.Length / (double)SoundSynth.DefaultRate;
            Assert.That(seconds, Is.InRange(.02, .8));
            Assert.That(samples.Max(Math.Abs), Is.InRange(.1f, .9f + 1e-6f));
            Assert.That(Math.Abs(samples[0]), Is.LessThan(.02f), "no click at the start");
            Assert.That(Math.Abs(samples[samples.Length - 1]), Is.LessThan(.02f), "no click at the end");
            Assert.That(SoundSynth.Samples(cue, 3), Is.EqualTo(samples), "the same every time");
        }

        [Test]
        public void TheComboNoteClimbsWithTheCombo()
        {
            var notes = Enumerable.Range(2, 10).Select(SoundSynth.ComboFrequency).ToList();
            Assert.That(notes[0], Is.EqualTo(523.25).Within(.01), "combo 2 is C5");
            for (var i = 1; i < notes.Count; i++) Assert.That(notes[i], Is.GreaterThan(notes[i - 1]));
            var far = Enumerable.Range(12, 60).Select(SoundSynth.ComboNote).ToList();
            Assert.That(far, Is.All.InRange(5, SoundSynth.ComboNotes - 1), "a long combo stays in the upper octave");
            for (var i = 1; i < far.Count; i++) Assert.That(Math.Abs(far[i] - far[i - 1]), Is.EqualTo(1), "and moves by a step each time");
            Assert.That(Crossings(SoundSynth.Samples(Cue.Combo, 6)), Is.GreaterThan(Crossings(SoundSynth.Samples(Cue.Combo, 2))));
        }

        [Test]
        public void TheSampleRateSetsTheLength()
        {
            var full = SoundSynth.Samples(Cue.Win);
            var half = SoundSynth.Samples(Cue.Win, sampleRate: SoundSynth.DefaultRate / 2);
            Assert.That(half.Length, Is.EqualTo(full.Length / 2).Within(2));
            Assert.Throws<ArgumentOutOfRangeException>(() => SoundSynth.Samples(Cue.Win, sampleRate: 100));
        }

        private static int Crossings(float[] samples) =>
            Enumerable.Range(1, samples.Length - 1).Count(i => samples[i - 1] < 0 != samples[i] < 0);
    }
}
