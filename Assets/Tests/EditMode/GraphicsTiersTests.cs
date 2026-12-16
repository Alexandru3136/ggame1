using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class GraphicsTiersTests
    {
        [Test]
        public void ThePhonesMemoryPicksTheTier()
        {
            Assert.That(GraphicsTiers.ForMemory(1800), Is.EqualTo(GraphicsTier.Low), "2 GB phone");
            Assert.That(GraphicsTiers.ForMemory(2800), Is.EqualTo(GraphicsTier.Low), "3 GB phone");
            Assert.That(GraphicsTiers.ForMemory(3700), Is.EqualTo(GraphicsTier.Medium), "4 GB phone");
            Assert.That(GraphicsTiers.ForMemory(5600), Is.EqualTo(GraphicsTier.High), "6 GB phone");
            Assert.That(GraphicsTiers.ForMemory(GraphicsTiers.MediumFromMegabytes - 1), Is.EqualTo(GraphicsTier.Low));
            Assert.That(GraphicsTiers.ForMemory(GraphicsTiers.HighFromMegabytes), Is.EqualTo(GraphicsTier.High));
            Assert.That(GraphicsTiers.ForMemory(0), Is.EqualTo(GraphicsTier.Low), "unknown memory");
        }

        [Test]
        public void ASavedTierIsUsedInsteadOfTheMemory()
        {
            Assert.That(GraphicsTiers.Start(8000, null), Is.EqualTo(GraphicsTier.High));
            Assert.That(GraphicsTiers.Start(8000, GraphicsTier.Medium), Is.EqualTo(GraphicsTier.Medium));
            Assert.That(GraphicsTiers.Start(2000, GraphicsTier.High), Is.EqualTo(GraphicsTier.High));
        }

        [Test]
        public void SteppingDownStopsAtLow()
        {
            Assert.That(GraphicsTiers.Lower(GraphicsTier.High), Is.EqualTo(GraphicsTier.Medium));
            Assert.That(GraphicsTiers.Lower(GraphicsTier.Medium), Is.EqualTo(GraphicsTier.Low));
            Assert.That(GraphicsTiers.Lower(GraphicsTier.Low), Is.EqualTo(GraphicsTier.Low));
        }

        [Test]
        public void ALowerTierNeverDrawsMore()
        {
            var looks = new[] { GraphicsTier.High, GraphicsTier.Medium, GraphicsTier.Low }.Select(GraphicsTiers.Look).ToList();
            Assert.That(looks[0].SoftShadows, Is.True, "only High has soft shadows");
            Assert.That(looks.Skip(1).Any(l => l.SoftShadows), Is.False);
            for (var i = 1; i < looks.Count; i++)
            {
                Assert.That(looks[i].Msaa, Is.LessThan(looks[i - 1].Msaa));
                Assert.That(looks[i].ShadowMap, Is.LessThanOrEqualTo(looks[i - 1].ShadowMap));
                Assert.That(looks[i].RenderScale, Is.LessThanOrEqualTo(looks[i - 1].RenderScale));
            }
            Assert.That(looks[2].RenderScale, Is.EqualTo(.8f));
        }

        [Test]
        public void TheSaveKeepsASteppedDownTier()
        {
            var save = SaveJson.Read(SaveJson.Write(new SaveData { Graphics = GraphicsTier.Medium }));
            Assert.That(save.Graphics, Is.EqualTo(GraphicsTier.Medium));
            StringAssert.Contains("\"graphics\": \"medium\"", SaveJson.Write(save));
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData())).Graphics, Is.Null, "a new player goes by the memory");
            Assert.That(SaveJson.Read("{\"graphics\": \"ultra\"}").Graphics, Is.Null, "an unknown tier goes by the memory");
            Assert.That(SaveJson.Read("{\"graphics\": 2}").Graphics, Is.Null);
        }

        [Test]
        public void SmoothPlayIsNeverSlow()
        {
            var watch = new FrameWatch();
            for (var i = 0; i < 60 * 30; i++) Assert.That(watch.Slow(1 / 60f), Is.False);
        }

        [Test]
        public void SlowPlayIsReportedAfterTheWindow()
        {
            var watch = new FrameWatch();
            var frames = 1;
            while (!watch.Slow(1 / 30f) && frames < 1000) frames++;
            Assert.That(frames, Is.InRange(149, 151), "about five seconds at 30 fps");
            Assert.That(watch.Slow(1 / 30f), Is.False, "the count starts again");
        }

        [Test]
        public void PlayJustUnderSixtyIsNotSlow()
        {
            var watch = new FrameWatch();
            Assert.That(Enumerable.Range(0, 50 * 20).Any(_ => watch.Slow(1 / 50f)), Is.False, "50 fps");
        }

        [Test]
        public void ALongFrameStartsTheCountOver()
        {
            var watch = new FrameWatch();
            for (var i = 0; i < 100; i++) watch.Slow(1 / 30f);
            Assert.That(watch.Slow(2f), Is.False, "a level loading");
            for (var i = 0; i < 100; i++) Assert.That(watch.Slow(1 / 30f), Is.False, "the slow frames before the hitch are forgotten");
            watch.Reset();
            for (var i = 0; i < 100; i++) Assert.That(watch.Slow(1 / 30f), Is.False, "nor after a pause");
        }
    }
}
