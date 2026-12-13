using System;

namespace CatConveyor.Machine
{
    /// <summary>
    /// The shapes of the game's small animations, as functions of progress t from 0 to 1 (values
    /// outside are clamped): the pop of a crate or basket that leaves, the grow of one that appears,
    /// the slide into a new place, the wobble of a sleeping crate, and the rise and fade of a
    /// floating text. Timings live with the views; these only give the curve.
    /// </summary>
    public static class Tween
    {
        /// <summary>Fast start, soft stop.</summary>
        public static float EaseOut(float t)
        {
            t = Clamp(t);
            var u = 1 - t;
            return 1 - u * u * u;
        }

        /// <summary>Scale of a leaving object: swells to 1.2 by t = .35, then shrinks to nothing.</summary>
        public static float PopOut(float t)
        {
            t = Clamp(t);
            return t < .35f ? 1 + .2f * t / .35f : 1.2f * (1 - (t - .35f) / .65f);
        }

        /// <summary>Scale of an appearing object, from <paramref name="from"/> to 1 with a small overshoot.</summary>
        public static float PopIn(float t, float from)
        {
            t = Clamp(t);
            const float c = 1.7f;
            var u = t - 1;
            var back = 1 + (c + 1) * u * u * u + c * u * u; // Ease-out-back: passes 1, settles on 1.
            return from + (1 - from) * back;
        }

        /// <summary>Tilt of a wobbling object, in degrees: four swings that die out.</summary>
        public static float Wobble(float t)
        {
            t = Clamp(t);
            return (float)Math.Sin(t * Math.PI * 4) * 7f * (1 - t);
        }

        /// <summary>How far a floating text has risen, as a fraction of its full rise.</summary>
        public static float Rise(float t) => EaseOut(t);

        /// <summary>A floating text's opacity: full for the first half, then fading out.</summary>
        public static float Fade(float t)
        {
            t = Clamp(t);
            return t < .5f ? 1 : 1 - (t - .5f) / .5f;
        }

        /// <summary>The height of a flying coin's arc above the straight line, as a fraction of its peak.</summary>
        public static float Arc(float t)
        {
            t = Clamp(t);
            return 4 * t * (1 - t);
        }

        /// <summary>
        /// The height of a hop above the straight line, as a fraction of its peak: a slow rise to the peak at
        /// <paramref name="apex"/>, then a faster fall, so a late apex lands with a decided drop.
        /// </summary>
        public static float Hop(float t, float apex)
        {
            t = Clamp(t);
            var u = t < apex ? (apex - t) / apex : (t - apex) / (1 - apex);
            return 1 - u * u;
        }

        /// <summary>The vertical stretch of a falling ball: 1 until <paramref name="from"/>, then up to 1 + amount at the touch.</summary>
        public static float Stretch(float t, float from, float amount)
        {
            t = Clamp(t);
            return t <= from ? 1 : 1 + amount * (t - from) / (1 - from);
        }

        /// <summary>
        /// The vertical scale of a ball after it lands: squashed by <paramref name="depth"/> at the touch,
        /// past 1 once (a small rebound), settled on 1 at t = 1.
        /// </summary>
        public static float Land(float t, float depth)
        {
            t = Clamp(t);
            var u = 1 - t;
            return 1 - depth * u * u * (float)Math.Cos(t * Math.PI * 1.5);
        }

        /// <summary>
        /// The height of a face changing mood, as a blink: down to 1 - <paramref name="depth"/> halfway (where
        /// the new face is swapped in) and back to 1.
        /// </summary>
        public static float Blink(float t, float depth) => 1 - depth * (float)Math.Sin(Clamp(t) * Math.PI);

        /// <summary>
        /// The share of <paramref name="total"/> paid once <paramref name="arrived"/> of
        /// <paramref name="coins"/> flying coins have landed; the last coin pays the rest.
        /// </summary>
        public static int Paid(int total, int coins, int arrived)
        {
            if (coins <= 0) throw new ArgumentOutOfRangeException(nameof(coins));
            if (arrived >= coins) return total;
            return arrived <= 0 ? 0 : total * arrived / coins;
        }

        private static float Clamp(float t) => t < 0 ? 0 : t > 1 ? 1 : t;
    }
}
