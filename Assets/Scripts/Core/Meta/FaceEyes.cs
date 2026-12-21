using System;

namespace CatConveyor.Core
{
    /// <summary>The eyes of a placeholder face, which carry most of its <see cref="Mood"/>.</summary>
    internal static class FaceEyes
    {
        private const double Apart = .36, Line = .035;

        /// <summary>The eye color at (x, y), or null where there is no eye.</summary>
        public static Rgb? Eye(FaceLook look, Mood mood, double x, double y)
        {
            if (mood == Mood.Happy) return InArc(x, y, .02, up: true) ? look.LineAt(x, y) : (Rgb?)null;
            if (mood == Mood.Sleepy) return InArc(x, y, .2, up: false) ? look.LineAt(x, y) : (Rgb?)null;
            var open = mood == Mood.Grumpy ? Math.Max(look.EyeOpen, .9) : look.EyeOpen;
            if (open < .3) return InArc(x, y, .02, up: true) ? look.LineAt(x, y) : (Rgb?)null; // A breed that always smiles.
            var eye = Open(look, open, x, y);
            if (eye == null || mood != Mood.Grumpy) return eye;
            // Heavy lids slanting down toward the nose.
            var lid = .14 + (Math.Abs(x) - Apart) * .45;
            return y > lid + .03 ? Rgb.Mix(look.Fur(x, y), Rgb.Ink, .25) : y > lid ? look.LineAt(x, y) : eye;
        }

        // A big round eye with a slit pupil and a highlight.
        private static Rgb? Open(FaceLook look, double open, double x, double y)
        {
            var dx = Math.Abs(x) - Apart;
            var dy = y - .12;
            if (Sq(dx / .19) + Sq(dy / (.2 * open)) >= 1) return null;
            var ex = x - (x < 0 ? -Apart : Apart); // The highlight sits top left on both eyes.
            if (Sq((ex + .06) / .05) + Sq((dy - .08 * open) / .05) < 1) return Rgb.White;
            return Sq(dx / .07) + Sq(dy / (.17 * open)) < 1 ? Rgb.Ink : x > 0 && look.RightEye.HasValue ? look.RightEye.Value : look.Eyes;
        }

        // Closed eyes as two arcs: the top half (^ ^, happy) or the bottom half (sleepy).
        private static bool InArc(double x, double y, double centerY, bool up)
        {
            var dx = Math.Abs(x) - Apart;
            var dy = y - centerY;
            var side = up ? dy > .04 : dy < -.04;
            return side && Math.Abs(Math.Sqrt(dx * dx + dy * dy) - .15) < Line;
        }

        private static double Sq(double v) => v * v;
    }
}
