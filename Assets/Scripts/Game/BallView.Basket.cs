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
    // as it falls, then a squash with one small rebound in the hole. A cleared basket's balls (three, or six
    // in a double one) pop together once the last one has landed.
    public sealed partial class BallView
    {
        public const float FlyTime = .32f;
        private const float Arc = 1.1f, Apex = .58f, StretchFrom = .62f, Stretch = .12f, LandTime = .2f, LandSquash = .24f;

        private sealed class Flight
        {
            public GameObject Ball;
            public Vector3 From, To;
            public float Time;
            public Basket Home;
            public int Hole;
            public bool Vanish;
            public float PopAt; // On its own clock: when the last cat of its basket lands.
        }

        private readonly List<Flight> flights = new List<Flight>();

        /// <summary>Where a basket is drawn now, or null while it is out of sight, waiting past the last row.</summary>
        public Func<Basket, Vector3?> PlaceOf { get; set; }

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

        /// <summary>A basket cleared: its balls pop together once the last one lands.</summary>
        public void Clear(Basket basket)
        {
            var balls = flights.Where(f => f.Home == basket && !f.Vanish).ToList();
            var last = balls.Count == 0 ? 0 : balls.Max(f => Mathf.Max(0, FlyTime - f.Time));
            foreach (var f in balls)
            {
                f.Vanish = true;
                f.PopAt = f.Time + last;
            }
        }

        // The ball stays in its hole wherever its basket goes: up a row, to the next column, back in its own.
        private void Fly(Flight f)
        {
            f.Time += Time.deltaTime;
            var place = PlaceOf?.Invoke(f.Home);
            if (place != null) f.To = place.Value + BasketView.HoleOffset(f.Home, f.Hole) + Vector3.up * (BasketView.Height + BallRadius * .6f);
            var t = Mathf.Min(1, f.Time / FlyTime);
            var lift = Arc * Tween.Hop(t, Apex);
            f.Ball.transform.localPosition = Vector3.Lerp(f.From, f.To, t) + Vector3.up * lift;
            var since = f.Time - FlyTime; // Since it landed.
            var seen = since < 0 || f.Vanish || place != null && !f.Home.Covered; // Not under a lid, nor in a basket out of sight.
            if (f.Ball.activeSelf != seen) f.Ball.SetActive(seen);
            Squash3(f.Ball, Motion.Calm ? 1 : since < 0 ? Tween.Stretch(t, StretchFrom, Stretch) : Tween.Land(since / LandTime, LandSquash));
            if (!f.Vanish || f.Time < f.PopAt) return; // A landed ball stays in the list, for its basket's clear.
            Squash3(f.Ball, 1); // The last one pops at its touch: the pop's swell stands in for the squash.
            faces.Remove(Face(f.Ball));
            shown.Remove(Face(f.Ball));
            inBasket.Remove(Face(f.Ball));
            Motion.PopOut(f.Ball, done: Release);
            flights.Remove(f);
        }
    }
}
