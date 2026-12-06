using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class MoodsTests
    {
        [Test]
        public void ACatRidesCalmDozesWhenIdleAndGetsGrumpyAfterALap()
        {
            // Red cats on a 12-slot belt with only a Blue basket: nothing ever drops.
            var session = new GameSession(TestLevels.JamLevel(20), TestLevels.SmallLayout());
            session.TapCrate(0);
            var first = session.Belt[0];
            Assert.That(Moods.OnBelt(first, session, 0), Is.EqualTo(Mood.Normal));
            Assert.That(Moods.OnBelt(first, session, Moods.SleepyAfterSeconds), Is.EqualTo(Mood.Sleepy));

            TestLevels.TickUntil(session, () => first.Age >= session.Belt.SlotCount);
            var youngest = Enumerable.Range(0, session.Belt.SlotCount).Select(s => session.Belt[s]).Where(c => c != null).OrderBy(c => c.Age).First();
            Assert.That(Moods.NearlyFull(session), Is.False);
            Assert.That(Moods.OnBelt(first, session, 0), Is.EqualTo(Mood.Grumpy), "a whole lap without a basket");
            Assert.That(Moods.OnBelt(first, session, Moods.SleepyAfterSeconds), Is.EqualTo(Mood.Grumpy), "too grumpy to sleep");
            Assert.That(Moods.OnBelt(youngest, session, 0), Is.EqualTo(Mood.Normal));
        }

        [Test]
        public void EveryCatIsGrumpyOnANearlyFullBelt()
        {
            var session = new GameSession(TestLevels.JamLevel(10), TestLevels.SmallLayout());
            session.TapCrate(0);
            TestLevels.TickUntil(session, () => session.PendingCount == 0);
            Assert.That(session.Capacity - session.Belt.Count, Is.EqualTo(1));
            var cats = Enumerable.Range(0, session.Belt.SlotCount).Select(s => session.Belt[s]).Where(c => c != null).ToList();
            Assert.That(cats.All(c => Moods.OnBelt(c, session, 0) == Mood.Grumpy), Is.True);
        }

        [Test]
        public void CatsAreGrumpyOnALossAndHappyOnAWin()
        {
            var jam = new GameSession(TestLevels.JamLevel(9), TestLevels.SmallLayout());
            jam.TapCrate(0);
            var cat = jam.Belt[0];
            TestLevels.TickUntil(jam, () => jam.Status != GameStatus.Playing);
            Assert.That(jam.Status, Is.EqualTo(GameStatus.Lost));
            Assert.That(Moods.OnBelt(cat, jam, 0), Is.EqualTo(Mood.Grumpy));

            var easy = new GameSession(LevelData.Parse(12, new[] { new[] { "R" } }, new[] { TestLevels.Fill("R") }), TestLevels.SmallLayout());
            easy.TapCrate(0);
            var last = easy.Belt[0];
            TestLevels.TickUntil(easy, () => easy.Status != GameStatus.Playing);
            Assert.That(easy.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(Moods.OnBelt(last, easy, Moods.SleepyAfterSeconds), Is.EqualTo(Mood.Happy));
            Assert.That(Moods.InBasket, Is.EqualTo(Mood.Happy));
        }
    }
}
