using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Plays the background tune, and turns game events into sounds and vibrations (<see cref="FeedbackRules"/>),
    /// each only while its setting is on, and the funnel's knocks into soft, low clicks, louder the harder
    /// the hit. It also says no to a refused tap and beats while a full belt runs out its lap.
    /// </summary>
    public sealed class FeedbackPlayer
    {
        // A knock is the click an octave down; at most one per KnockGap, the hardest since the last.
        private const float KnockPitch = .55f, KnockGap = .05f, QuietKnock = .1f, LoudKnock = .45f;
        private const float HardKnock = FunnelSim.LandImpact * 1.6f;

        private readonly SoundPlayer sound;
        private readonly MusicPlayer music;
        private readonly HapticPlayer haptics = new HapticPlayer();
        private readonly List<float> knocks = new List<float>();
        private float lastKnock = float.MinValue, pending;
        private int lastDanger;

        public FeedbackPlayer(GameObject host)
        {
            sound = new SoundPlayer(host);
            music = new MusicPlayer(host);
        }

        public void Play(GameEvent e, Profile profile)
        {
            if (profile.Sound)
                foreach (var cue in FeedbackRules.Sounds(e)) sound.Play(cue);
            Buzz(FeedbackRules.HapticFor(e), profile);
        }

        /// <summary>Called each frame: the background tune follows the Music setting and pauses under an ad.</summary>
        public void Music(Profile profile, bool underAd) => music.Step(profile.Music, underAd);

        /// <summary>A tapped crate that does not open says no.</summary>
        public void Tapped(TapResult result, Profile profile) => Buzz(FeedbackRules.HapticFor(result), profile);

        /// <summary>A vibration outside the game events: a booster, a capsule, a purchase.</summary>
        public void Buzz(Haptic haptic, Profile profile)
        {
            if (profile.Haptics) haptics.Play(haptic);
        }

        /// <summary>Beats while the belt is full with no drop, once per belt tick that calls for it.</summary>
        public void Danger(GameSession session, Profile profile)
        {
            var ticks = session.TicksWithoutDrop;
            if (ticks == lastDanger) return;
            lastDanger = ticks;
            if (FeedbackRules.Heartbeat(ticks, session.Belt.SlotCount)) Buzz(Haptic.Beat, profile);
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
