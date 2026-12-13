using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TweenTests
    {
        [Test]
        public void EaseOutRunsFromZeroToOneAndClamps()
        {
            Assert.That(Tween.EaseOut(0), Is.EqualTo(0).Within(1e-6));
            Assert.That(Tween.EaseOut(1), Is.EqualTo(1).Within(1e-6));
            Assert.That(Tween.EaseOut(.5f), Is.GreaterThan(.5f), "fast start");
            Assert.That(Tween.EaseOut(-1), Is.EqualTo(0).Within(1e-6));
            Assert.That(Tween.EaseOut(2), Is.EqualTo(1).Within(1e-6));
        }

        [Test]
        public void PopOutSwellsThenVanishes()
        {
            Assert.That(Tween.PopOut(0), Is.EqualTo(1).Within(1e-6));
            Assert.That(Tween.PopOut(.35f), Is.EqualTo(1.2f).Within(1e-5));
            Assert.That(Tween.PopOut(.7f), Is.LessThan(1.2f));
            Assert.That(Tween.PopOut(1), Is.EqualTo(0).Within(1e-6));
        }

        [Test]
        public void PopInOvershootsAndSettlesOnOne()
        {
            Assert.That(Tween.PopIn(0, .6f), Is.EqualTo(.6f).Within(1e-6));
            Assert.That(Tween.PopIn(1, .6f), Is.EqualTo(1).Within(1e-6));
            var peak = 0f;
            for (var t = 0f; t <= 1; t += .01f) peak = System.Math.Max(peak, Tween.PopIn(t, 0));
            Assert.That(peak, Is.InRange(1.02f, 1.15f), "a small overshoot");
        }

        [Test]
        public void WobbleSwingsBothWaysAndStops()
        {
            var min = 0f; var max = 0f;
            for (var t = 0f; t <= 1; t += .01f)
            {
                min = System.Math.Min(min, Tween.Wobble(t));
                max = System.Math.Max(max, Tween.Wobble(t));
            }
            Assert.That(max, Is.GreaterThan(3));
            Assert.That(min, Is.LessThan(-3));
            Assert.That(Tween.Wobble(0), Is.EqualTo(0).Within(1e-5));
            Assert.That(Tween.Wobble(1), Is.EqualTo(0).Within(1e-5));
        }

        [Test]
        public void AFloatingTextRisesAndFadesOut()
        {
            Assert.That(Tween.Rise(0), Is.EqualTo(0).Within(1e-6));
            Assert.That(Tween.Rise(1), Is.EqualTo(1).Within(1e-6));
            Assert.That(Tween.Fade(.4f), Is.EqualTo(1));
            Assert.That(Tween.Fade(.75f), Is.EqualTo(.5f).Within(1e-6));
            Assert.That(Tween.Fade(1), Is.EqualTo(0).Within(1e-6));
        }

        [Test]
        public void ACoinArcPeaksHalfway()
        {
            Assert.That(Tween.Arc(0), Is.EqualTo(0));
            Assert.That(Tween.Arc(.5f), Is.EqualTo(1).Within(1e-6));
            Assert.That(Tween.Arc(1), Is.EqualTo(0));
        }

        [Test]
        public void AHopRisesSlowlyAndDropsFast()
        {
            Assert.That(Tween.Hop(0, .6f), Is.EqualTo(0).Within(1e-6));
            Assert.That(Tween.Hop(.6f, .6f), Is.EqualTo(1).Within(1e-6));
            Assert.That(Tween.Hop(1, .6f), Is.EqualTo(0).Within(1e-6));
            float rise = Tween.Hop(.05f, .6f), fall = Tween.Hop(.95f, .6f);
            Assert.That(fall, Is.GreaterThan(rise), "the last 5% drops further than the first 5% rises");
        }

        [Test]
        public void AFallingBallStretchesOnlyNearTheTouch()
        {
            Assert.That(Tween.Stretch(.5f, .6f, .1f), Is.EqualTo(1));
            Assert.That(Tween.Stretch(.8f, .6f, .1f), Is.EqualTo(1.05f).Within(1e-5));
            Assert.That(Tween.Stretch(1, .6f, .1f), Is.EqualTo(1.1f).Within(1e-5));
        }

        [Test]
        public void ALandingSquashesReboundsOnceAndSettles()
        {
            Assert.That(Tween.Land(0, .25f), Is.EqualTo(.75f).Within(1e-5));
            Assert.That(Tween.Land(1, .25f), Is.EqualTo(1).Within(1e-5));
            var peak = 0f;
            for (var t = 0f; t <= 1; t += .01f) peak = System.Math.Max(peak, Tween.Land(t, .25f));
            Assert.That(peak, Is.InRange(1.005f, 1.05f), "a small rebound");
        }

        [Test]
        public void AMoodChangeBlinksClosedHalfwayAndOpensAgain()
        {
            Assert.That(Tween.Blink(0, .6f), Is.EqualTo(1).Within(1e-6));
            Assert.That(Tween.Blink(.5f, .6f), Is.EqualTo(.4f).Within(1e-5));
            Assert.That(Tween.Blink(1, .6f), Is.EqualTo(1).Within(1e-5));
        }

        [Test]
        public void FlyingCoinsPayTheWholeAmountByTheLastOne()
        {
            Assert.That(Tween.Paid(254, 8, 0), Is.EqualTo(0));
            Assert.That(Tween.Paid(254, 8, 4), Is.EqualTo(127));
            Assert.That(Tween.Paid(254, 8, 7), Is.LessThan(254));
            Assert.That(Tween.Paid(254, 8, 8), Is.EqualTo(254));
            Assert.That(Tween.Paid(5, 8, 3), Is.EqualTo(1), "small rewards still end exact");
            Assert.That(Tween.Paid(5, 8, 8), Is.EqualTo(5));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => Tween.Paid(5, 0, 0));
        }
    }
}
