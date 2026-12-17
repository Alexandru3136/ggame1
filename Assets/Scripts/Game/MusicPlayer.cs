using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Loops the background tune (<see cref="SoundFiles.Music"/>) while the Music setting is on, fading in and
    /// out. It is paused, not stopped, under an ad, and goes on from there afterwards.
    /// </summary>
    public sealed class MusicPlayer
    {
        private const float Level = .35f, FadeSeconds = .6f; // Under the effects, which carry the play.

        private readonly AudioSource source;

        public MusicPlayer(GameObject host)
        {
            var clip = SoundFiles.Music;
            if (clip == null) return;
            source = host.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.volume = 0;
        }

        /// <summary>Called each frame: whether the tune should be heard now.</summary>
        public void Step(bool on, bool underAd)
        {
            if (source == null) return;
            if (underAd)
            {
                if (source.isPlaying) source.Pause();
                return;
            }
            var target = on ? Level : 0;
            source.volume = Mathf.MoveTowards(source.volume, target, Level / FadeSeconds * Time.unscaledDeltaTime);
            if (on && !source.isPlaying)
            {
                if (source.time > 0) source.UnPause(); // Goes on from where the pause left it.
                else source.Play();
            }
            else if (!on && source.isPlaying && source.volume <= 0) source.Pause();
        }
    }
}
