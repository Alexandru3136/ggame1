namespace CatConveyor.Core
{
    public sealed class Basket
    {
        public const int Size = 3;

        /// <summary>Baskets one crate fills.</summary>
        public const int PerCrate = Crate.CatCount / Size;

        public Basket(Coat coat)
        {
            Coat = coat;
        }

        public Coat Coat { get; }
        public int Count { get; internal set; }
        public bool IsFull => Count >= Size;
    }
}
