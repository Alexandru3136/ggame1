using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class MetaTipsTests
    {
        // The boosters learned, and the missions' arrow already seen (it comes before the store's).
        private static readonly Tutorial[] Boosters = BoosterInventory.All.Select(Tutorials.Of).Append(Tutorial.Missions).ToArray();

        private static GameSession Start(int number) => new GameSession(LevelCatalog.Get(number).Data, BeltLayout.Default);

        private static Tutorial? Due(GameSession session, int number, Wallet wallet, Collection collection = null,
            BoosterInventory held = null, IEnumerable<Tutorial> seen = null) =>
            MetaTips.Due(session, number, wallet, collection ?? new Collection(), held ?? new BoosterInventory(),
                new HashSet<Tutorial>(seen ?? Enumerable.Empty<Tutorial>()));

        // A new breed in the collection, as a capsule gives.
        private static Collection WithANewBreed()
        {
            var collection = new Collection();
            collection.Add(Breeds.All.First(b => !collection.Owns(b.Id)).Id);
            return collection;
        }

        [Test]
        public void ANewPlayerOnLevelOneSeesNoArrow()
        {
            Assert.That(Due(Start(1), 1, new Wallet()), Is.Null);
        }

        [Test]
        public void TheRoadComesOnceAChapterPrizeWaits()
        {
            var seen = new HashSet<Tutorial>(Boosters);
            var session = Start(12);
            session.TapCrate(0); // Cats on the belt, so a booster could act.
            Assert.That(MetaTips.Due(session, 12, new Wallet(0), new Collection(), new BoosterInventory(), seen, chapterPrize: true), Is.EqualTo(Tutorial.Road));
            Assert.That(MetaTips.Due(session, 12, new Wallet(0), new Collection(), new BoosterInventory(), seen), Is.EqualTo(Tutorial.Store), "not without a prize: the short coins' store instead");
            seen.Add(Tutorial.Road);
            Assert.That(MetaTips.Due(session, 12, new Wallet(0), new Collection(), new BoosterInventory(), seen, chapterPrize: true), Is.EqualTo(Tutorial.Store), "once");
        }

        [Test]
        public void TheMissionsComeOnceTheyOpen()
        {
            Assert.That(Due(Start(Missions.FirstLevel), Missions.FirstLevel, new Wallet(0)), Is.EqualTo(Tutorial.Missions));
            Assert.That(Due(Start(Missions.FirstLevel), Missions.FirstLevel - 1, new Wallet(0)), Is.Null, "not before they open");
            Assert.That(Due(Start(Missions.FirstLevel), Missions.FirstLevel, new Wallet(0), seen: new[] { Tutorial.Missions }), Is.Null, "once");
        }

        [Test]
        public void TheCapsulesComeAfterAWinWhenTheYarnPaysForOne()
        {
            Assert.That(Due(Start(2), 2, new Wallet(0, Capsule.Cost)), Is.EqualTo(Tutorial.Capsules));
            Assert.That(Due(Start(2), 2, new Wallet(5000, Capsule.Cost - 1)), Is.Null, "coins do not count");
            Assert.That(Due(Start(2), 2, new Wallet(0, Capsule.Cost), seen: new[] { Tutorial.Capsules }), Is.Null, "once");
        }

        [Test]
        public void TheCollectionComesFirstOnceANewBreedJoinedIt()
        {
            Assert.That(Due(Start(2), 2, new Wallet(0, Capsule.Cost), WithANewBreed()), Is.EqualTo(Tutorial.Collection));
            Assert.That(Due(Start(2), 2, new Wallet(0), WithANewBreed(), seen: new[] { Tutorial.Collection }), Is.Null, "once");
        }

        [Test]
        public void TheStoreComesWhenABoosterThatWouldActCannotBePaid()
        {
            // A full belt: Add Slots would act, and nothing else is due with no coins.
            var session = Start(12);
            TestLevels.TickUntil(session, () =>
            {
                // A careless player: opens crates nobody wants.
                var wanted = Enumerable.Range(0, session.BasketColumnCount).Select(session.ActiveBasket).Where(b => b != null).Select(b => b.Coat).ToList();
                var open = Enumerable.Range(0, session.CrateColumnCount).Where(c => session.FrontCrate(c) != null).ToList();
                if (open.Count > 0) session.TapCrate(open.OrderBy(c => wanted.Contains(session.FrontCrate(c).Coat)).First());
                return session.Belt.Count >= session.Capacity - 2 && session.CanUse(Booster.AddSlots) || session.Status != GameStatus.Playing;
            }, 3000);
            Assert.That(session.CanUse(Booster.AddSlots), Is.True, "the belt filled while playing");
            var poor = new Wallet(0);

            Assert.That(Due(session, 12, poor, seen: Boosters), Is.EqualTo(Tutorial.Store));
            Assert.That(Due(session, 12, poor, seen: new[] { Tutorial.Missions }), Is.Null, "a booster's first use is free");
            Assert.That(Due(session, 12, new Wallet(Economy.MagnetCost), seen: Boosters), Is.Null, "coins for any booster");
            var stocked = new BoosterInventory(BoosterInventory.All.ToDictionary(b => b, b => 1));
            Assert.That(Due(session, 12, poor, held: stocked, seen: Boosters), Is.Null, "held boosters pay");
            Assert.That(Due(session, 12, poor, seen: Boosters.Append(Tutorial.Store)), Is.Null, "once");
        }

        [Test]
        public void NoArrowOnceTheLevelIsOver()
        {
            var session = Start(2);
            TestLevels.TickUntil(session, () =>
            {
                // A careless player: opens crates nobody wants.
                var wanted = Enumerable.Range(0, session.BasketColumnCount).Select(session.ActiveBasket).Where(b => b != null).Select(b => b.Coat).ToList();
                var open = Enumerable.Range(0, session.CrateColumnCount).Where(c => session.FrontCrate(c) != null).ToList();
                if (open.Count > 0) session.TapCrate(open.OrderBy(c => wanted.Contains(session.FrontCrate(c).Coat)).First());
                return session.Status != GameStatus.Playing;
            }, 20000);
            Assert.That(session.Status, Is.Not.EqualTo(GameStatus.Playing));
            Assert.That(Due(session, 2, new Wallet(0, Capsule.Cost), WithANewBreed()), Is.Null);
        }
    }
}
