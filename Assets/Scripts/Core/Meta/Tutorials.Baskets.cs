namespace CatConveyor.Core
{
    public static partial class Tutorials
    {
        /// <summary>
        /// Whether <paramref name="basket"/> is one that <paramref name="tutorial"/>'s card is about: its arrow points at the
        /// nearest. False for every basket when the card is about something else.
        /// </summary>
        public static bool Shows(Tutorial tutorial, Basket basket)
        {
            switch (tutorial)
            {
                case Tutorial.CoveredBasket: return basket.Covered;
                case Tutorial.DoubleBasket: return basket.Double && !basket.Rainbow;
                case Tutorial.ChainedBasket: return basket.Chain > 0;
                case Tutorial.MovingBasket: return basket.Way != 0;
                case Tutorial.RainbowBasket: return basket.Rainbow;
                case Tutorial.BlinkingBasket: return basket.Blink;
                case Tutorial.ColorBasket: return basket.Shift;
                case Tutorial.ImpatientBasket: return basket.Patience > 0;
                case Tutorial.MixedBasket: return basket.Mix != null;
                case Tutorial.LinkedBasket: return basket.Partner != null;
                default: return false;
            }
        }

        /// <summary>Whether a card is about a kind of basket: it opens at the top of the screen, clear of the baskets.</summary>
        public static bool OnBaskets(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.CoveredBasket:
                case Tutorial.DoubleBasket:
                case Tutorial.ChainedBasket:
                case Tutorial.MovingBasket:
                case Tutorial.RainbowBasket:
                case Tutorial.BlinkingBasket:
                case Tutorial.ColorBasket:
                case Tutorial.ImpatientBasket:
                case Tutorial.MixedBasket:
                case Tutorial.LinkedBasket: return true;
                default: return false;
            }
        }
    }
}
