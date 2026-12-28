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
        public void EachColorWearsItsOwn()
        {
            var (wardrobe, wallet) = (new Wardrobe(), new Wallet(2000));
            Assert.That(wardrobe.Buy(Accessory.Bow, wallet, Coat.Red), Is.True);
            Assert.That(wardrobe.WornOn(Coat.Red), Is.EqualTo(Accessory.Bow), "bought for the red balls, on them");
            Assert.That(wardrobe.WornOn(Coat.Blue), Is.EqualTo(Accessory.None));
            Assert.That(wardrobe.Worn, Is.Null, "the colors differ");
            Assert.That(wardrobe.Wear(Accessory.Glasses, Coat.Blue), Is.False, "not bought");
            Assert.That(wardrobe.Buy(Accessory.Glasses, wallet), Is.True);
            Assert.That(wardrobe.Worn, Is.EqualTo(Accessory.Glasses), "bought for all, on all");
            Assert.That(wardrobe.Wear(Accessory.Bow, Coat.Yellow), Is.True);
            Assert.That(wardrobe.Wear(Accessory.None, Coat.Green), Is.True);
            Assert.That(Collection.AllCoats.Select(wardrobe.WornOn), Is.EqualTo(new[]
                { Accessory.Glasses, Accessory.Glasses, Accessory.None, Accessory.Bow, Accessory.Glasses, Accessory.Glasses, Accessory.Glasses, Accessory.Glasses, Accessory.Glasses }));
            wardrobe.Give(Accessory.Scarf);
            Assert.That(wardrobe.Worn, Is.EqualTo(Accessory.Scarf), "a prize goes on every cat");
        }

        [Test]
        public void EachColorsAccessoryIsSaved()
        {
            var wardrobe = new Wardrobe(new[] { Accessory.Bow, Accessory.Crown }, Accessory.Bow);
            wardrobe.Wear(Accessory.Crown, Coat.Purple);
            var back = SaveJson.Read(SaveJson.Write(new SaveData { Wardrobe = wardrobe })).Wardrobe;
            Assert.That(back.WornOn(Coat.Purple), Is.EqualTo(Accessory.Crown));
            Assert.That(back.WornOn(Coat.Red), Is.EqualTo(Accessory.Bow));
            var odd = SaveJson.Read("{\"version\": 1, \"accessories\": [\"bow\"], \"accessory_on\": {\"red\": \"bow\", \"blue\": \"crown\", \"green\": 4}}").Wardrobe;
            Assert.That(Collection.AllCoats.Select(odd.WornOn), Is.EqualTo(new[]
                { Accessory.Bow, Accessory.None, Accessory.None, Accessory.None, Accessory.None, Accessory.None, Accessory.None, Accessory.None, Accessory.None }), "one not owned, odd or missing wears nothing");
            var older = SaveJson.Read("{\"version\": 1, \"accessories\": [\"bow\"], \"accessory\": \"bow\"}").Wardrobe;
            Assert.That(older.Worn, Is.EqualTo(Accessory.Bow), "a save from before colors had their own: on all");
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
                foreach (var coat in Collection.AllCoats)
                {
                    StringAssert.Contains(Texts.Balls(coat), Texts.AccessoryOn(Accessory.None, coat));
                    StringAssert.EndsWith(Texts.AccessoryName(Accessory.Crown), Texts.AccessoryOn(Accessory.Crown, coat));
                }
                Assert.That(Texts.AccessoryOn(Accessory.Bow, null), Is.EqualTo(Texts.AccessoryOn(Accessory.Bow)));
                Assert.That(Texts.AllColors, Is.Not.Empty);
                StringAssert.Contains("120", Texts.AccessoryShort(120));
                StringAssert.Contains(Texts.Number(1500), Texts.AccessoryShort(1500));
            }
        }

        // The pixel at a face point, x and y in [-1, 1] with y up.
        private static int Index(double x, double y) => (int)((1 - y) / 2 * Size) * Size + (int)((x + 1) / 2 * Size);
    }
}
