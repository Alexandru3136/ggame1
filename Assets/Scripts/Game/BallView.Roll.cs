using System.Collections.Generic;
using UnityEngine;

namespace CatConveyor.Game
{
    // Rolling: in the air and over the funnel's floor a ball turns the way it goes, face and ears with it, and
    // comes round to look at the player once it slows in the queue or sits on the belt.
    public sealed partial class BallView
    {
        // The part of a true roll it turns by (a full one is a blur), and how fast it comes round when slow.
        private const float RollShare = .62f, SlowSpeed = .9f, FaceRate = 13f, Faced = 1.5f;

        private readonly Dictionary<int, Quaternion> rolled = new Dictionary<int, Quaternion>(); // Cat id: its turn away from the camera.

        // Turns a ball by the way it moved over the floor since the last frame.
        private void Roll(int id, Vector3 was, Vector3 now, float dt)
        {
            if (Motion.Calm || dt <= 0) return;
            var step = now - was;
            step.y = 0;
            var length = step.magnitude;
            if (!rolled.TryGetValue(id, out var turn)) turn = Quaternion.identity;
            if (length / dt > SlowSpeed)
                turn = Quaternion.AngleAxis(length / (Size / 2) * Mathf.Rad2Deg * RollShare, Vector3.Cross(Vector3.up, step / length)) * turn;
            else turn = Quaternion.Slerp(Quaternion.identity, turn, Mathf.Exp(-FaceRate * dt));
            rolled[id] = turn;
        }

        // Which way a cat's face looks: at the camera, turned away by what is left of its roll.
        private Quaternion Looking(int id, Quaternion camera)
        {
            if (!rolled.TryGetValue(id, out var turn)) return camera;
            if (!inFunnel.ContainsKey(id)) // On the belt or on its way there.
            {
                turn = Quaternion.Slerp(Quaternion.identity, turn, Mathf.Exp(-FaceRate * Time.deltaTime));
                if (Quaternion.Angle(turn, Quaternion.identity) < Faced) rolled.Remove(id);
                else rolled[id] = turn;
            }
            return turn * camera;
        }
    }
}
