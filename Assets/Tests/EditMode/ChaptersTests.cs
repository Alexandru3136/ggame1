using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class ChaptersTests
    {
        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void ChaptersGrowFromTenLevelsToTwentyFive()
        {
            Assert.That(Enumerable.Range(0, 5).Select(Chapters.Size), Is.EqualTo(new[] { 10, 15, 20, 25, 25 }));
            Assert.That(Enumerable.Range(0, 5).Select(Chapters.First), Is.EqualTo(new[] { 1, 11, 26, 46, 71 }));
            Assert.That(Enumerable.Range(0, 5).Select(Chapters.Last), Is.EqualTo(new[] { 10, 25, 45, 70, 95 }));
        }

        [Test]
        public void EveryLevelIsInOneChapter()
        {
            for (var chapter = 0; chapter < 60; chapter++)
            {
                Assert.That(Chapters.Size(chapter) % 5, Is.Zero, "the road's rows of five stay full");
                Assert.That(Chapters.Of(Chapters.First(chapter)), Is.EqualTo(chapter));
                Assert.That(Chapters.Of(Chapters.Last(chapter)), Is.EqualTo(chapter));
                Assert.That(Chapters.First(chapter + 1), Is.EqualTo(Chapters.Last(chapter) + 1));
            }
            Assert.That(Chapters.Of(0), Is.Zero, "a new save");
        }

        [Test]
        public void OnlyAChaptersLastLevelEndsIt()
        {
            var ends = Enumerable.Range(0, 100).Where(Chapters.Ends);
            Assert.That(ends, Is.EqualTo(new[] { 10, 25, 45, 70, 95 }));
        }

        [Test]
        public void APrizeWaitsOnceItsChapterIsDone()
        {
            Assert.That(Chapters.Ready(10, 0), Is.False, "the tenth level is still to win");
            Assert.That(Chapters.Ready(11, 0), Is.True);
            Assert.That(Chapters.Ready(11, 1), Is.False, "taken");
            Assert.That(Chapters.Ready(30, 1), Is.True, "the second chapter is done too");
            Assert.That(Chapters.Ready(30, 2), Is.False);
        }

        [Test]
        public void PrizesGrowToFiveHundredCoinsWithEachBoosterInTurn()
        {
            Assert.That(Enumerable.Range(0, 9).Select(c => Chapters.Prize(c).Coins), Is.EqualTo(new[] { 150, 200, 250, 300, 350, 400, 450, 500, 500 }));
            Assert.That(Enumerable.Range(0, 3).Select(c => Chapters.Prize(c).Booster), Is.EquivalentTo(BoosterInventory.All.Cast<Booster?>()));
            Assert.That(Chapters.Prize(500).Coins, Is.EqualTo(500));
        }

        [Test]
        public void TakenPrizesAreSaved()
        {
            var save = SaveJson.Read(SaveJson.Write(new SaveData { ChapterPrizes = 3 }));
            Assert.That(save.ChapterPrizes, Is.EqualTo(3));
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData { ChapterPrizes = -2 })).ChapterPrizes, Is.Zero);
            Assert.That(SaveJson.Read("{\"version\": 1, \"level\": 5}").ChapterPrizes, Is.Zero, "an older save took none");
        }

        [Test]
        public void EveryFourthChapterBringsACapsule()
        {
            var withCapsule = Enumerable.Range(0, 12).Where(Chapters.Capsule).ToList();
            Assert.That(withCapsule, Is.EqualTo(new[] { 3, 7, 11 }));
            Assert.That(Chapters.Last(3), Is.EqualTo(70), "the first at level 70");
            Assert.That(GaMapping.Map(Analytics.ChapterPrize(3, 300)).Fields["capsule"], Is.EqualTo(1));
            Assert.That(GaMapping.Map(Analytics.ChapterPrize(2, 250)).Fields["capsule"], Is.EqualTo(0));
        }

        [Test]
        public void CapsulesWonWaitInTheSave()
        {
            Assert.That(SaveJson.Read(SaveJson.Write(new SaveData { GiftCapsules = 2 })).GiftCapsules, Is.EqualTo(2));
            Assert.That(SaveJson.Read("{\"version\": 1, \"gift_capsules\": -1}").GiftCapsules, Is.Zero);
            Assert.That(SaveJson.Read("{\"version\": 1}").GiftCapsules, Is.Zero, "an older save has none");
        }

        [Test]
        public void EveryLanguageNamesTheRoadCapsule()
        {
            try
            {
                foreach (var language in Texts.All)
                {
                    Texts.Language = language;
                    Assert.That(Texts.ACapsule, Is.Not.Empty, language.ToString());
                    StringAssert.Contains("2", Texts.RoadCapsules(2), language.ToString());
                }
            }
            finally
            {
                Texts.Language = Language.Romanian;
            }
        }

        [Test]
        public void TheRoadIsAnalyticsChapterByChapter()
        {
            var call = GaMapping.Map(Analytics.ChapterPrize(2, 250));
            Assert.That(call.Id, Is.EqualTo("chapter:3"));
            Assert.That(call.Fields["coins"], Is.EqualTo(250));
        }

        [Test]
        public void EveryLanguageNamesTwelvePlacesThenRoundsThem()
        {
            foreach (var language in Texts.All)
            {
                Texts.Language = language;
                var places = Enumerable.Range(0, 12).Select(Texts.Place).ToList();
                Assert.That(places.Distinct().Count(), Is.EqualTo(12), language.ToString());
                Assert.That(places.All(p => p.Length > 0 && char.IsUpper(p[0])), Is.True, language.ToString());
                Assert.That(Texts.Place(12), Is.EqualTo(places[0] + " 2"));
                Assert.That(Texts.Place(25), Is.EqualTo(places[1] + " 3"));
                StringAssert.Contains(places[2], Texts.Chapter(2));
                StringAssert.Contains("3", Texts.Chapter(2));
                StringAssert.Contains(places[0], Texts.ChapterDone(0));
            }
        }
    }
}
