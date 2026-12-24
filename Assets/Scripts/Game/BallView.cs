using System;
using System.Collections.Generic;
using System.Linq;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    /// <summary>
    /// One <see cref="CatBall"/> per cat, keyed by id: it waits in its crate pocket at the crate's size,
    /// jumps out growing to full size, lands with a bounce and follows the funnel physics, rolls from
    /// the gate into its belt pocket (<c>BallView.Belt.cs</c>), rides the belt leaning into the motion,
    /// then hops into a basket hole and squashes as it lands (<c>BallView.Basket.cs</c>), staying there
    /// until the basket clears. All the way it shows the face of the breed equipped on its color, in its
    /// current <see cref="Mood"/>, with ears, turned toward the camera. Balls are reused
    /// (<c>BallView.Pool.cs</c>).
    /// </summary>
    public sealed partial class BallView : MonoBehaviour
    {
        private const float Size = 2 * BallRadius, JumpArc = 1.1f, Floor = MachineView.FloorTop + BallRadius;
        // A landing in the funnel: two small hops within BounceTime, and a squash at the touch.
        private const float BounceTime = .3f, BounceHeight = .16f, SquashTime = .09f, Squash = .22f;

        private readonly Dictionary<int, GameObject> live = new Dictionary<int, GameObject>();
        private readonly Dictionary<SpriteRenderer, Cat> faces = new Dictionary<SpriteRenderer, Cat>();
        private readonly HashSet<SpriteRenderer> inBasket = new HashSet<SpriteRenderer>();
        private readonly Dictionary<int, float> landed = new Dictionary<int, float>(); // Cat id: when it touched the funnel floor.
        private readonly Dictionary<int, Vector3> inFunnel = new Dictionary<int, Vector3>(); // Cat id: where it was drawn last.

        /// <summary>The face sprite printed on balls of a color, in a mood; no faces while unset.</summary>
        public Func<Coat, Mood, Sprite> FaceOf { get; set; }

        /// <param name="idleSeconds">Time since the player's last tap, for the sleepy mood.</param>
        public void Follow(MachineDriver driver, double idleSeconds)
        {
            var waiting = driver.Session.Waiting.ToDictionary(c => c.Id);
            foreach (var b in driver.Funnel.Balls)
            {
                var ball = Get(waiting[b.Id], waiting[b.Id].Masked);
                Pose(ball, b, driver.Funnel);
                inFunnel[b.Id] = ball.transform.localPosition;
                Lean(b.Id, inFunnel[b.Id], Time.deltaTime);
                CatBall.Show(ball, coatOf[ball] != NoCoat); // A masked cat keeps its face to itself until the belt.
            }
            Ride(driver);
            RidePuppy(driver);
            foreach (var column in flights) foreach (var f in column.ToList()) Fly(f, column);
            TurnFaces(driver.Session, idleSeconds);
        }

        public void ResetAll()
        {
            ReleaseAll();
            ForgetPuppy();
            live.Clear();
            faces.Clear();
            shown.Clear();
            inBasket.Clear();
            landed.Clear();
            inFunnel.Clear();
            entering.Clear();
            lean.Clear();
            onBelt.Clear();
            foreach (var column in flights) column.Clear();
        }

        // Drops a cat's ball from every per-ball record but the face's: it is leaving for a basket.
        private void Forget(int id)
        {
            live.Remove(id);
            landed.Remove(id);
            inFunnel.Remove(id);
            entering.Remove(id);
            lean.Remove(id);
            onBelt.Remove(id);
        }

        // In its pocket at the crate's size; in the air on a parabola from the pocket to the floor, growing
        // to full size on the way up; on the floor, hopping and squashing for a moment after the touch.
        // Drawn between the last two physics steps, so it moves smoothly at any frame rate.
        private void Pose(GameObject ball, FunnelSim.Ball b, FunnelSim sim)
        {
            float y, size = Size, squash = 0, t = sim.DrawFlight(b);
            if (b.InCrate)
            {
                y = BoardView.CatY;
                size = BoardView.CatScale;
            }
            else if (t < 1)
            {
                y = Mathf.Lerp(BoardView.CatY, Floor, t) + JumpArc * 4 * t * (1 - t);
                size = Mathf.Lerp(BoardView.CatScale, Size, Tween.EaseOut(Mathf.Min(1, t * 2.5f)));
            }
            else
            {
                if (!landed.TryGetValue(b.Id, out var touched)) landed[b.Id] = touched = Time.time;
                var age = Time.time - touched;
                y = Floor;
                if (Motion.Calm) age = BounceTime; // Lands still.
                if (age < BounceTime) y += BounceHeight * Mathf.Abs(Mathf.Sin(age / BounceTime * 2 * Mathf.PI)) * (1 - age / BounceTime);
                if (age < SquashTime) squash = Squash * (1 - age / SquashTime);
            }
            ball.transform.localPosition = World(sim.DrawPoint(b), y);
            ball.transform.localScale = new Vector3(1 + squash * .6f, 1 - squash, 1 + squash * .6f) * size;
        }

        // A ball squashed (or stretched) to `y` of its height, keeping its volume.
        private static void Squash3(GameObject ball, float y)
        {
            var side = 1 / Mathf.Sqrt(y);
            ball.transform.localScale = new Vector3(side, y, side) * Size;
        }

        // A masked cat waits in the funnel as a ball of no color, and gets its own once it is on the belt.
        private GameObject Get(Cat cat, bool masked = false)
        {
            if (live.TryGetValue(cat.Id, out var ball))
            {
                if (masked || coatOf[ball] != NoCoat) return ball;
                faces.Remove(CatBall.Face(ball));
                shown.Remove(CatBall.Face(ball));
                Release(ball);
            }
            ball = Take(masked ? NoCoat : cat.Coat);
            ball.name = "Cat " + cat.Id;
            faces[CatBall.Face(ball)] = cat;
            live[cat.Id] = ball;
            return ball;
        }

        private static SpriteRenderer Face(GameObject ball) => CatBall.Face(ball);
    }
}
