using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class CollectionTests
    {
        [Test]
        public void RosterMatchesTheGdd()
        {
            Assert.That(Breeds.All.Count, Is.EqualTo(24));
            Assert.That(Breeds.All.Select(b => b.Id).Distinct().Count(), Is.EqualTo(24));
            var perRarity = new[] { 7, 7, 7, 3 };
            for (var r = Rarity.Common; r <= Rarity.Legendary; r++)
                Assert.That(Breeds.OfRarity(r).Count(), Is.EqualTo(perRarity[(int)r]), r.ToString());
            Assert.That(Enumerable.Range(0, 4).Sum(r => Breeds.OddsPercent((Rarity)r)), Is.EqualTo(100));
        }

        [Test]
        public void NewPlayerHasOneCommonOnEachColor()
        {
            var collection = new Collection();
            Assert.That(collection.Owned.Count, Is.EqualTo(5));
            var faces = Collection.AllCoats.Select(collection.EquippedOn).ToList();
            Assert.That(faces.Distinct().Count(), Is.EqualTo(5));
            Assert.That(faces.All(id => Breeds.Get(id).Rarity == Rarity.Common), Is.True);
        }

        [Test]
        public void AnyOwnedBreedGoesOnAnyColor()
        {
            var collection = new Collection();
            collection.Add("galaxy");
            foreach (var coat in Collection.AllCoats)
                Assert.That(collection.Equip(coat, "galaxy"), Is.True, coat.ToString());
            Assert.That(Collection.AllCoats.All(c => collection.EquippedOn(c) == "galaxy"), Is.True);
        }

        [Test]
        public void CannotEquipABreedNotOwned()
        {
            var collection = new Collection();
            var before = collection.EquippedOn(Coat.Red);
            Assert.That(collection.Equip(Coat.Red, "maneki"), Is.False);
            Assert.That(collection.EquippedOn(Coat.Red), Is.EqualTo(before));
        }

        [Test]
        public void RestoringDropsUnknownAndUnownedBreeds()
        {
            var equipped = new Dictionary<Coat, string> { [Coat.Red] = "siamese", [Coat.Blue] = "maneki", [Coat.Green] = "nope" };
            var collection = new Collection(new[] { "siamese", "black", "nope" }, equipped);
            Assert.That(collection.Owned, Is.EquivalentTo(new[] { "siamese", "black" }));
            Assert.That(collection.EquippedOn(Coat.Red), Is.EqualTo("siamese"));
            Assert.That(collection.EquippedOn(Coat.Blue), Is.EqualTo("black"), "falls back to the first owned breed in roster order");
            Assert.That(collection.EquippedOn(Coat.Purple), Is.EqualTo("black"));
        }

        [Test]
        public void CapsuleOddsAndDuplicatesFollowTheRules()
        {
            var collection = new Collection();
            var rng = new Rng(42);
            var counts = new int[4];
            const int opens = 20000;
            for (var i = 0; i < opens; i++)
            {
                var result = Capsule.Open(collection, rng);
                counts[(int)result.Breed.Rarity]++;
                if (!result.IsNew) Assert.That(result.Coins, Is.EqualTo(Breeds.DuplicateCoins(result.Breed.Rarity)));
                else Assert.That(result.Coins, Is.Zero);
            }
            for (var r = 0; r < 4; r++)
                Assert.That(counts[r] * 100.0 / opens, Is.EqualTo(Breeds.OddsPercent((Rarity)r)).Within(1.0), ((Rarity)r).ToString());
            Assert.That(collection.Owned.Count, Is.EqualTo(Breeds.All.Count), "20000 capsules find every breed");
        }

        [Test]
        public void FirstCapsuleOfAFreshPlayerIsNewUnlessCommon()
        {
            var result = Capsule.Open(new Collection(), new Rng(7));
            Assert.That(result.IsNew, Is.EqualTo(result.Breed.Rarity != Rarity.Common));
        }
    }
}
