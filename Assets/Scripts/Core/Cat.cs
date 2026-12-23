namespace CatConveyor.Core
{
    public sealed class Cat
    {
        public Cat(int id, Coat coat, bool masked = false)
        {
            Masked = masked;
            Id = id;
            Coat = coat;
        }

        public int Id { get; }
        public Coat Coat { get; }
        /// <summary>From a masked crate (<see cref="CrateSpec.Masked"/>): its color shows only from the belt on.</summary>
        public bool Masked { get; }

        /// <summary>Ticks spent on the belt. Presentation uses it for the grumpy mood.</summary>
        public int Age { get; internal set; }
    }
}
