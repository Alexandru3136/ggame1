using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class PuppyTests
    {
        private const string Crates = "R|G|B|Y";
        private const string Baskets = "R R R|G G G|B B B|Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        private static GameSession Session(int stay, int capacity = 20, string baskets = Baskets) =>
            new GameSession(LevelText.Parse(capacity, Crates, baskets, stay), BeltLayout.Default);

        [Test]
        public void ALevelHasItOnlyIfItCanGetOff()
        {
            Assert.That(LevelText.Parse(20, Crates, Baskets).Puppy, Is.Zero);
            Assert.That(LevelText.Parse(20, Crates, Baskets, 6).Puppy, Is.EqualTo(6));
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, Crates, Baskets, 12), "with the last basket the level is over");
            Assert.Throws<ArgumentException>(() => LevelText.Parse(20, Crates, Baskets, -1));
            var none = Session(0);
            Assert.That((none.PuppySlot, none.Load), Is.EqualTo((-1, 0)));
        }

        [Test]
        public void ItTakesAPlaceAndRidesWithItsPocket()
        {
            var session = Session(3);
            Assert.That((session.Load, session.Belt.Count), Is.EqualTo((1, 0)));
            var pocket = session.Belt.PocketAt(session.PuppySlot);
            var before = session.PuppySlot;
            session.Tick();
            Assert.That(session.PuppySlot, Is.EqualTo((before + 1) % session.Belt.SlotCount));
            session.TapCrate(0);
            for (var t = 0; t < 2 * session.Belt.SlotCount; t++)
            {
                if (session.PuppyStay == 0) break;
                Assert.That(session.Belt[session.PuppySlot], Is.Null, "no cat gets into its pocket");
                Assert.That(session.Free(session.PuppySlot), Is.False);
                Assert.That(session.Belt.PocketAt(session.PuppySlot), Is.EqualTo(pocket));
                session.Tick();
            }
        }

        [Test]
        public void ItGetsOffWithTheLastBasketItWaitedFor()
        {
            var session = Session(3);
            session.TapCrate(0); // Nine red cats fill the three red baskets.
            var (cleared, left) = (0, -1);
            for (var t = 0; t < 600 && left < 0; t++)
            {
                session.Tick();
                foreach (var e in session.DrainEvents())
                {
                    if (e.Type == GameEventType.BasketCleared) cleared++;
                    if (e.Type == GameEventType.PuppyLeft) left = e.Slot;
                }
                Assert.That(session.PuppyStay, Is.EqualTo(3 - cleared));
            }
            Assert.That((cleared, left >= 0), Is.EqualTo((3, true)));
            Assert.That((session.PuppySlot, session.Load), Is.EqualTo((-1, session.Belt.Count)));
        }

        [TestCase(0, 5)]
        [TestCase(4, 4)]
        public void ABeltFullWithItIsLostOneCatEarlier(int stay, int cats)
        {
            // Every red basket waits behind a green one, so the red cats stay on the belt.
            var session = new GameSession(LevelText.Parse(5, "R|G", "G R|G R|G R|", stay), BeltLayout.Default);
            session.TapCrate(0);
            for (var t = 0; t < 1000 && session.Status == GameStatus.Playing; t++) session.Tick();
            Assert.That(session.Status, Is.EqualTo(GameStatus.Lost));
            Assert.That((session.Belt.Count, session.Load), Is.EqualTo((cats, 5)));
        }

        [Test]
        public void TheMagnetNeverPullsItAndItsBasketsCount()
        {
            var session = Session(2);
            session.TapCrate(0);
            for (var t = 0; t < 8; t++) session.Tick();
            var filled = session.BasketColumn(0).Count;
            session.Magnet();
            Assert.That(session.PuppyStay, Is.EqualTo(Math.Max(0, 2 - (filled - session.BasketColumn(0).Count))));
        }

        [Test]
        public void TheBotWinsWithIt() =>
            Assert.That(LevelBot.WinRate(LevelText.Parse(20, Crates, Baskets, 6), BeltLayout.Default, 10, 0, 1), Is.GreaterThan(0));

        [Test]
        public void ThePatternPutsItOnTheBelt()
        {
            var p = DifficultyCurve.For(LevelPatterns.FirstPuppy);
            Assert.That(LevelGenerator.Generate(p, 1).Puppy, Is.EqualTo(DifficultyCurve.PuppyStay));
            Assert.That(LevelGenerator.Generate(DifficultyCurve.For(LevelPatterns.FirstPuppy - 1), 1).Puppy, Is.Zero);
        }

        [Test]
        public void TheCardExplainsItInEveryLanguage()
        {
            var hint = Tutorials.Due(Session(6), LevelPatterns.FirstPuppy, Tutorials.All.Where(t => t != Tutorial.BeltPuppy).ToHashSet());
            Assert.That((hint?.Tutorial, hint?.Index), Is.EqualTo(((Tutorial?)Tutorial.BeltPuppy, (int?)TutorialHint.Puppy)));
            foreach (Language language in Enum.GetValues(typeof(Language)))
            {
                Texts.Language = language;
                Assert.That(Texts.TutorialTitle(Tutorial.BeltPuppy), Is.Not.EqualTo(Texts.TutorialTitle(Tutorial.LayeredCrate)));
                Assert.That(Texts.TutorialBody(Tutorial.BeltPuppy), Is.Not.Empty.And.Not.EqualTo(Texts.TutorialBody(Tutorial.LayeredCrate)));
                Assert.That(Texts.Woof, Is.Not.Empty.And.Not.EqualTo(Texts.Meow));
            }
        }
    }
}
