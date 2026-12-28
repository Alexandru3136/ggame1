using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>A part broken off a wooden crate: it flies up and aside, turns, falls and shrinks away, then removes itself.</summary>
    public sealed class Fling : MonoBehaviour
    {
        private const float Life = .55f, Gravity = 16f;
        private Vector3 speed, spin, size;
        private float clock;

        /// <summary>Throws a part from where it is, <paramref name="way"/> being its speed; with reduced motion it only goes.</summary>
        public static void Off(Transform part, Vector3 way, float delay = 0)
        {
            if (Motion.Calm)
            {
                Destroy(part.gameObject);
                return;
            }
            var fling = part.gameObject.AddComponent<Fling>();
            fling.speed = way;
            fling.spin = new Vector3(Random.Range(-260f, 260f), Random.Range(-160f, 160f), Random.Range(-260f, 260f));
            fling.size = part.localScale;
            fling.clock = -delay;
        }

        private void Update()
        {
            clock += Time.deltaTime;
            if (clock < 0) return;
            if (clock >= Life)
            {
                Destroy(gameObject);
                return;
            }
            speed += Vector3.down * Gravity * Time.deltaTime;
            transform.localPosition += speed * Time.deltaTime;
            transform.Rotate(spin * Time.deltaTime, Space.World);
            var t = clock / Life;
            transform.localScale = size * (1 - t * t * t);
        }
    }
}
