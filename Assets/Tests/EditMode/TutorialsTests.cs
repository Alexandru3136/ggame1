using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class TutorialsTests
    {
        private static GameSession Start(int number) => new GameSession(LevelCatalog.Get(number).Data, BeltLayout.Default);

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
            for (var number = 1; number <= 40; number++)
            {
                var session = Start(number);
                var hint = Tutorials.Due(session, number, seen);
                if (hint != null)
                {
                    Assert.That(seen.Add(hint.Value.Tutorial), Is.True, "a tutorial shows once");
                    shown[hint.Value.Tutorial] = number;
                }
                var crates = Enumerable.Range(0, session.CrateColumnCount).SelectMany(c => session.CrateColumn(c)
                    .Select((crate, k) => (crate, front: k == session.CrateColumn(c).Count - 1))).ToList();
                if (crates.Any(x => x.crate.Hidden && !x.front)) Assert.That(seen, Does.Contain(Tutorial.HiddenCrate), $"level {number}");
                if (crates.Any(x => x.crate.Sleepy)) Assert.That(seen, Does.Contain(Tutorial.SleepyCrate), $"level {number}");
            }
            Assert.That(shown, Is.EqualTo(new Dictionary<Tutorial, int>
                { [Tutorial.FirstTap] = 1, [Tutorial.HiddenCrate] = 8, [Tutorial.SleepyCrate] = 13 }));
        }

        [Test]
        public void HintsPointAtTheCrateKindTheyExplain()
        {
            var firstTap = new HashSet<Tutorial> { Tutorial.FirstTap };
            var hidden = Tutorials.Due(Start(8), 8, firstTap).Value;
            var column = Start(8).CrateColumn(hidden.Column);
            Assert.That(column[hidden.Index].Hidden && hidden.Index < column.Count - 1, Is.True, "a hidden crate behind the front");

            var sleepy = Tutorials.Due(Start(13), 13, new HashSet<Tutorial> { Tutorial.FirstTap, Tutorial.HiddenCrate }).Value;
            Assert.That(sleepy.Tutorial, Is.EqualTo(Tutorial.SleepyCrate));
            Assert.That(Start(13).CrateColumn(sleepy.Column)[sleepy.Index].Sleepy, Is.True);
        }

        [Test]
        public void NothingIsDueOnceEveryTutorialWasSeen()
        {
            var all = new HashSet<Tutorial>(Tutorials.All);
            for (var number = 1; number <= 40; number++) Assert.That(Tutorials.Due(Start(number), number, all), Is.Null);
        }

        [Test]
        public void SaveNamesRoundTrip()
        {
            Assert.That(Tutorials.All.Select(Tutorials.Key), Is.EqualTo(new[] { "first_tap", "hidden_crate", "sleepy_crate" }));
            Assert.That(Tutorials.Parse(Tutorials.All.Select(Tutorials.Key)), Is.EquivalentTo(Tutorials.All));
        }
    }
}
