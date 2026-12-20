using System.Collections.Generic;
using CatConveyor.Core;
using NUnit.Framework;

namespace CatConveyor.Tests
{
    public class LessonSetTests
    {
        [Test]
        public void ALessonIsReportedOnceWhoeverAddsIt()
        {
            var lessons = new LessonSet(new[] { Tutorial.FirstTap });
            var learned = new List<Tutorial>();
            lessons.Learned += learned.Add;
            Assert.That(lessons.Add(Tutorial.FirstTap), Is.False, "a saved lesson is not new");
            Assert.That(lessons.Add(Tutorial.Magnet));
            ((ICollection<Tutorial>)lessons).Add(Tutorial.Magnet); // The HUD adds a booster's lesson this way.
            ((ICollection<Tutorial>)lessons).Add(Tutorial.Shuffle);
            Assert.That(learned, Is.EqualTo(new[] { Tutorial.Magnet, Tutorial.Shuffle }));
            Assert.That(lessons, Is.EquivalentTo(new[] { Tutorial.FirstTap, Tutorial.Magnet, Tutorial.Shuffle }));
            Assert.That(lessons.Contains(Tutorial.Store), Is.False);
        }

        [Test]
        public void ANewPlayerHasLearnedNothing()
        {
            Assert.That(new LessonSet(), Is.Empty);
            Assert.That(new LessonSet(Tutorials.Parse(new[] { "first_tap", "unknown" })), Is.EquivalentTo(new[] { Tutorial.FirstTap }));
        }
    }
}
