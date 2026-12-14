using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Turns game events into sounds and vibrations (<see cref="FeedbackRules"/>), each only while its setting
    /// is on, and the funnel's knocks into soft, low clicks, louder the harder the hit.
    /// </summary>
    public sealed class FeedbackPlayer
    {
        // A knock is the click an octave down; at most one per KnockGap, the hardest since the last.
        private const float KnockPitch = .55f, KnockGap = .05f, QuietKnock = .1f, LoudKnock = .45f;
        private const float HardKnock = FunnelSim.LandImpact * 1.6f;

        private readonly SoundPlayer sound;
        private readonly HapticPlayer haptics = new HapticPlayer();
        private readonly List<float> knocks = new List<float>();
        private float lastKnock = float.MinValue, pending;

        public FeedbackPlayer(GameObject host)
        {
            sound = new SoundPlayer(host);
        }

        public void Play(GameEvent e, Profile profile)
        {
            if (profile.Sound)
                foreach (var cue in FeedbackRules.Sounds(e)) sound.Play(cue);
            if (profile.Haptics) haptics.Play(FeedbackRules.HapticFor(e));
        }

        /// <summary>Plays the funnel's knocks since the last frame.</summary>
        public void Knock(FunnelSim funnel, Profile profile)
        {
            knocks.Clear();
            funnel.TakeImpacts(knocks);
            if (!profile.Sound) return;
            foreach (var k in knocks) pending = Mathf.Max(pending, k);
            if (pending <= 0 || Time.time - lastKnock < KnockGap) return;
            var hard = Mathf.InverseLerp(FunnelSim.MinImpact, HardKnock, pending);
            sound.Play(new SoundCue(Cue.Click), Mathf.Lerp(QuietKnock, LoudKnock, hard), KnockPitch);
            lastKnock = Time.time;
            pending = 0;
        }
    }
}
