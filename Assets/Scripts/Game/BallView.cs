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
    /// One sphere per cat, keyed by id: it follows the funnel physics, then its belt slot, then flies
    /// into a basket hole and stays there until the basket clears. On the belt and in baskets it shows
    /// the face of the breed equipped on its color, in its current <see cref="Mood"/>, as a sticker
    /// turned toward the camera.
    /// </summary>
    public sealed class BallView : MonoBehaviour
    {
        private const float Size = 2 * BallRadius, FlyTime = .32f, Arc = 1.6f, FaceSize = .8f;

        private sealed class Flight
        {
            public GameObject Ball;
            public Vector3 From, To;
            public float Time;
            public bool Vanish;
        }

        private readonly Dictionary<int, GameObject> live = new Dictionary<int, GameObject>();
        private readonly List<Flight>[] flights = { new List<Flight>(), new List<Flight>(), new List<Flight>(), new List<Flight>() };
        private readonly int[] filled = new int[4];
        private readonly Dictionary<SpriteRenderer, Cat> faces = new Dictionary<SpriteRenderer, Cat>();
        private readonly HashSet<SpriteRenderer> inBasket = new HashSet<SpriteRenderer>();

        /// <summary>The face sprite printed on balls of a color, in a mood; no faces while unset.</summary>
        public Func<Coat, Mood, Sprite> FaceOf { get; set; }

        /// <param name="idleSeconds">Time since the player's last tap, for the sleepy mood.</param>
        public void Follow(MachineDriver driver, double idleSeconds)
        {
            var waiting = driver.Session.Waiting.ToDictionary(c => c.Id);
            foreach (var b in driver.Funnel.Balls)
            {
                var y = BallRadius + .04f + Arc * 4 * b.Flight * (1 - b.Flight) * (b.Flight < 1 ? 1 : 0);
                var ball = Get(waiting[b.Id]);
                ball.transform.localPosition = World(new P2(b.X, b.Z), y);
                Face(ball).enabled = false; // Faces show on the belt and in baskets only (GDD).
            }
            var belt = driver.Session.Belt;
            for (var slot = 0; slot < belt.SlotCount; slot++)
            {
                if (belt[slot] == null) continue;
                var ball = Get(belt[slot]);
                ball.transform.localPosition = World(driver.SlotPoint(slot), MachineView.BeltTop + BallRadius * .8f);
                Face(ball).enabled = true;
            }
            foreach (var column in flights) foreach (var f in column.ToList()) Fly(f, column);
            TurnFaces(driver.Session, idleSeconds);
        }

        /// <summary>A cat left the belt (drop or magnet) for basket column <paramref name="column"/>.</summary>
        public void Drop(Cat cat, int column)
        {
            var ball = Get(cat);
            live.Remove(cat.Id);
            Face(ball).enabled = true;
            inBasket.Add(Face(ball));
            var hole = filled[column]++ % Basket.PerCrate;
            var to = World(BasketHolePoint(column, hole), BasketView.Height + BallRadius * .6f);
            flights[column].Add(new Flight { Ball = ball, From = ball.transform.localPosition, To = to });
        }

        /// <summary>The active basket of a column cleared: its three balls vanish once they land.</summary>
        public void Clear(int column)
        {
            foreach (var f in flights[column].Where(f => !f.Vanish).Take(Basket.PerCrate)) f.Vanish = true;
        }

        public void ResetAll()
        {
            Shapes.Clear(transform);
            live.Clear();
            faces.Clear();
            inBasket.Clear();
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
            Destroy(f.Ball);
            column.Remove(f);
        }

        private GameObject Get(Cat cat)
        {
            if (live.TryGetValue(cat.Id, out var ball)) return ball;
            ball = Make(PrimitiveType.Sphere, transform, Vector3.zero, Vector3.one * Size, Palette.Of(cat.Coat));
            ball.name = "Cat " + cat.Id;
            var face = new GameObject("Face", typeof(SpriteRenderer));
            face.transform.SetParent(ball.transform, false);
            face.transform.localScale = Vector3.one * FaceSize;
            faces[face.GetComponent<SpriteRenderer>()] = cat;
            live[cat.Id] = ball;
            return ball;
        }

        private static SpriteRenderer Face(GameObject ball) => ball.transform.GetChild(0).GetComponent<SpriteRenderer>();

        // Every face sits on the side of its ball facing the camera, with the breed equipped now.
        private void TurnFaces(GameSession session, double idleSeconds)
        {
            var view = Camera.main;
            if (view == null) return;
            var toCamera = -view.transform.forward;
            foreach (var pair in faces)
            {
                var face = pair.Key.transform;
                face.localPosition = face.parent.InverseTransformDirection(toCamera) * .51f;
                face.rotation = view.transform.rotation;
                var mood = inBasket.Contains(pair.Key) ? Moods.InBasket : Moods.OnBelt(pair.Value, session, idleSeconds);
                pair.Key.sprite = FaceOf?.Invoke(pair.Value.Coat, mood);
            }
        }
    }
}
