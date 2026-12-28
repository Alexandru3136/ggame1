using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Plays the background tune, and turns game events into sounds and vibrations (<see cref="FeedbackRules"/>),
    /// each only while its setting is on, and the funnel's knocks into the sound of wood, louder the harder the hit.
    /// It also sounds buttons, boosters and rewards, says no to a refused tap and beats while a full belt runs out
    /// its lap.
    /// </summary>
    public sealed class FeedbackPlayer
    {
        // At most one knock per KnockGap, the hardest since the last.
        private const float KnockGap = .05f, QuietKnock = .1f, LoudKnock = .45f;
        private const float HardKnock = FunnelSim.LandImpact * 1.6f;

        private readonly SoundPlayer sound;
        private readonly MusicPlayer music;
        private readonly HapticPlayer haptics = new HapticPlayer();
        private readonly List<float> knocks = new List<float>();
        private float lastKnock = float.MinValue, pending;
        private int lastDanger, splits;
        private const float GateGap = .5f; // One sound for all the balls of a crate.
        private float lastSplit = float.MinValue;

        public FeedbackPlayer(GameObject host)
        {
            sound = new SoundPlayer(host);
            music = new MusicPlayer(host);
        }

        public void Play(GameEvent e, Profile profile)
        {
            foreach (var cue in FeedbackRules.Sounds(e)) Sound(cue.Cue, profile, cue.Step);
            if (e.Type == GameEventType.Won || e.Type == GameEventType.Lost) music.Duck();
            Buzz(FeedbackRules.HapticFor(e), profile);
        }

        /// <summary>Called each frame: the background tune follows the Music setting and pauses under an ad.</summary>
        public void Music(Profile profile, bool underAd) => music.Step(profile.Music, underAd);

        /// <summary>A tapped crate that does not open says no.</summary>
        public void Tapped(TapResult result, Profile profile)
        {
            var no = FeedbackRules.HapticFor(result);
            if (no != Haptic.None) Sound(Cue.Nope, profile);
            Buzz(no, profile);
        }

        /// <summary>Any button of the HUD and the screens.</summary>
        public void Button(Profile profile) => Sound(Cue.Button, profile);

        /// <summary>A booster or a Continue at work.</summary>
        public void Booster(Profile profile)
        {
            Sound(Cue.Booster, profile);
            Buzz(Haptic.Medium, profile);
        }

        /// <summary>A gift, a prize, a capsule or a purchase.</summary>
        public void Reward(Profile profile)
        {
            Sound(Cue.Reward, profile);
            Buzz(Haptic.Success, profile);
        }

        private void Sound(Cue cue, Profile profile, int step = 0)
        {
            if (profile.Sound) sound.Play(new SoundCue(cue, step));
        }

        private void Buzz(Haptic haptic, Profile profile)
        {
            if (profile.Haptics) haptics.Play(haptic);
        }

        /// <summary>Beats while the belt is full with no drop, once per belt tick that calls for it.</summary>
        public void Danger(GameSession session, Profile profile)
        {
            var ticks = session.TicksWithoutDrop;
            if (ticks == lastDanger) return;
            lastDanger = ticks;
            if (!FeedbackRules.Heartbeat(ticks, session.Belt.SlotCount)) return;
            Sound(Cue.Beat, profile);
            Buzz(Haptic.Beat, profile);
        }

        /// <summary>Sounds the x2 gate as a crate's balls start to double under it; call every frame.</summary>
        public void Gate(FunnelSim funnel, Profile profile)
        {
            if (funnel.Splits > splits)
            {
                if (Time.time - lastSplit > GateGap) Sound(Cue.Gate, profile);
                lastSplit = Time.time;
            }
            splits = funnel.Splits; // A new level's funnel starts from none.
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
            sound.Play(new SoundCue(Cue.Knock), Mathf.Lerp(QuietKnock, LoudKnock, hard));
            lastKnock = Time.time;
            pending = 0;
        }
    }
}
