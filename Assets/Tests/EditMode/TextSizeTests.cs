using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TextSizeTests
    {
        [Test]
        public void UntouchedTheTextFollowsThePhoneWithinBounds()
        {
            Assert.That(TextSize.Factor(null, 1), Is.EqualTo(1));
            Assert.That(TextSize.Factor(null, 0.85f), Is.EqualTo(1), "a small phone font never shrinks the game's text");
            Assert.That(TextSize.Factor(null, 1.15f), Is.EqualTo(1.15f));
            Assert.That(TextSize.Factor(null, 2f), Is.EqualTo(TextSize.Largest), "the largest phone fonts would not fit the cards");
        }

        [Test]
        public void TheSwitchSetsAFloorOrTurnsItOff()
        {
            Assert.That(TextSize.Factor(true, 1), Is.EqualTo(TextSize.Larger));
            Assert.That(TextSize.Factor(true, 1.3f), Is.EqualTo(1.3f), "on, a larger phone font still counts");
            Assert.That(TextSize.Factor(false, 1.3f), Is.EqualTo(1), "off is off whatever the phone says");
        }

        [Test]
        public void TheSwitchShowsOnForALargePhoneFontUntilTouched()
        {
            Assert.That(TextSize.On(null, 1), Is.False);
            Assert.That(TextSize.On(null, TextSize.SystemLarge), Is.True);
            Assert.That(TextSize.On(false, 1.3f), Is.False);
            Assert.That(TextSize.On(true, 1), Is.True);
        }

        [Test]
        public void OnlyBodyTextFromTwelveUnitsGrowsToWholeUnits()
        {
            Assert.That(TextSize.Scaled(11, 1.3f), Is.EqualTo(11), "badges and tags sit in fixed boxes");
            Assert.That(TextSize.Scaled(12, 1.2f), Is.EqualTo(14));
            Assert.That(TextSize.Scaled(13, 1.2f), Is.EqualTo(16));
            Assert.That(TextSize.Scaled(15, 1), Is.EqualTo(15));
            Assert.That(TextSize.Scaled(15, 0.5f), Is.EqualTo(15));
        }
    }
}
