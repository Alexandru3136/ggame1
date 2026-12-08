namespace CatConveyor.Core
{
    /// <summary>Runtime crate on the board. Created from a <see cref="CrateSpec"/>.</summary>
    public sealed class Crate
    {
        public const int CatCount = 9;

        /// <summary>Big cats in a big crate: every third one.</summary>
        public const int BigCount = 3;

        public Crate(CrateSpec spec)
        {
            Coat = spec.Coat;
            Hidden = spec.Hidden;
            Sleepy = spec.Sleepy;
            Big = spec.Big;
        }

        public Coat Coat { get; }
        public bool Hidden { get; internal set; }
        public bool Sleepy { get; internal set; }
        /// <summary>Holds <see cref="BigCount"/> big cats among its <see cref="CatCount"/>.</summary>
        public bool Big { get; }

        /// <summary>Whether cat <paramref name="index"/> (0-based, in pouring order) of this crate is big.</summary>
        public bool IsBigCat(int index) => Big && index % (CatCount / BigCount) == CatCount / BigCount - 1;
    }
}
