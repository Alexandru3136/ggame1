using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class GaMappingTests
    {
        // GameAnalytics' validator allows these characters; its messages disagree on the length
        // (16, 32 or 64 per part), so ids are held to the strictest, 16.
        private static readonly Regex Part = new Regex(@"^[A-Za-z0-9\s\-_\.\(\)\!\?]{1,16}$");

        [Test]
        public void LevelEventsBecomeProgressionEvents()
        {
            var session = PlayedSession();
            var start = GaMapping.Map(Analytics.LevelStart(12, LevelTier.Hard));
            var win = GaMapping.Map(Analytics.LevelWin(12, LevelTier.Hard, session, 1));
            var lose = GaMapping.Map(Analytics.LevelLose(12, LevelTier.Hard, session, 0));

            Assert.That(new[] { start, win, lose }.Select(c => (c.Kind, c.Progression, c.Id)), Is.EqualTo(new[]
            {
                (GaCallKind.Progression, GaProgression.Start, "level_0012"),
                (GaCallKind.Progression, GaProgression.Complete, "level_0012"),
                (GaCallKind.Progression, GaProgression.Fail, "level_0012"),
            }));
            Assert.That(start.Fields, Is.EqualTo(new Dictionary<string, object> { ["tier"] = "hard" }));
            Assert.That(win.Fields["ticks"], Is.EqualTo(session.TickCount), "numbers stay numbers");
            Assert.That(win.Fields["continues"], Is.EqualTo(1));
            Assert.That(lose.Fields.Keys, Is.EquivalentTo(new[] { "tier", "ticks", "continues", "baskets_left", "reason" }));
        }

        [Test]
        public void OtherEventsBecomeDesignEventsSplitByTheirKind()
        {
            var booster = GaMapping.Map(Analytics.BoosterUsed(7, "magnet"));
            Assert.That((booster.Kind, booster.Id), Is.EqualTo((GaCallKind.Design, "booster:magnet")));
            Assert.That(booster.Fields, Is.EqualTo(new Dictionary<string, object> { ["level"] = 7 }));

            Assert.That(GaMapping.Map(Analytics.AdShown(Ads.Name(AdPlacement.FreeCapsule))).Id, Is.EqualTo("ad:free_capsule"));

            var result = Capsule.Open(new Collection(), new Rng(3));
            var capsule = GaMapping.Map(Analytics.CapsuleOpened(result));
            Assert.That(capsule.Id, Is.EqualTo("capsule:" + result.Breed.Rarity.ToString().ToLowerInvariant()));
            Assert.That(capsule.Fields["breed"], Is.EqualTo(result.Breed.Id));

            var unknown = GaMapping.Map(new AnalyticsEvent("future_event", new Dictionary<string, string>()));
            Assert.That((unknown.Kind, unknown.Id), Is.EqualTo((GaCallKind.Design, "future_event")));
        }

        [Test]
        public void EveryEventTheGameLogsIsValidForGameAnalytics()
        {
            foreach (var call in EveryEvent().Select(GaMapping.Map))
            {
                var parts = call.Id.Split(':');
                Assert.That(parts.Length, Is.InRange(1, call.Kind == GaCallKind.Progression ? 1 : 5), call.Id);
                Assert.That(parts.All(Part.IsMatch), Is.True, call.Id);
                Assert.That(call.Fields.Values.All(v => v is int || v is string), Is.True, call.Id);
            }
        }

        [Test]
        public void AdRevenueBecomesADesignEventWithTheDollarsAsItsValue()
        {
            var call = GaMapping.Map(Analytics.AdRevenue(new AdRevenue(AdFormat.Rewarded, "AppLovin", 0.0215, "exact")));
            Assert.That(call.Kind, Is.EqualTo(GaCallKind.Design));
            Assert.That(call.Id, Is.EqualTo("ad_revenue:rewarded"));
            Assert.That(call.Value, Is.EqualTo(0.0215f));
            Assert.That(call.Fields, Is.EquivalentTo(new Dictionary<string, object> { ["network"] = "AppLovin", ["precision"] = "exact" }));
            Assert.That(GaMapping.Map(Analytics.AdShown("continue")).Value, Is.Null, "other events have no value");
        }

        [Test]
        public void ASaleBecomesABusinessEventInCentsOfItsCurrency()
        {
            var call = GaMapping.Map(Analytics.Sold(new Sale(Product.CoinsMedium, 24.99m, "ron")));
            Assert.That((call.Kind, call.Id, call.Currency, call.Value), Is.EqualTo((GaCallKind.Business, "coins_medium", "RON", 2499f)));
            Assert.That(call.Fields, Is.Empty);
            Assert.That(GaMapping.Map(Analytics.AdShown("continue")).Currency, Is.Null, "other events have no currency");
        }

        [Test]
        public void ASaleWithoutAPriceIsCountedAsADesignEvent()
        {
            foreach (var sale in new[] { new Sale(Product.NoAds, 0, "EUR"), new Sale(Product.NoAds, 4.99m, ""), new Sale(Product.NoAds, 4.99m, null) })
            {
                var call = GaMapping.Map(Analytics.Sold(sale));
                Assert.That((call.Kind, call.Id), Is.EqualTo((GaCallKind.Design, "sale:no_ads")));
            }
        }

        [Test]
        public void SalesRoundToWholeCents()
        {
            Assert.That(new Sale(Product.CoinsSmall, 0.99m, "USD").Cents, Is.EqualTo(99));
            Assert.That(new Sale(Product.CoinsSmall, 4.995m, "USD").Cents, Is.EqualTo(500));
            Assert.That(new Sale(Product.CoinsSmall, 129m, "JPY").Cents, Is.EqualTo(12900));
        }

        [Test]
        public void ATutorialBecomesADesignEventByItsSaveName()
        {
            var call = GaMapping.Map(Analytics.TutorialDone(Tutorial.SleepyCrate, 13));
            Assert.That(call.Kind, Is.EqualTo(GaCallKind.Design));
            Assert.That(call.Id, Is.EqualTo("tutorial:sleepy_crate"));
            Assert.That(call.Fields, Is.EquivalentTo(new Dictionary<string, object> { ["level"] = 13 }));
            Assert.That(GaMapping.Map(Analytics.TutorialDone(Tutorial.AddSlots, 4)).Id, Is.EqualTo("tutorial:add_slots"));
            Assert.That(GaMapping.Map(Analytics.TutorialDone(Tutorial.Store, 9)).Id, Is.EqualTo("tutorial:store"));
            Assert.That(Tutorials.All.Select(Tutorials.Name).Distinct().Count(), Is.EqualTo(Tutorials.All.Count), "every lesson keeps its own name");
        }

        [Test]
        public void LevelNamesSortInOrder()
        {
            var names = new[] { 1, 9, 10, 100, 1000 }.Select(GaMapping.LevelName).ToList();
            Assert.That(names, Is.Ordered.Using((IComparer<string>)System.StringComparer.Ordinal));
            Assert.That(names[0], Is.EqualTo("level_0001"));
        }

        // The events the game produces, from real sessions, every booster, placement and rarity.
        private static IEnumerable<AnalyticsEvent> EveryEvent()
        {
            var session = PlayedSession();
            foreach (var tier in new[] { LevelTier.Relief, LevelTier.Normal, LevelTier.Hard, LevelTier.SuperHard })
            {
                yield return Analytics.LevelStart(9999, tier);
                yield return Analytics.LevelWin(9999, tier, session, 3);
                yield return Analytics.LevelLose(9999, tier, session, 3);
            }
            foreach (var booster in new[] { Booster.AddSlots, Booster.Magnet, Booster.Shuffle }.Select(Economy.Name).Append(Economy.ContinueName(false)).Append(Economy.ContinueName(true)))
                yield return Analytics.BoosterUsed(1, booster);
            foreach (var placement in (AdPlacement[])Enum.GetValues(typeof(AdPlacement)))
                yield return Analytics.AdShown(Ads.Name(placement));
            var rng = new Rng(5);
            var collection = new Collection();
            for (var i = 0; i < 300; i++) yield return Analytics.CapsuleOpened(Capsule.Open(collection, rng));
            foreach (var format in (AdFormat[])Enum.GetValues(typeof(AdFormat)))
                yield return Analytics.AdRevenue(new AdRevenue(format, "Google AdMob", 0.000123, "publisher_defined"));
            foreach (var kind in (MissionKind[])Enum.GetValues(typeof(MissionKind)))
                yield return Analytics.MissionDone(new Mission(kind, 40, 50));
            foreach (var booster in BoosterInventory.All)
                yield return Analytics.MissionsChest(booster);
            for (var step = 0; step < PawWeek.Steps.Count; step++)
                yield return Analytics.PawPrize(step, PawWeek.MaxPaws);
            foreach (var fest in Festivals.All)
                for (var step = 0; step < Festivals.StepCount; step++)
                    yield return Analytics.FestPrize(fest, step, Festivals.MaxPoints);
            yield return Analytics.ChapterPrize(999, Chapters.Prize(999).Coins);
            foreach (var accessory in Wardrobe.ForSale)
                yield return Analytics.AccessoryBought(accessory);
            foreach (var breed in Breeds.All)
                yield return Analytics.BreedBought(breed);
            foreach (var result in new[] { "start", "win", "lose" })
                yield return Analytics.DailyLevel(result, 500);
            foreach (var rarity in CollectionSets.All)
                yield return Analytics.SetPrize(rarity);
            foreach (var lesson in Tutorials.All)
                yield return Analytics.TutorialDone(lesson, 13);
            foreach (var product in (Product[])Enum.GetValues(typeof(Product)))
            {
                yield return Analytics.Purchased(Store.Grant(product, new Wallet(), new Collection(), new BoosterInventory()));
                yield return Analytics.Sold(new Sale(product, 9.99m, "EUR"));
            }
        }

        private static GameSession PlayedSession()
        {
            var session = new GameSession(TestLevels.Level12(), BeltLayout.Default);
            session.TapCrate(0);
            for (var i = 0; i < 20; i++) session.Tick();
            return session;
        }
    }
}
