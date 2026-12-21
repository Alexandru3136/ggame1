using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// Placeholder sounds synthesized from code until the final audio exists: short tones, sweeps and
    /// noise bursts, mono samples in [-1, 1] that start and end at silence. Engine-free, so tests can
    /// check them; the game turns them into audio clips.
    /// </summary>
    public static class SoundSynth
    {
        public const int DefaultRate = 44100;
        private const double Peak = .9, C5 = 523.25;
        private static readonly int[] Pentatonic = { 0, 2, 4, 7, 9 };

        public static float[] Samples(Cue cue, int step = 0, int sampleRate = DefaultRate)
        {
            var s = new SynthBuffer(sampleRate);
            switch (cue)
            {
                case Cue.Click:
                    s.Tone(0, .03, 1800, 1100, Wave.Sine, .5);
                    s.Noise(0, .012, .15);
                    break;
                case Cue.CrateOpen:
                    s.Tone(0, .12, 260, 140, Wave.Sine, .7);
                    s.Noise(0, .03, .25);
                    break;
                case Cue.Drop:
                    s.Tone(0, .09, 700, 330, Wave.Sine, .6);
                    break;
                case Cue.Lid:
                    s.Tone(0, .05, 520, 480, Wave.Square, .25);
                    s.Tone(.06, .08, 780, 760, Wave.Square, .22);
                    break;
                case Cue.Combo:
                    var f = ComboFrequency(step);
                    s.Tone(0, .18, f, f, Wave.Triangle, .5);
                    s.Tone(0, .18, 2 * f, 2 * f, Wave.Sine, .15);
                    break;
                case Cue.Win:
                    var notes = new[] { 0, 4, 7, 12 };
                    for (var i = 0; i < notes.Length; i++)
                        s.Tone(i * .11, i == notes.Length - 1 ? .4 : .14, Note(notes[i]), Note(notes[i]), Wave.Triangle, .45);
                    break;
                case Cue.Crack: // Ice breaking: a bright snap and a falling glassy ring.
                    s.Noise(0, .04, .5);
                    s.Tone(0, .05, 3400, 2100, Wave.Square, .18);
                    s.Tone(.02, .14, 2600, 1700, Wave.Sine, .35);
                    break;
                case Cue.Lose:
                    s.Tone(0, .22, Note(-5), Note(-5), Wave.Triangle, .45);
                    s.Tone(.22, .45, Note(-9), Note(-10), Wave.Triangle, .45);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(cue));
            }
            return s.Build(Peak);
        }

        /// <summary>The combo note: combo 2 is C5, and each step climbs the major pentatonic scale.</summary>
        public static double ComboFrequency(int combo)
        {
            var index = Math.Max(0, Math.Min(combo - 2, 12));
            return Note(index / Pentatonic.Length * 12 + Pentatonic[index % Pentatonic.Length]);
        }

        private static double Note(int semitonesFromC5) => C5 * Math.Pow(2, semitonesFromC5 / 12.0);
    }
}
