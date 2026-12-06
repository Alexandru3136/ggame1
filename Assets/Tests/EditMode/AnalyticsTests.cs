using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class AnalyticsTests
    {
        [Test]
        public void LevelEventsCarryTheirParameters()
        {
            var session = new GameSession(TestLevels.Level12(), BeltLayout.Default);
            session.TapCrate(0);
            for (var i = 0; i < 7; i++) session.Tick();

            var start = Analytics.LevelStart(30, LevelTier.SuperHard);
            Assert.That(start.Name, Is.EqualTo("level_start"));
            Assert.That(start.Parameters["level"], Is.EqualTo("30"));
            Assert.That(start.Parameters["tier"], Is.EqualTo("superhard"));

            var lose = Analytics.LevelLose(12, LevelTier.Normal, session, 1);
            Assert.That(lose.Parameters["ticks"], Is.EqualTo("7"));
            Assert.That(lose.Parameters["continues"], Is.EqualTo("1"));
            Assert.That(lose.Parameters["baskets_left"], Is.EqualTo("45"), "15 crates fill 45 baskets; none is full after 7 ticks");
        }

        [Test]
        public void CapsuleEventNamesTheBreed()
        {
            var collection = new Collection();
            var result = Capsule.Open(collection, new Rng(3));
            var e = Analytics.CapsuleOpened(result);
            Assert.That(e.ToString(), Is.EqualTo($"capsule_opened breed={result.Breed.Id} rarity={result.Breed.Rarity.ToString().ToLowerInvariant()} new={(result.IsNew ? "true" : "false")}"));
        }

        [Test]
        public void MemoryAnalyticsKeepsOrder()
        {
            var log = new MemoryAnalytics();
            log.Log(Analytics.LevelStart(1, LevelTier.Normal));
            log.Log(Analytics.BoosterUsed(1, "magnet"));
            Assert.That(log.Events.Select(e => e.Name), Is.EqualTo(new[] { "level_start", "booster_used" }));
        }
    }
}
