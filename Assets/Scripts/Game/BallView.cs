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
    /// into a basket hole and stays there until the basket clears.
    /// </summary>
    public sealed class BallView : MonoBehaviour
    {
        private const float Size = 2 * BallRadius, FlyTime = .32f, Arc = 1.6f;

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

        public void Follow(MachineDriver driver)
        {
            var waiting = driver.Session.Waiting.ToDictionary(c => c.Id);
            foreach (var b in driver.Funnel.Balls)
            {
                var y = BallRadius + .04f + Arc * 4 * b.Flight * (1 - b.Flight) * (b.Flight < 1 ? 1 : 0);
                Get(waiting[b.Id]).transform.localPosition = World(new P2(b.X, b.Z), y);
            }
            var belt = driver.Session.Belt;
            for (var slot = 0; slot < belt.SlotCount; slot++)
                if (belt[slot] != null) Get(belt[slot]).transform.localPosition = World(driver.SlotPoint(slot), MachineView.BeltTop + BallRadius * .8f);
            foreach (var column in flights) foreach (var f in column.ToList()) Fly(f, column);
        }

        /// <summary>A cat left the belt (drop or magnet) for basket column <paramref name="column"/>.</summary>
        public void Drop(Cat cat, int column)
        {
            var ball = Get(cat);
            live.Remove(cat.Id);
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
            foreach (var column in flights) column.Clear();
            for (var i = 0; i < filled.Length; i++) filled[i] = 0;
        }

        private void Fly(Flight f, List<Flight> column)
        {
            f.Time = Mathf.Min(FlyTime, f.Time + Time.deltaTime);
            var t = f.Time / FlyTime;
            f.Ball.transform.localPosition = Vector3.Lerp(f.From, f.To, t) + Vector3.up * (Arc * 4 * t * (1 - t));
            if (t < 1 || !f.Vanish) return;
            Destroy(f.Ball);
            column.Remove(f);
        }

        private GameObject Get(Cat cat)
        {
            if (live.TryGetValue(cat.Id, out var ball)) return ball;
            ball = Make(PrimitiveType.Sphere, transform, Vector3.zero, Vector3.one * Size, Palette.Of(cat.Coat));
            ball.name = "Cat " + cat.Id;
            live[cat.Id] = ball;
            return ball;
        }
    }
}
