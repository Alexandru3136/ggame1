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
            public int Hole;
            public bool Vanish;
            public float PopAt; // On its own clock: when the last cat of its basket lands.
        }

        private readonly List<Flight>[] flights = { new List<Flight>(), new List<Flight>(), new List<Flight>(), new List<Flight>() };

        /// <summary>A cat left the belt (drop or magnet) for hole <paramref name="hole"/> of basket column <paramref name="column"/>.</summary>
        public void Drop(Cat cat, int column, int hole)
        {
            var ball = Get(cat);
            Forget(cat.Id);
            CatBall.Show(ball, true);
            Face(ball).transform.parent.localScale = Vector3.one; // In case it left while its face was growing.
            inBasket.Add(Face(ball));
            var to = World(BasketHolePoint(column, hole), BasketView.Height + BallRadius * .6f);
            flights[column].Add(new Flight { Ball = ball, From = ball.transform.localPosition, To = to, Hole = hole });
        }

        /// <summary>The active baskets of two columns swapped places: the balls sitting in them hop across with them.</summary>
        public void Swap(int a, int b)
        {
            var fromA = flights[a].Where(f => !f.Vanish).ToList();
            var fromB = flights[b].Where(f => !f.Vanish).ToList();
            Hop(fromA, a, b);
            Hop(fromB, b, a);
        }

        private void Hop(List<Flight> balls, int from, int to)
        {
            foreach (var f in balls)
            {
                flights[from].Remove(f);
                flights[to].Add(f);
                f.From = f.Ball.transform.localPosition;
                f.To = World(BasketHolePoint(to, f.Hole), BasketView.Height + BallRadius * .6f);
                f.Time = 0;
            }
        }

        /// <summary>The active basket of a column cleared: its <paramref name="holes"/> balls pop together once the last one lands.</summary>
        public void Clear(int column, int holes)
        {
            var balls = flights[column].Where(f => !f.Vanish).Take(holes).ToList();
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
