namespace CatConveyor.Core
{
    public sealed class Cat
    {
        public Cat(int id, Coat coat, bool big = false)
        {
            Id = id;
            Coat = coat;
            Big = big;
        }

        public int Id { get; }
        public Coat Coat { get; }
        /// <summary>A big cat takes two belt slots, one basket place.</summary>
        public bool Big { get; }
        /// <summary>Belt slots the cat takes.</summary>
        public int Slots => Big ? 2 : 1;

        /// <summary>Ticks spent on the belt. Presentation uses it for the grumpy mood.</summary>
        public int Age { get; internal set; }
    }
}
