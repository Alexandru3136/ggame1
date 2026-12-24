using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>
    /// The burst of a full basket: a ring that opens and thins out, and small glossy beads in the basket's color and
    /// gold thrown up and out, which fall and shrink. One object moves them all and removes itself.
    /// </summary>
    public sealed class Burst : MonoBehaviour
    {
        private const int Beads = 16;
        private const float Life = .75f, RingLife = .4f, Gravity = 13f;
        private static Mesh ringMesh, beadMesh;
        private readonly Transform[] beads = new Transform[Beads];
        private readonly Vector3[] speeds = new Vector3[Beads];
        private readonly float[] sizes = new float[Beads];
        private Transform ring;
        private float clock;

        /// <summary>Bursts at a local point of <paramref name="parent"/>, after <paramref name="delay"/> seconds; still with reduced motion.</summary>
        public static void At(Transform parent, Vector3 point, Color color, float delay)
        {
            if (Motion.Calm) return;
            var go = new GameObject("Burst");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = point;
            var burst = go.AddComponent<Burst>();
            burst.clock = -delay;
            burst.Make(color);
        }

        private void Make(Color color)
        {
            if (ringMesh == null) ringMesh = ToyMesh.Torus(.5f, .032f, 0, 360, 40, 8);
            if (beadMesh == null) beadMesh = ToyMesh.Slab(Machine.Outline.RoundedRect(.12f, .12f, .06f), .07f, .035f);
            ring = Part(ringMesh, Color.Lerp(color, Color.white, .45f));
            for (var i = 0; i < Beads; i++)
            {
                beads[i] = Part(beadMesh, i % 3 == 0 ? Palette.Lock : i % 3 == 1 ? Color.white : color);
                var a = 2 * Mathf.PI * (i + Random.value * .8f) / Beads;
                var out_ = 1.6f + 1.5f * Random.value;
                speeds[i] = new Vector3(Mathf.Cos(a) * out_ * 1.25f, 3.2f + 2.4f * Random.value, Mathf.Sin(a) * out_);
                sizes[i] = .8f + .9f * Random.value;
            }
            Pose(0);
        }

        private Transform Part(Mesh mesh, Color color)
        {
            var part = Shapes.Place(mesh, transform, Vector3.zero, Palette.Toy(color, .8f), "Bead");
            part.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            return part.transform;
        }

        private void Update()
        {
            clock += Time.deltaTime;
            if (clock >= Life) Destroy(gameObject);
            else Pose(Mathf.Max(0, clock));
        }

        private void Pose(float t)
        {
            var started = clock >= 0;
            var open = Mathf.Min(1, t / RingLife);
            ring.gameObject.SetActive(started && open < 1);
            var wide = .5f + 1.6f * (1 - (1 - open) * (1 - open));
            ring.localPosition = Vector3.up * .22f; // Clear of the baskets around.
            ring.localScale = new Vector3(wide * 1.4f, Mathf.Max(.01f, 1 - open), wide * .8f);
            for (var i = 0; i < Beads; i++)
            {
                beads[i].gameObject.SetActive(started);
                beads[i].localPosition = speeds[i] * t + Vector3.down * (Gravity / 2 * t * t);
                beads[i].localRotation = Quaternion.AngleAxis(500 * t * sizes[i], speeds[i]);
                beads[i].localScale = Vector3.one * (sizes[i] * (1 - Mathf.Pow(t / Life, 3)));
            }
        }
    }
}
