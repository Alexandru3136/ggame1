using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class BasketCardTests
    {
        // One basket of each kind, second in its column: covered, double, chained, moving, rainbow, blinking, color, impatient, mixed, linked.
        [TestCase(Tutorial.CoveredBasket, "R R? R|G G G|B B B|Y Y Y")]
        [TestCase(Tutorial.DoubleBasket, "R R2|G G G|B B B|Y Y Y")]
        [TestCase(Tutorial.ChainedBasket, "R R=2 R|G G G|B B B|Y Y Y")]
        [TestCase(Tutorial.MovingBasket, "R R> R|G G G|B B B|Y Y Y")]
        [TestCase(Tutorial.BlinkingBasket, "R R^ R|G G G|B B B|Y Y Y")]
        [TestCase(Tutorial.ImpatientBasket, "R R! R|G G G|B B B|Y Y Y")]
        [TestCase(Tutorial.MixedBasket, "R R/G/R R|G G/R/G G|B B B|Y Y Y")]
        [TestCase(Tutorial.LinkedBasket, "R R&1 R|G G&1 G|B B B|Y Y Y")]
        public void ItsArrowHasABasketOfItsKind(Tutorial card, string baskets)
        {
            var session = new GameSession(LevelText.Parse(20, "R|G|B|Y", baskets), BeltLayout.Default);
            var hint = Tutorials.Due(session, 400, Tutorials.All.Where(t => t != card).ToHashSet());
            Assert.That(hint?.Column, Is.EqualTo(0));
            Assert.That(session.BasketColumn(0).Select(b => Tutorials.Shows(card, b)).Take(2), Is.EqualTo(new[] { false, true }));
        }

        [Test]
        public void EveryBasketCardOpensClearOfTheBaskets()
        {
            foreach (var tutorial in Tutorials.All)
                Assert.That(Tutorials.OnBaskets(tutorial), Is.EqualTo(tutorial.ToString().EndsWith("Basket")), tutorial.ToString());
        }
    }
}
