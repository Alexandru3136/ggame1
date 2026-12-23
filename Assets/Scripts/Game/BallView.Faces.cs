using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    // The faces: each turns toward the camera, leaning with the belt, with the breed equipped now. A change
    // of mood is a short blink: the face squeezes shut, the new one is swapped in halfway, and it opens
    // again. Dozing off is slower than cheering up or turning grumpy, and when many cats change at once
    // (a nearly full belt, a win) they blink a moment apart, not in lockstep.
    public sealed partial class BallView
    {
        private const float BlinkTime = .18f, DozeTime = .36f, BlinkDepth = .7f, Stagger = .025f;

        private sealed class Shown
        {
            public Mood Mood, To;
            public float Clock; // Into the blink; below 0 while it waits its turn.
            public bool Blinking;
        }

        private readonly Dictionary<SpriteRenderer, Shown> shown = new Dictionary<SpriteRenderer, Shown>();

        private void TurnFaces(GameSession session, double idleSeconds)
        {
            var view = Camera.main;
            if (view == null) return;
            foreach (var pair in faces)
            {
                var face = pair.Key;
                var cat = pair.Value;
                lean.TryGetValue(cat.Id, out var roll);
                var facing = view.transform.rotation * Quaternion.Euler(0, 0, roll);
                face.transform.parent.rotation = facing; // The ball's look.
                var ball = face.transform.parent.parent.gameObject;
                CatBall.Mark(ball, coatOf[ball] == NoCoat ? null : CoatMarkSprites.Of(cat.Coat), facing);
                var mood = inBasket.Contains(face) ? Moods.InBasket : Moods.OnBelt(cat, session, idleSeconds);
                var height = Blink(face, cat.Id, mood, out var now);
                face.transform.localScale = new Vector3(1, height, 1) * CatBall.FaceSize;
                face.sprite = FaceOf?.Invoke(cat.Coat, now);
            }
        }

        // Moves a face's blink on toward `mood`; gives the face's height and the mood to show this frame.
        private float Blink(SpriteRenderer face, int id, Mood mood, out Mood now)
        {
            if (!shown.TryGetValue(face, out var s)) shown[face] = s = new Shown { Mood = mood }; // A new face shows its mood at once.
            if (!s.Blinking && mood != s.Mood)
            {
                s.To = mood;
                s.Clock = -Stagger * (id * 7 % 6);
                s.Blinking = true;
            }
            now = s.Mood;
            if (!s.Blinking) return 1;
            s.Clock += Time.deltaTime;
            if (s.Clock < 0) return 1;
            var t = s.Clock / (s.To == Mood.Sleepy ? DozeTime : BlinkTime);
            if (t < .5f) s.To = mood; // Still closing: it opens on the latest mood (the same one, if it changed back).
            else s.Mood = s.To;
            if (t >= 1) s.Blinking = false;
            now = s.Mood;
            return Tween.Blink(t, BlinkDepth);
        }
    }
}
