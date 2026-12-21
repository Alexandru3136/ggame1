using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class SpokenTests
    {
        [Test]
        public void AButtonIsNamedByItsWordsInOrder()
        {
            Assert.That(Spoken.Join(new[] { "Continuă", "50" }), Is.EqualTo("Continuă, 50"));
            Assert.That(Spoken.Join(new[] { "Sunet", "Efectele\nsonore  " }), Is.EqualTo("Sunet, Efectele sonore"));
        }

        [Test]
        public void IconSignsAndBlanksAreNotRead()
        {
            Assert.That(Spoken.Join(new[] { "×" }), Is.Empty);
            Assert.That(Spoken.Join(new[] { "Limba", "Română", "›" }), Is.EqualTo("Limba, Română"));
            Assert.That(Spoken.Join(new[] { "", null, " ", "-", "+" }), Is.Empty);
            Assert.That(Spoken.Join(null), Is.Empty);
        }

        [Test]
        public void OnlyAScreenSizedElementCoversWhatIsUnder()
        {
            Assert.That(Spoken.Covers(360, 740, 360, 740), Is.True);
            Assert.That(Spoken.Covers(358, 730, 360, 740), Is.True, "a rounding short of the screen still covers it");
            Assert.That(Spoken.Covers(300, 400, 360, 740), Is.False, "a card in the middle leaves the screen around it");
            Assert.That(Spoken.Covers(360, 740, 0, 0), Is.False);
        }
    }
}
