using System;

namespace CatConveyor.Core
{
    /// <summary>
    /// A product sold for real money, at the price the store charged: in the player's currency
    /// (ISO 4217, "EUR") as the store listed it. Only the real store makes sales; the simulated one
    /// in test builds gives products away.
    /// </summary>
    public readonly struct Sale
    {
        public Sale(Product product, decimal price, string currency)
        {
            Product = product;
            Price = price;
            Currency = currency ?? "";
        }

        public Product Product { get; }
        public decimal Price { get; }
        public string Currency { get; }

        /// <summary>The price in hundredths of the currency (99 for 0.99), as GameAnalytics takes it.</summary>
        public int Cents => (int)Math.Round(Price * 100, MidpointRounding.AwayFromZero);
    }
}
