namespace CatConveyor.Core
{
    public sealed class Basket
    {
        public const int Size = 9;

        public Basket(Coat coat)
        {
            Coat = coat;
        }

        public Coat Coat { get; }
        public int Count { get; internal set; }
        public bool IsFull => Count >= Size;
    }
}
