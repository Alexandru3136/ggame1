using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TrackingTextTests
    {
        [Test]
        public void TheTrackingQuestionIsInEveryLanguage()
        {
            var texts = Texts.All.Select(l => Texts.In(l, () => Texts.TrackingAsk)).ToList();
            Assert.That(texts.Distinct().Count(), Is.EqualTo(Texts.All.Length));
            Assert.That(texts, Has.All.Length.InRange(30, 150), "a sentence, short enough for the system's card");
            Assert.That(texts[(int)Language.English], Does.Contain("ads"));
        }

        [Test]
        public void InSpeaksOneLanguageAndGoesBack()
        {
            Texts.Language = Language.German;
            try
            {
                Assert.That(Texts.In(Language.Romanian, () => Texts.TrackingAsk), Does.StartWith("Așa"));
                Assert.That(Texts.Language, Is.EqualTo(Language.German));
            }
            finally { Texts.Language = Language.Romanian; }
        }
    }
}
