using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>Turns game events into sounds and vibrations (<see cref="FeedbackRules"/>), each only while its setting is on.</summary>
    public sealed class FeedbackPlayer
    {
        private readonly SoundPlayer sound;
        private readonly HapticPlayer haptics = new HapticPlayer();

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
    }
}
