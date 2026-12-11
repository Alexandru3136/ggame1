namespace CatConveyor.Game
{
    /// <summary>
    /// Whether this is a test build: the Editor, and builds with the TEST_BUILD define, which every
    /// CI build has. Test builds fall back to the simulated store and ads while the real ones are
    /// not ready; a store release build must leave the define out.
    /// </summary>
    public static class TestBuild
    {
#if UNITY_EDITOR || TEST_BUILD
        public const bool On = true;
#else
        public const bool On = false;
#endif
    }
}
