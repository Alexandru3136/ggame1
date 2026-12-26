using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Loops the background tune (<see cref="SoundFiles.Music"/>) while the Music setting is on, fading in and
    /// out. It is paused, not stopped, under an ad, and goes on from there afterwards, and steps back for the
    /// jingle at the end of a level (<see cref="Duck"/>).
    /// </summary>
    public sealed class MusicPlayer
    {
        private const float Level = .42f, FadeSeconds = .6f; // Under the effects, which carry the play.
        private const float DuckedLevel = .25f, DuckSeconds = 2.4f;

        private readonly AudioSource source;
        private float ducked;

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

        /// <summary>Quietens the tune for the time of a jingle.</summary>
        public void Duck() => ducked = DuckSeconds;

        /// <summary>Called each frame: whether the tune should be heard now.</summary>
        public void Step(bool on, bool underAd)
        {
            if (source == null) return;
            if (underAd)
            {
                if (source.isPlaying) source.Pause();
                return;
            }
            ducked -= Time.unscaledDeltaTime;
            var target = !on ? 0 : ducked > 0 ? Level * DuckedLevel : Level;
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
