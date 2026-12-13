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
    /// the gate onto its belt slot, rides the belt, then flies into a basket hole and stays there until
    /// the basket clears. On the belt and in baskets it shows
    /// the face of the breed equipped on its color, in its current <see cref="Mood"/>, with ears,
    /// turned toward the camera.
    /// </summary>
    public sealed class BallView : MonoBehaviour
    {
        public const float FlyTime = .32f;
        private const float Size = 2 * BallRadius, Arc = 1.6f, JumpArc = 1.1f, Floor = MachineView.FloorTop + BallRadius;
        // A landing: two small hops within BounceTime, and a squash at the touch.
        private const float BounceTime = .3f, BounceHeight = .16f, SquashTime = .09f, Squash = .22f;
        // From the gate onto the belt: the ball rolls over the gap to its slot, which keeps moving.
        private const float EnterTime = .22f, EnterArc = .14f, BeltY = MachineView.BeltTop + BallRadius * .8f;

        private sealed class Entry { public Vector3 From; public float Time; }

        private sealed class Flight
        {
            public GameObject Ball;
            public Vector3 From, To;
            public float Time;
            public bool Vanish;
            public float PopDelay; // After landing, until the last cat of its basket lands.
        }

        private readonly Dictionary<int, GameObject> live = new Dictionary<int, GameObject>();
        private readonly List<Flight>[] flights = { new List<Flight>(), new List<Flight>(), new List<Flight>(), new List<Flight>() };
        private readonly int[] filled = new int[4];
        private readonly Dictionary<SpriteRenderer, Cat> faces = new Dictionary<SpriteRenderer, Cat>();
        private readonly HashSet<SpriteRenderer> inBasket = new HashSet<SpriteRenderer>();
        private readonly Dictionary<int, float> landed = new Dictionary<int, float>(); // Cat id: when it touched the funnel floor.
        private readonly Dictionary<int, Vector3> inFunnel = new Dictionary<int, Vector3>(); // Cat id: where it was drawn last.
        private readonly Dictionary<int, Entry> entering = new Dictionary<int, Entry>();

        /// <summary>The face sprite printed on balls of a color, in a mood; no faces while unset.</summary>
        public Func<Coat, Mood, Sprite> FaceOf { get; set; }

        /// <param name="idleSeconds">Time since the player's last tap, for the sleepy mood.</param>
        public void Follow(MachineDriver driver, double idleSeconds)
        {
            var waiting = driver.Session.Waiting.ToDictionary(c => c.Id);
            foreach (var b in driver.Funnel.Balls)
            {
                var ball = Get(waiting[b.Id]);
                Pose(ball, b, driver.Funnel);
                inFunnel[b.Id] = ball.transform.localPosition;
                CatBall.Show(ball, false); // Faces show on the belt and in baskets only (GDD).
            }
            var belt = driver.Session.Belt;
            for (var slot = 0; slot < belt.SlotCount; slot++)
            {
                if (belt[slot] == null) continue;
                var cat = belt[slot];
                var ball = Get(cat);
                var at = World(driver.SlotPoint(slot), BeltY);
                if (inFunnel.TryGetValue(cat.Id, out var gate))
                {
                    inFunnel.Remove(cat.Id);
                    entering[cat.Id] = new Entry { From = gate };
                }
                var face = true;
                if (entering.TryGetValue(cat.Id, out var entry))
                {
                    entry.Time += Time.deltaTime;
                    var t = Mathf.Min(1, entry.Time / EnterTime);
                    at = Vector3.Lerp(entry.From, at, Mathf.SmoothStep(0, 1, t)) + Vector3.up * (EnterArc * 4 * t * (1 - t));
                    face = t > .5f; // The face turns up as it settles in the slot.
                    if (t >= 1) entering.Remove(cat.Id);
                }
                ball.transform.localPosition = at;
                ball.transform.localScale = Vector3.one * Size;
                CatBall.Show(ball, face);
            }
            foreach (var column in flights) foreach (var f in column.ToList()) Fly(f, column);
            TurnFaces(driver.Session, idleSeconds);
        }

        /// <summary>A cat left the belt (drop or magnet) for basket column <paramref name="column"/>.</summary>
        public void Drop(Cat cat, int column)
        {
            var ball = Get(cat);
            live.Remove(cat.Id);
            landed.Remove(cat.Id);
            inFunnel.Remove(cat.Id);
            entering.Remove(cat.Id);
            CatBall.Show(ball, true);
            inBasket.Add(Face(ball));
            var hole = filled[column]++ % Basket.PerCrate;
            var to = World(BasketHolePoint(column, hole), BasketView.Height + BallRadius * .6f);
            flights[column].Add(new Flight { Ball = ball, From = ball.transform.localPosition, To = to });
        }

        /// <summary>The active basket of a column cleared: its three balls pop together once the last one lands.</summary>
        public void Clear(int column)
        {
            var balls = flights[column].Where(f => !f.Vanish).Take(Basket.PerCrate).ToList();
            var last = balls.Count == 0 ? 0 : balls.Max(f => FlyTime - f.Time);
            foreach (var f in balls)
            {
                f.Vanish = true;
                f.PopDelay = last - (FlyTime - f.Time);
            }
        }

        public void ResetAll()
        {
            Shapes.Clear(transform);
            live.Clear();
            faces.Clear();
            inBasket.Clear();
            landed.Clear();
            inFunnel.Clear();
            entering.Clear();
            foreach (var column in flights) column.Clear();
            for (var i = 0; i < filled.Length; i++) filled[i] = 0;
        }

        private void Fly(Flight f, List<Flight> column)
        {
            f.Time = Mathf.Min(FlyTime, f.Time + Time.deltaTime);
            var t = f.Time / FlyTime;
            f.Ball.transform.localPosition = Vector3.Lerp(f.From, f.To, t) + Vector3.up * (Arc * 4 * t * (1 - t));
            if (t < 1 || !f.Vanish) return;
            faces.Remove(Face(f.Ball));
            inBasket.Remove(Face(f.Ball));
            Motion.PopOut(f.Ball, f.PopDelay);
            column.Remove(f);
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
                if (age < BounceTime) y += BounceHeight * Mathf.Abs(Mathf.Sin(age / BounceTime * 2 * Mathf.PI)) * (1 - age / BounceTime);
                if (age < SquashTime) squash = Squash * (1 - age / SquashTime);
            }
            ball.transform.localPosition = World(sim.DrawPoint(b), y);
            ball.transform.localScale = new Vector3(1 + squash * .6f, 1 - squash, 1 + squash * .6f) * size;
        }

        private GameObject Get(Cat cat)
        {
            if (live.TryGetValue(cat.Id, out var ball)) return ball;
            ball = CatBall.Make(transform, Vector3.zero, Size, Palette.Of(cat.Coat));
            ball.name = "Cat " + cat.Id;
            faces[CatBall.Face(ball)] = cat;
            live[cat.Id] = ball;
            return ball;
        }

        private static SpriteRenderer Face(GameObject ball) => CatBall.Face(ball);

        // Every face and its ears turn toward the camera, with the breed equipped now.
        private void TurnFaces(GameSession session, double idleSeconds)
        {
            var view = Camera.main;
            if (view == null) return;
            foreach (var pair in faces)
            {
                pair.Key.transform.parent.rotation = view.transform.rotation; // The ball's look.
                var mood = inBasket.Contains(pair.Key) ? Moods.InBasket : Moods.OnBelt(pair.Value, session, idleSeconds);
                pair.Key.sprite = FaceOf?.Invoke(pair.Value.Coat, mood);
            }
        }
    }
}
