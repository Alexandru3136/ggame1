using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Small animations on one object, each after an optional delay: slide to a new place, pop out
    /// (swell, shrink, then destroy the object or hand it back), pop in (grow from a smaller size) and wobble.
    /// Curves come from <see cref="Tween"/>.
    /// </summary>
    public sealed class Motion : MonoBehaviour
    {
        public const float SlideTime = .28f, PopTime = .3f, GrowTime = .35f, WobbleTime = .4f;

        /// <summary>
        /// "Reduce motion" (Settings, or the phone's own setting): no wobbles, bounces, squashes or shakes, and
        /// floating texts fade where they are. Moves that show where a cat goes stay.
        /// </summary>
        public static bool Calm { get; set; }

        private const float Idle = float.MinValue;
        private Vector3 slideFrom, slideTo;
        private float slideAt = Idle, popAt = Idle, growAt = Idle, wobbleAt = Idle, growFrom, wobbleShare = 1;
        private Vector3 full; // The size it grows to.
        private Quaternion rest;
        private Vector3 popScale = Vector3.one;
        private System.Action<GameObject> popped; // Takes the object back after a pop; null destroys it.

        /// <summary>Moves <paramref name="t"/> to <paramref name="to"/> (local) after <paramref name="delay"/> seconds.</summary>
        public static void Slide(Transform t, Vector3 to, float delay = 0)
        {
            if ((t.localPosition - to).sqrMagnitude < 1e-6f) return;
            var m = Of(t);
            if (m.slideAt != Idle && m.slideTo == to) return; // Already on its way there.
            m.slideFrom = t.localPosition;
            m.slideTo = to;
            m.slideAt = -delay;
        }

        /// <summary>
        /// Swells and shrinks <paramref name="go"/> away after <paramref name="delay"/> seconds, then
        /// destroys it, or gives it to <paramref name="done"/> to keep for reuse.
        /// </summary>
        public static void PopOut(GameObject go, float delay = 0, System.Action<GameObject> done = null)
        {
            foreach (var c in go.GetComponentsInChildren<Collider>()) c.enabled = false; // It no longer takes taps.
            var m = Of(go.transform);
            m.popScale = go.transform.localScale; // A small ball swells from its own size, not from 1.
            m.popAt = -delay;
            m.popped = done;
        }

        /// <summary>Ends every animation on <paramref name="t"/> where it is, as before the object is reused.</summary>
        public static void Stop(Transform t)
        {
            if (!t.TryGetComponent<Motion>(out var m)) return;
            m.slideAt = m.popAt = m.growAt = m.wobbleAt = Idle;
            m.popped = null;
        }

        /// <summary>Grows <paramref name="t"/> from <paramref name="from"/> of its size after <paramref name="delay"/> seconds, with a small overshoot.</summary>
        public static void PopIn(Transform t, float from, float delay = 0)
        {
            var m = Of(t);
            if (m.growAt == Idle) m.full = t.localScale;
            m.growFrom = from;
            m.growAt = -delay;
            t.localScale = m.full * from;
        }

        /// <summary>Rocks <paramref name="t"/> from side to side for a moment.</summary>
        public static void Wobble(Transform t, float share = 1)
        {
            if (Calm) return;
            var m = Of(t);
            if (m.wobbleAt == Idle) m.rest = t.localRotation;
            m.wobbleAt = 0;
            m.wobbleShare = share;
        }

        private static Motion Of(Transform t) => t.TryGetComponent<Motion>(out var m) ? m : t.gameObject.AddComponent<Motion>();

        private void Update()
        {
            var dt = Time.deltaTime;
            if (Step(ref slideAt, dt, SlideTime, out var s))
                transform.localPosition = Vector3.LerpUnclamped(slideFrom, slideTo, Tween.EaseOut(s));
            if (popAt == Idle && Step(ref growAt, dt, GrowTime, out var g))
                transform.localScale = full * Tween.PopIn(g, growFrom);
            if (Step(ref wobbleAt, dt, WobbleTime, out var w))
                transform.localRotation = rest * Quaternion.AngleAxis(Tween.Wobble(w) * wobbleShare, Vector3.up); // A twist reads from the top-down camera.
            if (Step(ref popAt, dt, PopTime, out var p))
            {
                transform.localScale = popScale * Tween.PopOut(p);
                if (p < 1) return;
                if (popped == null) Destroy(gameObject);
                else popped(gameObject);
            }
        }

        // Advances a clock that starts at -delay; gives progress while it runs, and parks it when done.
        private static bool Step(ref float clock, float dt, float duration, out float progress)
        {
            progress = 0;
            if (clock == Idle) return false;
            clock += dt;
            if (clock < 0) return false;
            progress = Mathf.Min(1, clock / duration);
            if (progress >= 1) clock = Idle;
            return true;
        }
    }
}
