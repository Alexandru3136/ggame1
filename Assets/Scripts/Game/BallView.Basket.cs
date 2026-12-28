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
    // From the belt into a basket hole: a short hop that rises slowly and drops fast, the ball stretching
    // as it falls, then a squash with one small rebound in the hole. A full basket's balls (three, or six
    // in a double one) leave with it and are gone once its lid shuts over them (FullBox).
    public sealed partial class BallView
    {
        public const float FlyTime = .26f;
        private const float Arc = .9f, Apex = .58f, StretchFrom = .62f, Stretch = .12f, LandTime = .16f, LandSquash = .2f;

        private sealed class Flight
        {
            public GameObject Ball;
            public Vector3 From, To;
            public float Time;
            public Basket Home;
            public int Hole;
            public bool Vanish;
            public float GoneAt; // On its own clock: when the lid shuts.
        }

        private readonly List<Flight> flights = new List<Flight>();

        /// <summary>A basket's object, or null while it is out of sight, waiting past the last row.</summary>
        public Func<Basket, Transform> BodyOf { get; set; }

        /// <summary>A cat left the belt (drop, magnet or sent home) for hole <paramref name="hole"/> of a basket.</summary>
        public void Drop(Cat cat, Basket basket, int column, int hole)
        {
            var ball = Get(cat);
            Forget(cat.Id);
            CatBall.Show(ball, true);
            Face(ball).transform.parent.localScale = Vector3.one; // In case it left while its face was growing.
            inBasket.Add(Face(ball));
            flights.Add(new Flight
            {
                Ball = ball, From = ball.transform.localPosition, Home = basket, Hole = hole,
                To = World(BasketPoint(column, BasketRowZ.Length - 1), 0) // Until its basket is in sight.
            });
        }

        /// <summary>A basket is full: its balls leave with it once the last one lands.</summary>
        public void Clear(Basket basket)
        {
            var balls = flights.Where(f => f.Home == basket && !f.Vanish).ToList();
            var last = balls.Count == 0 ? 0 : balls.Max(f => Mathf.Max(0, FlyTime - f.Time));
            foreach (var f in balls)
            {
                f.Vanish = true;
                f.GoneAt = f.Time + last + FullBox.ShutAt;
            }
        }

        // The ball stays in its hole wherever its basket goes: up a row, to the next column, back in its own.
        private void Fly(Flight f)
        {
            f.Time += Time.deltaTime;
            var body = BodyOf?.Invoke(f.Home);
            var size = body == null || f.Time < FlyTime ? 1 : body.localScale.x / Big;
            if (body != null) f.To = body.localPosition + (BasketView.HoleOffset(f.Home, f.Hole) + Vector3.up * (BasketView.Height + BallRadius / Big * .6f)) * size * Big;
            var t = Mathf.Min(1, f.Time / FlyTime);
            var lift = Arc * Tween.Hop(t, Apex);
            f.Ball.transform.localPosition = Vector3.Lerp(f.From, f.To, t) + Vector3.up * lift;
            var since = f.Time - FlyTime; // Since it landed.
            var seen = since < 0 || f.Vanish || body != null && !f.Home.Covered; // Not under a lid, nor in a basket out of sight.
            if (f.Ball.activeSelf != seen) f.Ball.SetActive(seen);
            Squash3(f.Ball, Motion.Calm ? 1 : since < 0 ? Tween.Stretch(t, StretchFrom, Stretch) : Tween.Land(since / LandTime, LandSquash), size);
            if (!f.Vanish || f.Time < f.GoneAt) return; // A landed ball stays in the list, for its basket's end.
            faces.Remove(Face(f.Ball));
            shown.Remove(Face(f.Ball));
            inBasket.Remove(Face(f.Ball));
            Release(f.Ball);
            flights.Remove(f);
        }
    }
}
