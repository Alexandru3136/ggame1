namespace CatConveyor.Core
{
    public sealed class Cat
    {
        public Cat(int id, Coat coat)
        {
            Id = id;
            Coat = coat;
        }

        public int Id { get; }
        public Coat Coat { get; }

        /// <summary>Ticks spent on the belt. Presentation uses it for the grumpy mood.</summary>
        public int Age { get; internal set; }
    }
}
