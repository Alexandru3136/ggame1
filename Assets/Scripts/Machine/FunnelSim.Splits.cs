using System.Collections.Generic;

namespace CatConveyor.Machine
{
    // Balls that go through a gate (Core.CrateSpec.Gate): there each splits in two, side by side.
    public sealed partial class FunnelSim
    {
        // How big a twin starts, how far beside its ball and how hard the two part.
        private const float TwinSwell = .3f, TwinAside = .09f, TwinPush = 1.6f;
        private readonly List<Ball> born = new List<Ball>();

        /// <summary>How many balls have split so far.</summary>
        public int Splits { get; private set; }

        /// <summary>Pours a ball as <see cref="Pour"/> does, that becomes two at <paramref name="gateZ"/>: the second is <paramref name="twin"/>, not here before.</summary>
        public void PourTwice(int id, int twin, float gateZ, P2 from, float delay, float size = 1)
        {
            Pour(id, from, delay, size);
            balls[balls.Count - 1].Twin = twin;
            balls[balls.Count - 1].SplitZ = gateZ;
        }

        private void Split()
        {
            foreach (var b in balls)
            {
                if (b.Twin < 0 || b.Z < b.SplitZ) continue;
                var side = rng.Next(2) * 2 - 1;
                born.Add(new Ball(b.Twin)
                {
                    X = b.X + side * TwinAside, Z = b.Z, PrevX = b.X, PrevZ = b.PrevZ, Hop = b.Hop, PrevHop = b.PrevHop, Size = b.Size,
                    Swell = TwinSwell, PrevSwell = TwinSwell, Vx = b.Vx + side * TwinPush, Vz = b.Vz * .9f, Vy = b.Vy
                });
                b.Vx -= side * TwinPush;
                b.Twin = -1;
                Splits++;
            }
            if (born.Count == 0) return;
            balls.AddRange(born);
            born.Clear();
        }
    }
}
