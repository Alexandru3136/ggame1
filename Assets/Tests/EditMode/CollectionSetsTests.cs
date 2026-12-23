using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class CollectionSetsTests
    {
        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void AFullRarityPaysOnce()
        {
            var (collection, wardrobe, wallet) = (new Collection(), new Wardrobe(), new Wallet(0));
            Assert.That(CollectionSets.Progress(collection, Rarity.Common), Is.EqualTo((5, 7)));
            Assert.That(CollectionSets.Claim(collection, wardrobe, wallet, Rarity.Common), Is.False, "two are missing");
            Assert.That((wallet.Coins, wardrobe.Owned.Count), Is.EqualTo((0, 0)));
            collection.Add("silver");
            Assert.That(CollectionSets.AnyReady(collection, wardrobe), Is.False);
            collection.Add("cream");
            Assert.That(CollectionSets.AnyReady(collection, wardrobe), Is.True);
            Assert.That(CollectionSets.Claim(collection, wardrobe, wallet, Rarity.Common), Is.True);
            Assert.That(wallet.Coins, Is.EqualTo(CollectionSets.Coins(Rarity.Common)));
            Assert.That(wardrobe.Worn, Is.EqualTo(Accessory.Bell), "on every cat, as a festival's");
            Assert.That(CollectionSets.Claim(collection, wardrobe, wallet, Rarity.Common), Is.False, "once");
            Assert.That(CollectionSets.AnyReady(collection, wardrobe), Is.False);
        }

        [Test]
        public void ATakenPrizeStaysTakenAfterASave()
        {
            var (collection, wardrobe, wallet) = (new Collection(), new Wardrobe(), new Wallet(0));
            foreach (var breed in Breeds.All) collection.Add(breed.Id);
            Assert.That(CollectionSets.All.All(r => CollectionSets.Ready(collection, wardrobe, r)), Is.True, "an old full collection pays too");
            Assert.That(CollectionSets.Claim(collection, wardrobe, wallet, Rarity.Legendary), Is.True);
            wardrobe.Wear(Accessory.None);
            var save = SaveData.Capture(9, wallet, collection, true, true);
            save.Wardrobe = wardrobe;
            var back = SaveJson.Read(SaveJson.Write(save));
            Assert.That(CollectionSets.Taken(back.Wardrobe, Rarity.Legendary), Is.True, "taken off, still won");
            Assert.That(CollectionSets.Ready(back.ToCollection(), back.Wardrobe, Rarity.Rare), Is.True);
        }

        [Test]
        public void EachSetGivesItsOwnAccessoryAndLessThanItsCatsCost()
        {
            Assert.That(CollectionSets.Gifts, Is.Unique);
            Assert.That(CollectionSets.All.Select(CollectionSets.Coins), Is.Ordered.Ascending);
            foreach (var rarity in CollectionSets.All)
            {
                Assert.That(CollectionSets.Of(CollectionSets.Gift(rarity)), Is.EqualTo(rarity));
                Assert.That(Festivals.Of(CollectionSets.Gift(rarity)), Is.Null);
                Assert.That(CollectionSets.Coins(rarity), Is.LessThan(Breeds.Price(rarity)), "the last cat bought still costs coins");
            }
            Assert.That(CollectionSets.Of(Accessory.Crown), Is.Null);
            Assert.That(GaMapping.Map(Analytics.SetPrize(Rarity.Epic)).Id, Is.EqualTo("set:epic"));
        }

        [Test]
        public void EveryLanguageTellsThePrizeAndHowToWinIt()
        {
            foreach (var language in Texts.All)
            {
                Texts.Language = language;
                Assert.That(CollectionSets.All.Select(Texts.SetHow), Is.Unique, language.ToString());
                Assert.That(Texts.SetPrizeTag, Is.Not.Empty);
                foreach (var rarity in CollectionSets.All)
                    StringAssert.EndsWith(Texts.AccessoryName(CollectionSets.Gift(rarity)), Texts.SetPrize(rarity));
            }
        }
    }
}
