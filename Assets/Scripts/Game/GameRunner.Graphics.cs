using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        private readonly FrameWatch frames = new FrameWatch();
        private GraphicsTier graphics;

        // The light, then the tier: the saved one, or the one the phone's memory allows.
        private void SetUpStage()
        {
            StageLight.SetUp();
            graphics = GraphicsTiers.Start(SystemInfo.systemMemorySize, profile.Graphics);
            GraphicsQuality.Apply(graphics);
#if UNITY_EDITOR || TEST_BUILD // As TestBuild.On, which is a constant.
            Debug.Log($"Graphics: {graphics} ({SystemInfo.systemMemorySize} MB).");
#endif
        }

        // Counts frames only while a level plays; a slow stretch steps the tier down for good.
        private void WatchFrames(bool playing)
        {
            if (!playing)
            {
                frames.Reset();
                return;
            }
            if (!frames.Slow(Time.unscaledDeltaTime) || graphics == GraphicsTier.Low) return;
            graphics = GraphicsTiers.Lower(graphics);
            profile.Graphics = graphics;
            GraphicsQuality.Apply(graphics);
            Persist();
#if UNITY_EDITOR || TEST_BUILD
            Debug.Log($"Graphics stepped down to {graphics}: play ran under {FrameWatch.SlowFps} fps.");
#endif
        }
    }
}
