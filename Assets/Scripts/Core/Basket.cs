namespace CatConveyor.Core
{
    public sealed class Basket
    {
        /// <summary>The holes of a basket; a double one has twice as many.</summary>
        public const int Size = 3;

        /// <summary>Baskets one crate fills.</summary>
        public const int PerCrate = Crate.CatCount / Size;

        public Basket(Coat coat, bool isDouble = false)
        {
            Coat = coat;
            Double = isDouble;
        }

        public Coat Coat { get; }
        /// <summary>Under a lid: its color stays unseen until it becomes the active basket.</summary>
        public bool Covered { get; internal set; }
        /// <summary>Two baskets in one: twice the holes, two rows of the column.</summary>
        public bool Double { get; }
        public int Holes => Double ? 2 * Size : Size;
        public int Count { get; internal set; }
        public bool IsFull => Count >= Holes;
    }
}
