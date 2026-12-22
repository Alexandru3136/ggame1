using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class MissionGoalsTests
    {
        private static readonly DateTime Today = new DateTime(2026, 12, 18, 10, 0, 0);
        private const string Baskets = "R R R B B B|G G G R R R|Y Y Y G G G|B B B Y Y Y";

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        private static IEnumerable<Mission> Days(MissionGates gates) =>
            Enumerable.Range(0, 90).SelectMany(d => Missions.Of(AdRules.Day(Today.AddDays(d)), gates));

        [Test]
        public void GatedMissionsComeOnlyToPlayersWhoCanDoThem()
        {
            var kinds = Days(MissionGates.None).Select(m => m.Kind).Distinct().ToList();
            Assert.That(kinds, Does.Not.Contain(MissionKind.DressedCats).And.Not.Contain(MissionKind.SpecialCrates));
            Assert.That(kinds, Does.Contain(MissionKind.FillColor).And.Contain(MissionKind.WinUnaided));
            Assert.That(Days(MissionGates.Special).Select(m => m.Kind), Does.Contain(MissionKind.SpecialCrates).And.Not.Contain(MissionKind.DressedCats));
            Assert.That(Days(MissionGates.Dressed).Select(m => m.Kind), Does.Contain(MissionKind.DressedCats).And.Not.Contain(MissionKind.SpecialCrates));

            var plain = new Wardrobe();
            Assert.That(Missions.Gates(Missions.SpecialFrom - 1, plain), Is.EqualTo(MissionGates.None));
            Assert.That(Missions.Gates(Missions.SpecialFrom, plain), Is.EqualTo(MissionGates.Special));
            var dressed = new Wardrobe(new[] { Accessory.Bow }, new Dictionary<Coat, Accessory> { [Coat.Blue] = Accessory.Bow });
            Assert.That(Missions.Gates(10, dressed), Is.EqualTo(MissionGates.Dressed));
            Assert.That(Missions.Gates(10, new Wardrobe(new[] { Accessory.Bow }, Accessory.None)), Is.EqualTo(MissionGates.None), "owned but not worn");
        }

        [Test]
        public void TheDayKeepsItsGatesThroughASaveAndANewDayTakesNewOnes()
        {
            var log = new MissionLog();
            log.Roll(Today, MissionGates.Dressed);
            var missions = log.Today.Select(m => (m.Kind, m.Target, m.Color)).ToList();
            log.Roll(Today.AddHours(2), MissionGates.None);
            Assert.That(log.Gates, Is.EqualTo(MissionGates.Dressed), "the same day keeps its missions");
            var read = MissionLog.Read(MiniJson.Parse(MiniJson.Write(log.Write())));
            Assert.That(read.Gates, Is.EqualTo(MissionGates.Dressed));
            Assert.That(read.Today.Select(m => (m.Kind, m.Target, m.Color)), Is.EqualTo(missions));
            log.Roll(Today.AddDays(1), MissionGates.Special);
            Assert.That(log.Gates, Is.EqualTo(MissionGates.Special));
            Assert.That(MissionLog.Read(MiniJson.Parse("{\"day\":\"2026-12-18\"}")).Gates, Is.EqualTo(MissionGates.None), "an older save");
        }

        [Test]
        public void AColorMissionCountsOnlyItsColorAndTheColorChangesWithTheDay()
        {
            Assert.That(Days(MissionGates.None).Select(m => m.Color).Distinct().Count(), Is.EqualTo(Collection.AllCoats.Count));
            for (var d = 0; ; d++)
            {
                var log = new MissionLog();
                log.Roll(Today.AddDays(d));
                var i = log.Today.ToList().FindIndex(m => m.Kind == MissionKind.FillColor);
                if (i < 0) continue;
                var color = log.Today[i].Color;
                log.Count(MissionKind.FillColor, 1, color == Coat.Red ? Coat.Blue : Coat.Red);
                log.Count(MissionKind.FillColor);
                Assert.That(log.Progress(i), Is.Zero, "another color or none");
                log.Count(MissionKind.FillColor, 1, color);
                Assert.That(log.Progress(i), Is.EqualTo(1));
                return;
            }
        }

        [Test]
        public void TheGameTellsABasketsColorAndASpecialCrate()
        {
            var session = new GameSession(LevelText.Parse(20, "R B~|G|Y3 R|B* G Y#", Baskets), BeltLayout.Default) { AutoSpawn = false };
            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Opened));
            Assert.That(session.DrainEvents().Where(e => e.Type == GameEventType.CrateOpened).Select(e => (e.Column, e.Special)),
                Is.EqualTo(new[] { (1, true), (0, true) }), "a tied pair is special");
            Assert.That(session.TapCrate(3), Is.EqualTo(TapResult.Cracked));
            Assert.That(new Crate(new CrateSpec(Coat.Red, sleepy: true)).Special && new Crate(new CrateSpec(Coat.Red, locked: 2)).Special
                && new Crate(new CrateSpec(Coat.Red, fuse: 4)).Special, Is.True);
            Assert.That(new Crate(new CrateSpec(Coat.Red, hidden: true)).Special || new Crate(new CrateSpec(Coat.Red)).Special, Is.False);

            var won = new GameSession(LevelText.Parse(20, "R B|G|Y R|B G Y", Baskets), BeltLayout.Default);
            var colors = new List<Coat?>();
            for (var t = 0; t < 20000 && won.Status == GameStatus.Playing; t++)
            {
                for (var c = 0; c < won.CrateColumnCount && won.PendingCount == 0; c++) won.TapCrate(c);
                won.Tick();
                colors.AddRange(won.DrainEvents().Where(e => e.Type == GameEventType.BasketCleared).Select(e => e.Color));
            }
            Assert.That(colors.Count(c => c == Coat.Red), Is.EqualTo(6), "two red crates fill six red baskets");
            Assert.That(colors, Has.None.Null);
        }

        [Test]
        public void TheNewMissionsReadWellInEveryLanguage()
        {
            Assert.That(Texts.Mission(new Mission(MissionKind.FillColor, 6, 75, Coat.Red)), Is.EqualTo("Umple 6 coșuri roșii"));
            Assert.That(Texts.Mission(MissionKind.DressedCats, 20), Is.EqualTo("Pune 20 de pisici cu accesorii în coșuri"));
            Assert.That(Texts.Mission(MissionKind.SpecialCrates, 3), Is.EqualTo("Deschide 3 cutii speciale"));
            Assert.That(Texts.Mission(MissionKind.WinUnaided, 1), Is.EqualTo("Câștigă un nivel fără boostere sau Continuă"));
            Texts.Language = Language.German;
            Assert.That(Texts.Mission(new Mission(MissionKind.FillColor, 9, 75, Coat.Green)), Is.EqualTo("Fülle 9 grüne Körbe"));
            foreach (var language in Texts.All)
            {
                Texts.Language = language;
                foreach (var kind in new[] { MissionKind.FillColor, MissionKind.DressedCats, MissionKind.SpecialCrates, MissionKind.WinUnaided })
                foreach (var color in Collection.AllCoats)
                    StringAssert.Contains("2", Texts.Mission(new Mission(kind, 2, 75, color)), $"{language} {kind}");
            }
            Assert.That(Missions.Name(MissionKind.FillColor), Is.EqualTo("fill_color"));
        }
    }
}
