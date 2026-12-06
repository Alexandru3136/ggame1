namespace CatConveyor.Core
{
    /// <summary>Runtime crate on the board. Created from a <see cref="CrateSpec"/>.</summary>
    public sealed class Crate
    {
        public const int CatCount = 3;

        public Crate(CrateSpec spec)
        {
            Coat = spec.Coat;
            Hidden = spec.Hidden;
            Sleepy = spec.Sleepy;
        }

        public Coat Coat { get; }
        public bool Hidden { get; internal set; }
        public bool Sleepy { get; internal set; }
    }
}
