using CatConveyor.Machine;
using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>The puff a full basket leaves: white stars that fly apart, turn and shrink. One object moves them all and removes itself.</summary>
    public sealed class Burst : MonoBehaviour
    {
        private const int Stars = 11;
        private const float Life = .5f;
        private static Mesh star;
        private readonly Transform[] stars = new Transform[Stars];
        private readonly Vector3[] reach = new Vector3[Stars];
        private readonly float[] sizes = new float[Stars];
        private float clock;

        /// <summary>Bursts at a local point of <paramref name="parent"/>; not with reduced motion.</summary>
        public static void At(Transform parent, Vector3 point)
        {
            if (Motion.Calm) return;
            var go = new GameObject("Burst");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = point;
            go.AddComponent<Burst>().Make();
        }

        private void Make()
        {
            if (star == null) star = ToyMesh.Slab(Points(), .05f, .015f);
            for (var i = 0; i < Stars; i++)
            {
                var part = Shapes.Place(star, transform, Vector3.zero, Palette.Toy(Color.white, .3f), "Star");
                part.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                stars[i] = part.transform;
                var a = 2 * Mathf.PI * (i + Random.value * .7f) / Stars;
                var far = .55f + .75f * Random.value;
                reach[i] = new Vector3(Mathf.Cos(a) * far * 1.3f, .3f + .3f * Random.value, Mathf.Sin(a) * far);
                sizes[i] = .7f + .8f * Random.value;
            }
            Pose(0);
        }

        // A five-pointed star, about a third of a ball across.
        private static P2[] Points()
        {
            var points = new P2[10];
            for (var i = 0; i < points.Length; i++)
            {
                var a = Mathf.PI * i / 5 - Mathf.PI / 2;
                var r = i % 2 == 0 ? .17f : .08f;
                points[i] = new P2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            }
            return Outline.CounterClockwise(points);
        }

        private void Update()
        {
            clock += Time.deltaTime;
            if (clock >= Life) Destroy(gameObject);
            else Pose(clock / Life);
        }

        private void Pose(float t)
        {
            var flown = Tween.EaseOut(t);
            for (var i = 0; i < Stars; i++)
            {
                stars[i].localPosition = reach[i] * flown;
                stars[i].localRotation = Quaternion.Euler(0, 140 * t * (i % 2 == 0 ? 1 : -1) + 40 * i, 0);
                stars[i].localScale = Vector3.one * (sizes[i] * (1 - t * t));
            }
        }
    }
}
