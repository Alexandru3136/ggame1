using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    // Balls are kept for reuse, by color, rather than made and destroyed for every cat: a ball that pops
    // in its basket, or is still on the machine when the level ends, waits hidden for the next cat of
    // its color.
    public sealed partial class BallView
    {
        private const Coat NoCoat = (Coat)(-1); // The balls of masked cats, kept apart from every color's.
        private readonly Dictionary<Coat, Stack<GameObject>> spare = new Dictionary<Coat, Stack<GameObject>>();
        private readonly Dictionary<GameObject, Coat> coatOf = new Dictionary<GameObject, Coat>();

        private GameObject Take(Coat coat)
        {
            if (spare.TryGetValue(coat, out var kept) && kept.Count > 0)
            {
                var ball = kept.Pop();
                ball.SetActive(true);
                return ball;
            }
            var made = CatBall.Make(transform, Vector3.zero, Size, coat == NoCoat ? Palette.Hidden : Palette.Of(coat));
            CatBall.Wrap(made);
            coatOf[made] = coat;
            return made;
        }

        // Puts a ball back as it was made: hidden, still, at full size, with its face off and blank.
        private void Release(GameObject ball)
        {
            if (!ball.activeSelf) return; // Already kept.
            Motion.Stop(ball.transform);
            ball.SetActive(false);
            ball.transform.localRotation = Quaternion.identity;
            ball.transform.localScale = Vector3.one * Size;
            CatBall.Show(ball, false);
            Face(ball).transform.parent.localScale = Vector3.one;
            Face(ball).sprite = null;
            if (!spare.TryGetValue(coatOf[ball], out var kept)) spare[coatOf[ball]] = kept = new Stack<GameObject>();
            kept.Push(ball);
        }

        // Every ball still out, on the machine or popping in a basket, goes back for the next level.
        private void ReleaseAll()
        {
            foreach (var ball in coatOf.Keys) Release(ball);
        }
    }
}
