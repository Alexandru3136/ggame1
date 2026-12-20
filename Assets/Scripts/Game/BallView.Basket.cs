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
    // as it falls, then a squash with one small rebound in the hole. A cleared basket's three balls pop
    // together once the last one has landed.
    public sealed partial class BallView
    {
        public const float FlyTime = .32f;
        private const float Arc = 1.1f, Apex = .58f, StretchFrom = .62f, Stretch = .12f, LandTime = .2f, LandSquash = .24f;

        private sealed class Flight
        {
            public GameObject Ball;
            public Vector3 From, To;
            public float Time;
            public bool Vanish;
            public float PopAt; // On its own clock: when the last cat of its basket lands.
        }

        private readonly List<Flight>[] flights = { new List<Flight>(), new List<Flight>(), new List<Flight>(), new List<Flight>() };
        private readonly int[] filled = new int[4];

        /// <summary>A cat left the belt (drop or magnet) for basket column <paramref name="column"/>.</summary>
        public void Drop(Cat cat, int column)
        {
            var ball = Get(cat);
            Forget(cat.Id);
            CatBall.Show(ball, true);
            Face(ball).transform.parent.localScale = Vector3.one; // In case it left while its face was growing.
            inBasket.Add(Face(ball));
            var hole = filled[column]++ % Basket.PerCrate;
            var to = World(BasketHolePoint(column, hole), BasketView.Height + BallRadius * .6f);
            flights[column].Add(new Flight { Ball = ball, From = ball.transform.localPosition, To = to });
        }

        /// <summary>The active basket of a column cleared: its three balls pop together once the last one lands.</summary>
        public void Clear(int column)
        {
            var balls = flights[column].Where(f => !f.Vanish).Take(Basket.PerCrate).ToList();
            var last = balls.Count == 0 ? 0 : balls.Max(f => Mathf.Max(0, FlyTime - f.Time));
            foreach (var f in balls)
            {
                f.Vanish = true;
                f.PopAt = f.Time + last;
            }
        }

        private void Fly(Flight f, List<Flight> column)
        {
            f.Time += Time.deltaTime;
            var t = Mathf.Min(1, f.Time / FlyTime);
            var lift = Arc * Tween.Hop(t, Apex);
            f.Ball.transform.localPosition = Vector3.Lerp(f.From, f.To, t) + Vector3.up * lift;
            var since = f.Time - FlyTime; // Since it landed.
            Squash3(f.Ball, Motion.Calm ? 1 : since < 0 ? Tween.Stretch(t, StretchFrom, Stretch) : Tween.Land(since / LandTime, LandSquash));
            if (!f.Vanish || f.Time < f.PopAt) return; // A landed ball stays in the list, for its basket's clear.
            Squash3(f.Ball, 1); // The last one pops at its touch: the pop's swell stands in for the squash.
            faces.Remove(Face(f.Ball));
            shown.Remove(Face(f.Ball));
            inBasket.Remove(Face(f.Ball));
            Motion.PopOut(f.Ball, done: Release);
            column.Remove(f);
        }
    }
}
