using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    /// <summary>
    /// The end of a full basket: once its last cat has landed it rises over the belt, grows, a lid drops on it, and it is
    /// gone in a puff of white stars. The cats in it ride along until the lid shuts (<see cref="BallView"/>).
    /// </summary>
    public sealed class FullBox : MonoBehaviour
    {
        /// <summary>Seconds from the last cat's landing until the lid is shut, and until the box is gone.</summary>
        public const float ShutAt = .3f, GoneAt = .4f;
        private const float RiseTime = .2f, LidFrom = .16f, Rise = 1.5f, Forward = .55f, Grown = 1.18f, LidDrop = 1.1f, LidHeight = .12f;
        private Vector3 from;
        private Transform lid;
        private float clock, height;
        private bool burst;

        /// <summary>Sends a basket's object off, <paramref name="delay"/> seconds from now, under a lid of its own outline and color.</summary>
        public static void Send(GameObject box, Mesh cover, Color color, float height, float delay)
        {
            Motion.Stop(box.transform);
            var leaving = box.AddComponent<FullBox>();
            leaving.clock = -delay;
            leaving.height = height;
            leaving.lid = Place(cover, box.transform, Vector3.zero, Palette.Toy(color, .85f), "Cover").transform;
            leaving.lid.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (clock < 0) from = transform.localPosition; // It may still be sliding up its column.
            clock += Time.deltaTime;
            if (clock < 0) return;
            var up = Tween.EaseOut(clock / RiseTime);
            transform.localPosition = from + new Vector3(0, Rise, Forward) * up;
            var shrink = Mathf.InverseLerp(ShutAt + .03f, GoneAt, clock);
            transform.localScale = Vector3.one * (MachineGeometry.Big * Mathf.Lerp(1, Grown, up) * (1 - .45f * shrink)); // Gone while still big, inside the stars.
            if (clock >= LidFrom)
            {
                lid.gameObject.SetActive(true);
                var down = Mathf.InverseLerp(LidFrom, ShutAt, clock);
                lid.localPosition = Vector3.up * (height + LidDrop * (1 - down * down));
                lid.localScale = new Vector3(1, LidHeight / height, 1);
            }
            if (!burst && clock >= ShutAt + .05f)
            {
                burst = true;
                Burst.At(transform.parent, transform.localPosition + Vector3.up * height * MachineGeometry.Big);
            }
            if (clock >= GoneAt) Destroy(gameObject);
        }
    }
}
