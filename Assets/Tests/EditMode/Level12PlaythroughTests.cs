using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary>Plays the mockup's level 12 end to end with a simple player strategy.</summary>
    public class Level12PlaythroughTests
    {
        [Test]
        public void GreedyPlayerWinsLevel12()
        {
            var session = new GameSession(TestLevels.Level12(), BeltLayout.Default);

            for (var tick = 0; tick < 3000 && session.Status == GameStatus.Playing; tick++)
            {
                if (session.PendingCount == 0 && session.Belt.Count + Crate.CatCount <= session.Capacity)
                    TapBestCrate(session);
                session.Tick();
            }

            Assert.That(session.Status, Is.EqualTo(GameStatus.Won));
        }

        // Prefers a crate whose coat matches an active basket; otherwise any tappable crate.
        private static void TapBestCrate(GameSession session)
        {
            var activeCoats = Enumerable.Range(0, session.BasketColumnCount)
                .Select(session.ActiveBasket).Where(b => b != null).Select(b => b.Coat).ToList();
            var candidates = Enumerable.Range(0, session.CrateColumnCount)
                .Where(c => session.FrontCrate(c) != null && !session.FrontCrate(c).Sleepy)
                .OrderByDescending(c => activeCoats.Contains(session.FrontCrate(c).Coat))
                .ToList();
            if (candidates.Count > 0) session.TapCrate(candidates[0]);
        }
    }
}
