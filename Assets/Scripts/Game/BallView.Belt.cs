using System.Collections.Generic;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    // On the belt: the ball sits exactly on its slot's point of the belt path (no physics there), its face
    // leaning into the motion. From the gate it rolls over the gap into its pocket, which keeps moving,
    // and seats with a small squash; a masked cat's face grows in as it settles.
    public sealed partial class BallView
    {
        // From the gate onto the belt.
        private const float EnterTime = .22f, EnterArc = .14f, BeltY = MachineView.BeltTop + BallRadius * .8f;
        private const float FaceFrom = .35f, SeatTime = .14f, Seat = .14f;
        // The face's lean, in degrees per world unit per second of sideways speed, its cap, and how fast it follows.
        private const float LeanPerSpeed = 3.4f, MaxLean = 10f, LeanRate = 10f;

        private sealed class Entry { public Vector3 From; public float Time; }

        private readonly Dictionary<int, Entry> entering = new Dictionary<int, Entry>();
        private readonly Dictionary<int, float> lean = new Dictionary<int, float>(); // Cat id: face roll, degrees.
        private readonly Dictionary<int, Vector3> onBelt = new Dictionary<int, Vector3>(); // Cat id: where it was drawn last.

        private void Ride(MachineDriver driver)
        {
            var belt = driver.Session.Belt;
            var dt = Time.deltaTime;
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
                Lean(cat.Id, at, dt);
                var face = 1f;
                var height = 1f;
                if (entering.TryGetValue(cat.Id, out var entry))
                {
                    entry.Time += dt;
                    var t = Mathf.Min(1, entry.Time / EnterTime);
                    at = Vector3.Lerp(entry.From, at, Tween.EaseOut(t)) + Vector3.up * (EnterArc * 4 * t * (1 - t));
                    if (cat.Masked) face = t < FaceFrom ? 0 : Tween.PopIn((t - FaceFrom) / (1 - FaceFrom), .3f);
                    var seated = entry.Time - EnterTime;
                    if (seated >= 0 && !Motion.Calm) height = Tween.Land(seated / SeatTime, Seat);
                    if (seated >= SeatTime) entering.Remove(cat.Id);
                }
                ball.transform.localPosition = at;
                Squash3(ball, height);
                CatBall.Show(ball, face > 0);
                Face(ball).transform.parent.localScale = Vector3.one * Mathf.Max(face, .01f);
            }
        }

        // Eases the face's roll toward the ball's sideways speed on screen, so it tilts into the belt's run
        // and swings through the turns; a stopped belt lets it settle upright.
        private void Lean(int id, Vector3 at, float dt)
        {
            var speed = onBelt.TryGetValue(id, out var was) && dt > 0 ? (at.x - was.x) / dt : 0;
            onBelt[id] = at;
            lean.TryGetValue(id, out var roll);
            var goal = -Mathf.Clamp(speed * LeanPerSpeed, -MaxLean, MaxLean);
            lean[id] = Mathf.Lerp(goal, roll, Mathf.Exp(-LeanRate * dt));
        }
    }
}
