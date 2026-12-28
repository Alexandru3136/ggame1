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
    /// swells as it leaves and follows the funnel physics all the way, rolls from
    /// the gate into its belt pocket (<c>BallView.Belt.cs</c>), rides the belt leaning into the motion,
    /// then hops into a basket hole and squashes as it lands (<c>BallView.Basket.cs</c>), staying there
    /// until the basket clears. All the way it shows the face of the breed equipped on its color, in its
    /// current <see cref="Mood"/>, with ears, turned toward the camera. Balls are reused
    /// (<c>BallView.Pool.cs</c>).
    /// </summary>
    public sealed partial class BallView : MonoBehaviour
    {
        private const float Size = 2 * BallRadius, Floor = MachineView.FloorTop + BallRadius;

        private readonly Dictionary<int, GameObject> live = new Dictionary<int, GameObject>();
        private readonly Dictionary<SpriteRenderer, Cat> faces = new Dictionary<SpriteRenderer, Cat>();
        private readonly HashSet<SpriteRenderer> inBasket = new HashSet<SpriteRenderer>();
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
                var was = inFunnel.TryGetValue(b.Id, out var before) ? before : (Vector3?)null;
                Pose(ball, b, driver.Funnel);
                inFunnel[b.Id] = ball.transform.localPosition;
                if (was != null) Roll(b.Id, was.Value, inFunnel[b.Id], Time.deltaTime);
                onBelt[b.Id] = inFunnel[b.Id];
                CatBall.Show(ball, coatOf[ball] != NoCoat); // A masked cat keeps its face to itself until the belt.
            }
            Ride(driver);
            RidePuppy(driver);
            foreach (var f in flights.ToList()) Fly(f);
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
            inFunnel.Clear();
            entering.Clear();
            lean.Clear();
            onBelt.Clear();
            rolled.Clear();
            flights.Clear();
        }

        // Drops a cat's ball from every per-ball record but the face's: it is leaving for a basket.
        private void Forget(int id)
        {
            live.Remove(id);
            inFunnel.Remove(id);
            entering.Remove(id);
            lean.Remove(id);
            onBelt.Remove(id);
            rolled.Remove(id);
        }

        // The physics moves it all the way: small in its pocket, swelling as it leaves, over the crates in front, then
        // onto the funnel's floor and the balls there. Drawn between the last two steps, so it moves smoothly at any frame rate.
        private void Pose(GameObject ball, FunnelSim.Ball b, FunnelSim sim)
        {
            ball.transform.localPosition = World(sim.DrawPoint(b), Floor + (Motion.Calm && !b.InCrate ? 0 : sim.DrawHop(b)));
            ball.transform.localScale = Vector3.one * Mathf.Lerp(BoardView.CatScale * b.Size, Size, sim.DrawSwell(b));
        }

        // A ball squashed (or stretched) to `y` of its height, keeping its volume.
        private static void Squash3(GameObject ball, float y, float size = 1)
        {
            var side = 1 / Mathf.Sqrt(y);
            ball.transform.localScale = new Vector3(side, y, side) * Size * size;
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
