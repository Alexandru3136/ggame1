namespace CatConveyor.Core
{
    /// <summary>
    /// Tells when play runs well under 60 frames a second: fed each frame's length while a level
    /// plays, it reports a slow stretch once <see cref="Window"/> seconds averaged under
    /// <see cref="SlowFps"/>, then starts counting again. One long frame, from loading a level or
    /// the app coming back, starts the count over instead of counting as slow play.
    /// </summary>
    public sealed class FrameWatch
    {
        public const float Window = 5f;
        public const float SlowFps = 45f;
        public const float Hitch = .5f;

        private float time;
        private int frames;

        /// <summary>Adds one frame; true when it ends a slow stretch.</summary>
        public bool Slow(float seconds)
        {
            if (seconds <= 0) return false;
            if (seconds > Hitch)
            {
                Reset();
                return false;
            }
            time += seconds;
            frames++;
            if (time < Window) return false;
            var slow = frames / time < SlowFps;
            Reset();
            return slow;
        }

        /// <summary>Forgets the frames counted; play paused or a level loaded.</summary>
        public void Reset()
        {
            time = 0;
            frames = 0;
        }
    }
}
