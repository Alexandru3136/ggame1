using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// Plain stand-ins for a cue with no file in Resources/Audio (docs/AUDIO.md): short tones, sweeps and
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
                case Cue.Knock:
                    s.Tone(0, .07, 420, 380, Wave.Sine, .5);
                    break;
                case Cue.Button:
                    s.Tone(0, .05, 620, 900, Wave.Sine, .4);
                    break;
                case Cue.Nope:
                    s.Tone(0, .1, 415, 400, Wave.Triangle, .4);
                    s.Tone(.11, .13, 330, 315, Wave.Triangle, .4);
                    break;
                case Cue.Booster:
                    s.Tone(0, .3, 400, 1200, Wave.Sine, .4);
                    break;
                case Cue.Reward:
                    s.Tone(0, .15, Note(7), Note(7), Wave.Sine, .45);
                    s.Tone(.1, .35, Note(12), Note(12), Wave.Sine, .45);
                    break;
                case Cue.Unlock:
                    s.Tone(0, .1, Note(7), Note(7), Wave.Triangle, .4);
                    s.Tone(.08, .25, Note(12), Note(12), Wave.Triangle, .4);
                    break;
                case Cue.Beat:
                    s.Tone(0, .15, 140, 90, Wave.Triangle, .7);
                    s.Tone(.17, .15, 130, 80, Wave.Triangle, .5);
                    break;
                case Cue.Plank:
                    s.Tone(.1, .12, 230, 190, Wave.Triangle, .6);
                    s.Noise(.1, .03, .3);
                    break;
                case Cue.Wood:
                    s.Tone(.1, .2, 170, 110, Wave.Triangle, .6);
                    s.Noise(.1, .15, .5);
                    break;
                case Cue.Sack:
                    s.Noise(0, .1, .2);
                    s.Tone(.05, .15, 300, 780, Wave.Sine, .5);
                    break;
                case Cue.Gate:
                    s.Tone(0, .15, Note(0), Note(0), Wave.Triangle, .4);
                    s.Tone(.08, .2, Note(12), Note(12), Wave.Triangle, .3);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(cue));
            }
            return s.Build(Peak);
        }

        /// <summary>The notes a combo climbs: two octaves of the major pentatonic scale, from C5 to C7.</summary>
        public const int ComboNotes = 11;

        /// <summary>
        /// The combo's note, 0 to <see cref="ComboNotes"/> - 1: combo 2 is the lowest and each step climbs one; past the top
        /// it goes down and up the upper octave, as a good player's combo runs on for dozens of baskets.
        /// </summary>
        public static int ComboNote(int combo)
        {
            const int top = ComboNotes - 1;
            var step = Math.Max(0, combo - 2);
            return step <= top ? step : top - 5 + Math.Abs((step - top) % 10 - 5);
        }

        public static double ComboFrequency(int combo)
        {
            var index = ComboNote(combo);
            return Note(index / Pentatonic.Length * 12 + Pentatonic[index % Pentatonic.Length]);
        }

        private static double Note(int semitonesFromC5) => C5 * Math.Pow(2, semitonesFromC5 / 12.0);
    }
}
