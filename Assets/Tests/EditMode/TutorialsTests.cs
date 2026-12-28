using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TutorialsTests
    {
        private static GameSession Start(int number) => new GameSession(TestLevels.Catalog(number), BeltLayout.Default);

        [OneTimeSetUp]
        public void BuildAll() => Enumerable.Range(1, 480).AsParallel().ForAll(n => Start(n));

        [Test]
        public void FirstTapPointsAtACrateWhoseCatsDropRightAway()
        {
            var session = Start(1);
            var hint = Tutorials.Due(session, 1, new HashSet<Tutorial>()).Value;
            var crate = session.CrateColumn(hint.Column)[hint.Index];

            Assert.That(hint.Tutorial, Is.EqualTo(Tutorial.FirstTap));
            Assert.That(crate, Is.SameAs(session.FrontCrate(hint.Column)));
            Assert.That(session.TapCrate(hint.Column), Is.EqualTo(TapResult.Opened));
            TestLevels.TickUntil(session, () => session.DrainEvents().Any(e => e.Type == GameEventType.CatDropped), 200);
            Assert.That(session.TickCount, Is.LessThan(200), "the crate's cats go into a basket");
        }

        [Test]
        public void FirstTapIsOnlyForLevelOne()
        {
            Assert.That(Tutorials.Due(Start(2), 2, new HashSet<Tutorial>()), Is.Null);
        }

        [Test]
        public void EachCrateKindIsExplainedByTheFirstLevelThatHasIt()
        {
            var seen = new HashSet<Tutorial>();
            var shown = new Dictionary<Tutorial, int>();
            var sessions = Enumerable.Range(1, 480).AsParallel().AsOrdered().Select(Start).ToList(); // Building them takes the time.
            for (var number = 1; number <= 480; number++)
            {
                var session = sessions[number - 1];
                var hint = Tutorials.Due(session, number, seen);
                if (hint != null)
                {
                    Assert.That(seen.Add(hint.Value.Tutorial), Is.True, "a tutorial shows once");
                    shown[hint.Value.Tutorial] = number;
                }
                var crates = Enumerable.Range(0, session.CrateColumnCount).SelectMany(c => session.CrateColumn(c)
                    .Select(crate => (crate, front: crate == session.FrontCrate(c)))).ToList();
                if (crates.Any(x => x.crate.Hidden && !x.front)) Assert.That(seen, Does.Contain(Tutorial.HiddenCrate), $"level {number}");
                if (crates.Any(x => x.crate.Sleepy)) Assert.That(seen, Does.Contain(Tutorial.SleepyCrate), $"level {number}");
                if (crates.Any(x => x.crate.Lock > 0)) Assert.That(seen, Does.Contain(Tutorial.LockedCrate), $"level {number}");
                if (Enumerable.Range(0, session.CrateColumnCount).Any(c => session.PileCount(c) > 0))
                    Assert.That(seen, Does.Contain(Tutorial.CratePile), $"level {number}");
                if (crates.Any(x => x.crate.Tie != null)) Assert.That(seen, Does.Contain(Tutorial.TiedCrates), $"level {number}");
                if (Enumerable.Range(0, session.BasketColumnCount).Any(c => session.BasketColumn(c).Any(b => b.Covered)))
                    Assert.That(seen, Does.Contain(Tutorial.CoveredBasket), $"level {number}");
                if (crates.Any(x => x.crate.Frozen)) Assert.That(seen, Does.Contain(Tutorial.FrozenCrate), $"level {number}");
                if (Enumerable.Range(0, session.BasketColumnCount).Any(c => session.BasketColumn(c).Any(b => b.Double)))
                    Assert.That(seen, Does.Contain(Tutorial.DoubleBasket), $"level {number}");
                if (crates.Any(x => x.crate.Fuse > 0)) Assert.That(seen, Does.Contain(Tutorial.FuseCrate), $"level {number}");
                if (crates.Any(x => x.crate.Chameleon)) Assert.That(seen, Does.Contain(Tutorial.ChameleonCrate), $"level {number}");
                if (Enumerable.Range(0, session.BasketColumnCount).Any(c => session.BasketColumn(c).Any(b => b.Chain > 0)))
                    Assert.That(seen, Does.Contain(Tutorial.ChainedBasket), $"level {number}");
                if (Enumerable.Range(0, session.BasketColumnCount).Any(c => session.BasketColumn(c).Any(b => b.Way != 0)))
                    Assert.That(seen, Does.Contain(Tutorial.MovingBasket), $"level {number}");
                if (Enumerable.Range(0, session.BasketColumnCount).Any(c => session.BasketColumn(c).Any(b => b.Rainbow)))
                    Assert.That(seen, Does.Contain(Tutorial.RainbowBasket), $"level {number}");
                if (Enumerable.Range(0, session.CrateColumnCount).Any(c => session.CrateColumn(c).Any(crate => crate.Key)))
                    Assert.That(seen, Does.Contain(Tutorial.KeyCrate), $"level {number}");
                if (Enumerable.Range(0, session.CrateColumnCount).Any(c => session.CrateColumn(c).Any(crate => crate.Twin > 0)))
                    Assert.That(seen, Does.Contain(Tutorial.TwinCrates), $"level {number}");
                if (Enumerable.Range(0, session.BasketColumnCount).Any(c => session.BasketColumn(c).Any(b => b.Blink)))
                    Assert.That(seen, Does.Contain(Tutorial.BlinkingBasket), $"level {number}");
                if (Enumerable.Range(0, session.CrateColumnCount).Any(c => session.CrateColumn(c).Any(crate => crate.Turn)))
                    Assert.That(seen, Does.Contain(Tutorial.TurnCrate), $"level {number}");
                if (Enumerable.Range(0, session.BasketColumnCount).Any(c => session.BasketColumn(c).Any(b => b.Shift)))
                    Assert.That(seen, Does.Contain(Tutorial.ColorBasket), $"level {number}");
                if (Enumerable.Range(0, session.CrateColumnCount).Any(c => session.CrateColumn(c).Any(crate => crate.Glass)))
                    Assert.That(seen, Does.Contain(Tutorial.GlassCrate), $"level {number}");
                if (Enumerable.Range(0, session.CrateColumnCount).Any(c => session.CrateColumn(c).Any(crate => crate.Portal > 0)))
                    Assert.That(seen, Does.Contain(Tutorial.PortalCrate), $"level {number}");
                if (Enumerable.Range(0, session.CrateColumnCount).Any(c => session.CrateColumn(c).Any(crate => crate.Second != null)))
                    Assert.That(seen, Does.Contain(Tutorial.TwoColorCrate), $"level {number}");
                if (Enumerable.Range(0, session.CrateColumnCount).Any(c => session.CrateColumn(c).Any(crate => crate.Timed)))
                    Assert.That(seen, Does.Contain(Tutorial.ClockCrate), $"level {number}");
                if (Enumerable.Range(0, session.BasketColumnCount).Any(c => session.BasketColumn(c).Any(b => b.Patience > 0)))
                    Assert.That(seen, Does.Contain(Tutorial.ImpatientBasket), $"level {number}");
                if (Enumerable.Range(0, session.BasketColumnCount).Any(c => session.BasketColumn(c).Any(b => b.Mix != null)))
                    Assert.That(seen, Does.Contain(Tutorial.MixedBasket), $"level {number}");
            }
            Assert.That(shown, Is.EqualTo(new Dictionary<Tutorial, int>
                { [Tutorial.FirstTap] = 1, [Tutorial.HiddenCrate] = 8, [Tutorial.SleepyCrate] = 13, [Tutorial.LockedCrate] = 23,
                    [Tutorial.CratePile] = LevelPatterns.FirstPiles, [Tutorial.TiedCrates] = LevelPatterns.FirstTies,
                    [Tutorial.CoveredBasket] = LevelPatterns.FirstCovered, [Tutorial.FrozenCrate] = LevelPatterns.FirstFrozen,
                    [Tutorial.DoubleBasket] = LevelPatterns.FirstDoubles, [Tutorial.FuseCrate] = LevelPatterns.FirstFuses,
                    [Tutorial.ChameleonCrate] = LevelPatterns.FirstChameleons, [Tutorial.ChainedBasket] = LevelPatterns.FirstChains,
                    [Tutorial.MovingBasket] = LevelPatterns.FirstMovers,
                    [Tutorial.RainbowBasket] = LevelPatterns.FirstRainbows,
                    [Tutorial.KeyCrate] = LevelPatterns.FirstKeys,
                    [Tutorial.TwinCrates] = LevelPatterns.FirstTwins,
                    [Tutorial.BlinkingBasket] = LevelPatterns.FirstBlinkers,
                    [Tutorial.TurnCrate] = LevelPatterns.FirstTurns,
                    [Tutorial.ColorBasket] = LevelPatterns.FirstShifters,
                    [Tutorial.GlassCrate] = LevelPatterns.FirstGlass,
                    [Tutorial.PortalCrate] = LevelPatterns.FirstPortals,
                    [Tutorial.TwoColorCrate] = LevelPatterns.FirstTwoColor,
                    [Tutorial.ClockCrate] = LevelPatterns.FirstClocks,
                    [Tutorial.ImpatientBasket] = LevelPatterns.FirstImpatient,
                    [Tutorial.MixedBasket] = LevelPatterns.FirstMixed,
                    [Tutorial.LinkedBasket] = LevelPatterns.FirstLinked,
                    [Tutorial.LayeredCrate] = LevelPatterns.FirstLayers,
                    [Tutorial.BeltPuppy] = LevelPatterns.FirstPuppy,
                    [Tutorial.MaskedCats] = LevelPatterns.FirstMasks,
                    [Tutorial.ArrowCrate] = LevelPatterns.FirstArrows, [Tutorial.WoodenCrate] = LevelPatterns.FirstBoxes,
                    [Tutorial.SurpriseSack] = LevelPatterns.FirstSacks, [Tutorial.DoubleGate] = LevelPatterns.FirstGates }));
        }

        [Test]
        public void HintsPointAtTheCrateKindTheyExplain()
        {
            var firstTap = new HashSet<Tutorial> { Tutorial.FirstTap };
            var hidden = Tutorials.Due(Start(8), 8, firstTap).Value;
            Assert.That(Start(8).CrateAt(hidden.Column).Hidden && Start(8).FrontCrate(hidden.Column) == null, Is.True, "a hidden crate that cannot come out yet");

            var sleepy = Tutorials.Due(Start(13), 13, new HashSet<Tutorial> { Tutorial.FirstTap, Tutorial.HiddenCrate }).Value;
            Assert.That(sleepy.Tutorial, Is.EqualTo(Tutorial.SleepyCrate));
            Assert.That(Start(13).CrateColumn(sleepy.Column)[sleepy.Index].Sleepy, Is.True);
        }

        [Test]
        public void NothingIsDueOnceEveryTutorialWasSeen()
        {
            var all = new HashSet<Tutorial>(Tutorials.All);
            for (var number = 1; number <= 100; number++) Assert.That(Tutorials.Due(Start(number), number, all), Is.Null);
        }

        [Test]
        public void TheLossRuleIsDueTheFirstTimeAFullBeltStopsDropping()
        {
            // A careless player opens crates nobody wants until the belt is full.
            var session = Start(12);
            var none = new HashSet<Tutorial>();
            for (var tick = 0; tick < 3000 && session.Status == GameStatus.Playing && !Tutorials.FullBeltDue(session, none); tick++)
            {
                Assert.That(session.TicksWithoutDrop, Is.Zero);
                var wanted = Enumerable.Range(0, session.BasketColumnCount).Select(session.ActiveBasket)
                    .Where(b => b != null).Select(b => b.Coat).ToList();
                var crate = Enumerable.Range(0, session.CrateColumnCount).Where(c => session.FrontCrate(c) != null)
                    .OrderBy(c => wanted.Contains(session.FrontCrate(c).Coat)).First();
                session.TapCrate(crate);
                session.Tick();
            }
            Assert.That(Tutorials.FullBeltDue(session, none), Is.True);
            Assert.That(session.Belt.Count, Is.GreaterThanOrEqualTo(session.Capacity));
            Assert.That(Tutorials.FullBeltDue(session, new HashSet<Tutorial> { Tutorial.FullBelt }), Is.False, "once");
            Assert.That(Tutorials.FullBeltDue(Start(12), none), Is.False, "not on a fresh level");
        }

        [Test]
        public void SaveNamesRoundTrip()
        {
            Assert.That(Tutorials.All.Select(Tutorials.Key), Is.EqualTo(new[] { "first_tap", "hidden_crate", "sleepy_crate", "full_belt",
                "booster_add_slots", "booster_magnet", "booster_shuffle", "screen_collection", "screen_capsules", "screen_store", "screen_missions", "locked_crate", "crate_pile", "tied_crates", "covered_basket", "frozen_crate", "double_basket", "screen_road", "fuse_crate", "chameleon_crate", "chained_basket", "moving_basket", "rainbow_basket", "key_crate", "twin_crates", "blinking_basket", "turn_crate", "color_basket", "glass_crate", "portal_crate", "two_color_crate", "clock_crate", "impatient_basket", "mixed_basket", "linked_basket", "layered_crate", "belt_puppy", "masked_cats", "arrow_crate", "wooden_crate", "surprise_sack", "double_gate" }));
            Assert.That(Tutorials.Parse(Tutorials.All.Select(Tutorials.Key)), Is.EquivalentTo(Tutorials.All));
        }
    }
}
