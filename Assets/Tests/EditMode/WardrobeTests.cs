using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class WardrobeTests
    {
        private const int Size = 64;

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void ANewPlayerWearsNothing()
        {
            var wardrobe = new Wardrobe();
            Assert.That(wardrobe.Worn, Is.EqualTo(Accessory.None));
            Assert.That(wardrobe.Owned, Is.Empty);
            Assert.That(wardrobe.Owns(Accessory.None), Is.True, "nothing is always there to wear");
        }

        [Test]
        public void BuyingSpendsItsPriceAndPutsItOn()
        {
            var (wardrobe, wallet) = (new Wardrobe(), new Wallet(1000));
            Assert.That(wardrobe.Buy(Accessory.Bow, wallet), Is.True);
            Assert.That(wallet.Coins, Is.EqualTo(1000 - Wardrobe.Price(Accessory.Bow)));
            Assert.That(wardrobe.Worn, Is.EqualTo(Accessory.Bow));
            Assert.That(wardrobe.Buy(Accessory.Bow, wallet), Is.False, "once");
            Assert.That(wardrobe.Buy(Accessory.Crown, wallet), Is.False, "coins short");
            Assert.That(wallet.Coins, Is.EqualTo(1000 - Wardrobe.Price(Accessory.Bow)), "nothing more spent");
            Assert.That(wardrobe.Owns(Accessory.Crown), Is.False);
            Assert.That(wardrobe.Buy(Accessory.None, wallet), Is.False, "nothing is not for sale");
        }

        [Test]
        public void OnlyBoughtAccessoriesCanBeWorn()
        {
            var wardrobe = new Wardrobe(new[] { Accessory.Glasses }, Accessory.None);
            Assert.That(wardrobe.Wear(Accessory.Crown), Is.False);
            Assert.That(wardrobe.Wear(Accessory.Glasses), Is.True);
            Assert.That(wardrobe.Worn, Is.EqualTo(Accessory.Glasses));
            Assert.That(wardrobe.Wear(Accessory.None), Is.True, "taken off");
            Assert.That(wardrobe.Worn, Is.EqualTo(Accessory.None));
            Assert.That(new Wardrobe(new[] { Accessory.Bow }, Accessory.Crown).Worn, Is.EqualTo(Accessory.None), "a crown not bought comes off");
        }

        [Test]
        public void PricesGrowAndSinkOverElevenThousandCoins()
        {
            var prices = Wardrobe.ForSale.Select(Wardrobe.Price).ToList();
            Assert.That(prices, Is.Ordered.Ascending);
            Assert.That(prices.All(p => p > 0), Is.True);
            Assert.That(prices.Sum(), Is.GreaterThan(11000));
            Assert.That(Wardrobe.ForSale, Does.Not.Contain(Accessory.None));
        }

        [Test]
        public void KeysReadBackAndFitAnalytics()
        {
            foreach (var accessory in Wardrobe.ForSale.Concat(Wardrobe.Won).Append(Accessory.None))
            {
                Assert.That(Wardrobe.Parse(Wardrobe.Key(accessory)), Is.EqualTo(accessory));
                Assert.That(Wardrobe.Key(accessory).Length, Is.LessThanOrEqualTo(16));
            }
            Assert.That(Wardrobe.Parse("top_hat"), Is.Null);
            Assert.That(GaMapping.Map(Analytics.AccessoryBought(Accessory.PartyHat)).Id, Is.EqualTo("accessory:party_hat"));
        }

        [Test]
        public void TheWardrobeIsSaved()
        {
            var save = new SaveData { Wardrobe = new Wardrobe(new[] { Accessory.Crown, Accessory.Bow }, Accessory.Crown) };
            var back = SaveJson.Read(SaveJson.Write(save)).Wardrobe;
            Assert.That(back.Owned, Is.EqualTo(new[] { Accessory.Bow, Accessory.Crown }));
            Assert.That(back.Worn, Is.EqualTo(Accessory.Crown));
            var odd = SaveJson.Read("{\"version\": 1, \"accessories\": [\"bow\", \"top_hat\", 3], \"accessory\": \"top_hat\"}").Wardrobe;
            Assert.That(odd.Owned, Is.EqualTo(new[] { Accessory.Bow }), "unknown names are skipped");
            Assert.That(odd.Worn, Is.EqualTo(Accessory.None));
            Assert.That(SaveJson.Read("{\"version\": 1, \"level\": 5}").Wardrobe.Owned, Is.Empty, "an older save bought none");
        }

        [Test]
        public void EveryAccessoryShowsOnTheFaceAndNothingChangesNothing()
        {
            var breed = Breeds.All[0];
            var bare = FaceArt.Pixels(breed, Size, Mood.Happy);
            Assert.That(FaceArt.Pixels(breed, Size, Mood.Happy, Accessory.None), Is.EqualTo(bare));
            foreach (var accessory in Wardrobe.ForSale.Concat(Wardrobe.Won))
            {
                var worn = FaceArt.Pixels(breed, Size, Mood.Happy, accessory);
                var changed = Enumerable.Range(0, bare.Length).Count(i => worn[i] != bare[i]);
                Assert.That(changed, Is.GreaterThan(Size * Size / 50), accessory.ToString());
                Assert.That(worn[0], Is.Zero, accessory + ": the corners stay clear");
            }
        }

        [Test]
        public void TheGlassesLeaveTheEyesShowing()
        {
            var breed = Breeds.All[0];
            var eye = Index(.36, .12);
            Assert.That(FaceArt.Pixels(breed, Size, Mood.Normal, Accessory.Glasses)[eye], Is.EqualTo(FaceArt.Pixels(breed, Size)[eye]));
        }

        [Test]
        public void EveryLanguageNamesEachAccessory()
        {
            foreach (var language in Texts.All)
            {
                Texts.Language = language;
                var names = Wardrobe.ForSale.Concat(Wardrobe.Won).Append(Accessory.None).Select(Texts.AccessoryName).ToList();
                Assert.That(names.Distinct().Count(), Is.EqualTo(names.Count), language.ToString());
                StringAssert.Contains(Texts.AccessoryName(Accessory.Crown), Texts.AccessoryOn(Accessory.Crown));
                StringAssert.Contains("120", Texts.AccessoryShort(120));
            }
        }

        // The pixel at a face point, x and y in [-1, 1] with y up.
        private static int Index(double x, double y) => (int)((1 - y) / 2 * Size) * Size + (int)((x + 1) / 2 * Size);
    }
}
