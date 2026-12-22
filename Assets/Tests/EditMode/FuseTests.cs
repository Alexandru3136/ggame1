using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class FuseTests
    {
        private const string Baskets = "R R R B B B|G G G R R R|Y Y Y G G G|B B B Y Y Y";
        private const string Crates = "R B!2|G|Y R|B G Y";

        private static GameSession Start(string crates = Crates) =>
            new GameSession(LevelText.Parse(20, crates, Baskets), BeltLayout.Default) { AutoSpawn = false };

        [TearDown]
        public void BackToRomanian() => Texts.Language = Language.Romanian;

        [Test]
        public void EachCrateOpenedElsewhereBurnsAStepAndTheLastOneLosesTheLevel()
        {
            var session = Start();
            Assert.That(session.FrontCrate(0).Fuse, Is.EqualTo(2));
            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Opened));
            Assert.That(session.FrontCrate(0).Fuse, Is.EqualTo(1));
            Assert.That(session.DrainEvents().Select(e => (e.Type, e.Column)), Does.Contain((GameEventType.FuseChanged, 0)));
            Assert.That(session.Status, Is.EqualTo(GameStatus.Playing));
            Assert.That(session.TapCrate(3), Is.EqualTo(TapResult.Opened));
            Assert.That((session.Status, session.FuseOut), Is.EqualTo((GameStatus.Lost, true)));
            Assert.That(session.DrainEvents().Last().Type, Is.EqualTo(GameEventType.Lost));
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.GameOver));
        }

        [Test]
        public void AContinueLightsTheFuseAgainWithoutSlots()
        {
            var session = Start();
            session.TapCrate(1);
            session.TapCrate(3);
            session.DrainEvents();
            var capacity = session.Capacity;
            Assert.That(session.Continue(), Is.True);
            Assert.That((session.Status, session.FuseOut), Is.EqualTo((GameStatus.Playing, false)));
            Assert.That(session.FrontCrate(0).Fuse, Is.EqualTo(GameSession.FuseRelight));
            Assert.That(session.Capacity, Is.EqualTo(capacity), "a fuse needs no slots");
            Assert.That(session.DrainEvents().Select(e => (e.Type, e.Column)), Is.EqualTo(new[] { (GameEventType.FuseChanged, 0) }));
        }

        [Test]
        public void OpeningTheCrateTakesItsFuseAwayAndAFuseBehindDoesNotBurn()
        {
            var session = Start();
            Assert.That(session.TapCrate(0), Is.EqualTo(TapResult.Opened));
            Assert.That(session.TapCrate(1), Is.EqualTo(TapResult.Opened));
            Assert.That(session.DrainEvents().Any(e => e.Type == GameEventType.FuseChanged), Is.False);
            Assert.That(session.Status, Is.EqualTo(GameStatus.Playing));

            var behind = Start("B!2 R|G|Y R|B G Y");
            behind.TapCrate(1);
            behind.TapCrate(3);
            Assert.That((behind.Status, behind.CrateColumn(0)[0].Fuse), Is.EqualTo((GameStatus.Playing, 2)), "it burns only at the front");
        }

        [Test]
        public void TheFuseIsWrittenWithABang()
        {
            Assert.That(LevelText.FormatCrates(LevelText.Parse(20, Crates, Baskets)), Is.EqualTo(Crates));
            Assert.That(CrateSpec.Parse("Y!5").Fuse, Is.EqualTo(5));
            foreach (var token in new[] { "R!", "R!0", "R!x", "R5!" }) Assert.That(() => CrateSpec.Parse(token), Throws.Exception, token);
            Assert.That(() => new LevelData(20, new[] { new[] { new CrateSpec(Coat.Red, frozen: true, fuse: 3) } },
                new[] { new[] { Coat.Red, Coat.Red, Coat.Red } }), Throws.ArgumentException, "a fuse on nothing else");
        }

        [Test]
        public void TheBotOpensAShortFuseFirstAndWins()
        {
            var level = LevelText.Parse(20, Crates, Baskets);
            for (ulong seed = 1; seed <= 5; seed++) Assert.That(LevelBot.Play(level, BeltLayout.Default, seed, 0).Won, Is.True);
        }

        [Test]
        public void GeneratedFusesBurnOnPlainFrontCratesFromTheirFirstLevel()
        {
            Assert.That(LevelPatterns.Of(LevelPatterns.FirstFuses, LevelTier.Normal), Is.EqualTo(LevelPattern.Fuses));
            for (var level = 21; level <= 400; level++)
            {
                var p = DifficultyCurve.For(level);
                var crates = LevelGenerator.Generate(p, Rng.Seed(level, 0)).Crates; // LevelData checks the placement.
                var fronts = crates.Where(col => col.Count > 0).Select(col => col[col.Count - 1]).ToList();
                Assert.That(crates.SelectMany(col => col.Take(col.Count - 1)).Any(s => s.Fuse > 0), Is.False, $"level {level}");
                Assert.That(fronts.Count(s => s.Fuse > 0), Is.EqualTo(p.Pattern == LevelPattern.Fuses ? DifficultyCurve.PatternFuses : 0), $"level {level}");
                Assert.That(fronts.Where(s => s.Fuse > 0).Select(s => s.Fuse), Is.All.EqualTo(DifficultyCurve.FuseLength));
                if (level < LevelPatterns.FirstFuses) Assert.That(p.Pattern, Is.Not.EqualTo(LevelPattern.Fuses), $"level {level}");
            }
        }

        [Test]
        public void TheLostLevelSaysTheFuseBurnedDown()
        {
            var session = Start();
            session.TapCrate(1);
            session.TapCrate(3);
            Assert.That(Analytics.LevelLose(92, LevelTier.Normal, session, 0).Parameters["reason"], Is.EqualTo("fuse"));
            Assert.That(Analytics.LevelLose(92, LevelTier.Normal, Start(), 0).Parameters["reason"], Is.EqualTo("belt"));
            foreach (var language in Texts.All)
            {
                Texts.Language = language;
                Assert.That(new[] { Texts.FuseOut, Texts.FuseOutWhy, Texts.TutorialTitle(Tutorial.FuseCrate), Texts.TutorialBody(Tutorial.FuseCrate) }, Is.All.Not.Empty, language.ToString());
                StringAssert.Contains("450", Texts.RelightForCoins(450), language.ToString());
            }
        }
    }
}
